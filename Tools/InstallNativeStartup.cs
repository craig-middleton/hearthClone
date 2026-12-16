using System;
using System.Collections.Generic;
using System.Linq;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Rebind only MenuSequence. Never reinstall the scene or mutate a source material.
public static class InstallNativeStartup
{
    const string Folder="Assets/_Project/Art/NativeMenu/";
    const string Sequence=Folder+"MenuSequence.asset";
    const string Paint="HearthClone/Startup/Box Paint";
    const string Additive="HearthClone/Original Mulligan Particles";
    const string Shadow="HearthClone/Compatibility/Source White Neutral Shadow";
    const string Scroll="HearthClone/Startup/Box Spiral";

    static void Texture(Material from,Material to,string key)
    {
        var texture=SourceMaterialProperties.Texture(from,key);
        if(texture==null)throw new Exception("Missing startup texture "+from.name+" "+key);
        to.SetTexture(key,texture);
        to.SetTextureScale(key,SourceMaterialProperties.Scale(from,key));
        to.SetTextureOffset(key,SourceMaterialProperties.Offset(from,key));
    }
    static Vector4 LightData(float r,float g,float b,float intensity,float range)
        =>new Vector4(r*intensity,g*intensity,b*intensity,1/(range*range));

    // The tabletop is open under the doors for the destination scene. The
    // offline hub has no scene underneath. Span just the disk with four
    // existing cloth rim samples, retaining their positions, UVs and normals.
    static Mesh DiskRecess(NativeMenuLibrary library,Transform table)
    {
        var source=table.GetComponent<MeshFilter>().sharedMesh;
        if(source.name!="TheBox_TableTop_mesh"||source.vertexCount!=889)
            throw new Exception("Recheck tabletop rim against the recovered mesh");
        var indices=new[]{1,94,202,210};
        var positions=source.vertices;
        var normals=source.normals;
        var uv=source.uv;
        var mesh=library.diskRecess;
        if(mesh==null)
        {
            mesh=new Mesh{name="Closed box tabletop inset"};
            AssetDatabase.AddObjectToAsset(mesh,library);
        }
        mesh.Clear();
        mesh.vertices=indices.Select(i=>positions[i]).ToArray();
        mesh.normals=indices.Select(i=>normals[i]).ToArray();
        mesh.uv=indices.Select(i=>uv[i]).ToArray();
        mesh.triangles=new[]{0,2,1,0,3,2};
        EditorUtility.SetDirty(mesh);
        return mesh;
    }

    // Fit the recovered Belwe glyphs to the high-contrast white captions in
    // the classic reference. Keep this preset local to the drawer.
    static void TrayLettering(NativeMenuLibrary library)
    {
        var source=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/RecoveredInterface/Proof/BelweOutlined.mat");
        if(source==null)throw new Exception("Missing Belwe outline material");
        var mat=library.trayLettering;
        if(mat==null)
        {
            mat=new Material(source){name="Classic drawer lettering"};
            AssetDatabase.AddObjectToAsset(mat,library);
            library.trayLettering=mat;
        }
        else mat.CopyPropertiesFromMaterial(source);
        mat.SetFloat("_FaceDilate",.22f);
        mat.SetFloat("_OutlineWidth",.33f);
        mat.SetColor("_OutlineColor",new Color(.04f,.018f,.004f,1));
        mat.EnableKeyword("UNDERLAY_ON");
        mat.SetFloat("_UnderlayDilate",.35f);
        mat.SetFloat("_UnderlaySoftness",.3f);
        mat.SetFloat("_UnderlayOffsetY",-.35f);
        mat.SetColor("_UnderlayColor",new Color(0,0,0,.9f));
        EditorUtility.SetDirty(mat);
    }

    public static string Main()
    {
        if(EditorApplication.isPlaying||SceneManager.GetActiveScene().isDirty)throw new Exception("Clean Edit required");
        var library=AssetDatabase.LoadAssetAtPath<NativeMenuLibrary>(Sequence);
        var box=AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"Source/TheBox.prefab");
        var tray=AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"Source/TheBox_TrayPacksCardsV2.prefab");
        var atlas=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"Source/TheBox_Catchup_PC.png");
        if(tray==null||atlas==null)throw new Exception("Missing classic drawer sources");
        var trayPath=library.rig.drawer+"/"+tray.name;
        library.classicTray=tray;
        // The original meshes are not CPU-readable in the player.
        library.classicCollectionPoints=tray.transform.Find("Tray_Button_Collection_mesh")
            .GetComponent<MeshFilter>().sharedMesh.vertices;
        if(library.classicCollectionPoints.Length==0)throw new Exception("Missing collection face geometry");
        library.modeTextColor=new Color(65/255f,48/255f,24/255f); // TheBox.m_EnabledColor
        TrayLettering(library);
        var bindings=new List<NativeMenuLibrary.StartupSurface>();
        var materials=AssetDatabase.LoadAllAssetsAtPath(Sequence).OfType<Material>().ToDictionary(m=>m.name);
        void Bind(string path,int slot,string expected,string shaderName,params string[] floats)
        {
            bool classic=path==trayPath||path.StartsWith(trayPath+"/",StringComparison.Ordinal);
            var target=path==trayPath?tray.transform:classic?tray.transform.Find(path.Substring(trayPath.Length+1)):box.transform.Find(path);
            var renderer=target.GetComponent<Renderer>();
            var original=renderer.sharedMaterials[slot];
            if(!renderer.enabled||original==null||original.name!=expected)throw new Exception("Source mismatch at "+path);
            var shader=Shader.Find(shaderName);
            if(shader==null||ShaderUtil.ShaderHasError(shader))throw new Exception("Missing or broken shader "+shaderName);
            string name="Startup "+(classic?tray.name:expected);
            if(!materials.TryGetValue(name,out var mat))
            {
                mat=new Material(shader){name=name};
                AssetDatabase.AddObjectToAsset(mat,library);
                materials.Add(name,mat);
            }
            mat.shader=shader;
            Texture(original,mat,"_MainTex");
            // The current default atlas has blue felt where V2 samples its two faces.
            if(classic)mat.mainTexture=atlas;
            if(shaderName!=Shadow)mat.SetColor("_Color",SourceMaterialProperties.Color(original,"_Color"));
            foreach(var key in floats)mat.SetFloat(key,SourceMaterialProperties.Float(original,key));
            if(shaderName==Paint)
            {
                bool frame=expected=="TheBox_Frame";
                mat.SetFloat("_Frame",frame?1:0);
                if(frame)mat.SetColor("_Color",Color.white);
                bool ring=expected=="TheBox_TurnRing";
                mat.SetFloat("_Ring",ring?1:0);
                if(ring)Texture(original,mat,"_LightTex");
                // TheBox.prefab LightTable, DEFAULT (m_Type 1), light entries
                // 108321515599905260 and 108299931057912216. Backlight is inactive.
                mat.SetVector("_Fill",LightData(.3529412f,.27058828f,.73333335f,1.4f,128));
                mat.SetVector("_Key",LightData(.99607843f,.8235294f,.64705884f,1.3f,647));
                mat.renderQueue=2000;
            }
            else
            {
                if(shaderName==Shadow)mat.SetFloat("_Opacity",SourceMaterialProperties.Float(original,"_Intensity"));
                else if(shaderName==Scroll)Texture(original,mat,"_FxTex");
                else
                {
                    mat.SetColor("_TintColor",SourceMaterialProperties.Color(original,"_TintColor"));
                    mat.SetFloat("_Kind",expected=="GenFX_LightMotes1"?0:1);
                }
                mat.renderQueue=3000;
            }
            EditorUtility.SetDirty(mat);
            bindings.Add(new NativeMenuLibrary.StartupSurface{path=path,slot=slot,material=mat});
        }
        var r=library.rig;
        Bind(r.rootObject+"/TableTop",0,"FrontScreen_TableTop",Paint);
        Bind(r.rootObject+"/TheBox_OuterFrame",0,"TheBox_FrameOuter",Paint);
        // Closed doors show the front of the box. The long panel meshes
        // face the other way and require the original back-face culling.
        foreach(var side in new[]{"L","R"})
        {
            var panel=r.rootObject+"/TheBox_OuterFrame/TheBox_OuterFramePanels/TheBox_FrameOuterPanel"+side;
            Bind(panel+"_mesh",0,"TheBox_Frame",Paint);
            Bind(panel+"_mesh/TheBox_FrameOuterPanel"+side+"Shadow_mesh",0,"TheBox_Frame_Shadow",Shadow);
        }
        Bind(r.leftDoor+"/TheBox_FrameOuterPanelL_mesh",0,"TheBox_Frame",Paint);
        Bind(r.leftDoor+"/TheBox_FrameOuterPanelL_meshCover",0,"TheBox_Frame",Paint);
        Bind(r.rightDoor+"/TheBox_FrameOuterPanelR_mesh",0,"TheBox_Frame",Paint);
        Bind(r.rightDoor+"/TheBox_FrameOuterPanelR_mesh (1)",0,"TheBox_Frame",Paint);
        Bind(r.leftDoor,0,"TheBox_Top",Paint);
        Bind(r.rightDoor,0,"TheBox_Top",Paint);
        Bind(trayPath,0,"TheBox_Top",Paint);
        Bind(trayPath+"/Tray_Button_OpenPacks_mesh",0,"TheBox_Top",Paint);
        Bind(trayPath+"/Tray_Button_Collection_mesh",0,"TheBox_Top",Paint);
        Bind(trayPath+"/PackCount_mesh",0,"TheBox_Top",Paint);
        Bind(r.drawer+"/BoxButtonParent/Box_Button_Store/ButtonStore",0,"StoreCoin",Paint);
        library.diskRecess=DiskRecess(library,box.transform.Find(r.rootObject+"/TableTop"));
        string disk=r.disk+"/TheBox_CenterDisk_mesh";
        Bind(disk,0,"TheBox_Top",Paint);
        Bind(disk+"/FirstButton/TournamentButton_Visual",0,"TheBox_Top",Paint);
        Bind(disk+"/SecondButton/SecondButton_Visual/Mesh",0,"TheBox_Top",Paint);
        Bind(disk+"/ThirdButton/ThirdButton_Visual/Mesh",0,"TheBox_Top",Paint);
        Bind(disk+"/FourthButton/FourthButton_Visual/ButtonMesh",0,"TheBox_Top",Paint);
        Bind(disk,1,"TheBox_Top_HearthGlow",Scroll,"_Intensity","_FxIntensity","_ScaleX","_ScaleY","_ScrollX","_ScrollY");
        Bind(r.disk+"/TheBoxTop_BottomTurnRing_mesh",0,"TheBox_TurnRing",Paint,"_RotAngle","_RotSpeed","_RotOffsetX","_RotOffsetY");
        Bind(r.haze,0,"SpotLightHaze",Additive);
        Bind(r.motes,0,"GenFX_LightMotes1",Additive,"_ColorMul");
        Bind(r.motes+"/FX_LightMotes2",0,"GenFX_LightMotes2",Additive);
        library.startupSurfaces=bindings.ToArray();
        EditorUtility.SetDirty(library);
        AssetDatabase.SaveAssetIfDirty(library);
        return bindings.Count+" startup slots, "+materials.Count+" materials";
    }
}
