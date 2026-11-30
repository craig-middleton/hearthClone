using System;
using System.IO;
using System.Linq;
using HearthstoneClone.UI;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

// Targeted render-data/font authoring. No scene/prefab edits, original scripts,
// original client execution or AnimationClip.SampleAnimation are involved.
public static class BakeNativeDamageSplats
{
    const string Folder = "Assets/_Project/Art/NativeDamageSplats/";
    static void Check(bool condition, string message) { if (!condition) throw new Exception(message); }
    static float F(JToken value) => (float)value;
    static Vector3 V(JToken value) => new Vector3(F(value["x"]), F(value["y"]), F(value["z"]));
    static Color C(JToken value) => new Color(F(value["r"]), F(value["g"]), F(value["b"]), F(value["a"]));
    static Matrix4x4 Chain(JToken transforms)
    {
        var result = Matrix4x4.identity;
        foreach (var item in transforms)
        {
            var q = item["m_LocalRotation"];
            result *= Matrix4x4.TRS(V(item["m_LocalPosition"]),
                new Quaternion(F(q["x"]), F(q["y"]), F(q["z"]), F(q["w"])), V(item["m_LocalScale"]));
        }
        return result;
    }
    static Matrix4x4 RootPose(JToken source)
    {
        var transform = source["sourceRootTransform"]; var q = transform["m_LocalRotation"];
        // Source=null for ordinary Actor-owned splats: SOURCE_AUTO cannot move
        // the root. ScaleTo(one) replaces saved scale, not position/rotation.
        Check((int)source["spell"]["m_source"]["fileID"] == 0, "Actor-owned source field no longer null");
        return Matrix4x4.TRS(V(transform["m_LocalPosition"]),
            new Quaternion(F(q["x"]), F(q["y"]), F(q["z"]), F(q["w"])), Vector3.one);
    }
    static NativeDamageSplatLibrary.Shape Shape(JToken definition, string role)
    {
        var source = definition["variants"].Single(item => (string)item["role"] == role);
        Check((string)source["sourceShader"] == "Hero/Unlit/Unlit_TransparentColor" && (bool)source["sourceShaderMissingBody"],
            "Changed original splat shader; review compatibility assumptions");
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>((string)source["mesh"]);
        var paint = AssetDatabase.LoadAssetAtPath<Texture2D>((string)source["texture"]);
        Check(mesh != null && paint != null && mesh.vertexCount == 4 && mesh.subMeshCount == 1,
            "Missing/changed original WeldSparkQuad or damage-splat paint");
        var matrix = Chain(source["transforms"]);
        var properties = source["sourceMaterialProperties"];
        var uvSettings = properties["m_TexEnvs"]["_MainTex"];
        var scale = uvSettings["m_Scale"]; var offset = uvSettings["m_Offset"];
        Check(F(properties["m_Floats"]["_LightingBlend"]) == 0, "Source splat became lit");
        var uv = mesh.uv.Select(p => new Vector2(p.x * F(scale["x"]) + F(offset["x"]),
            p.y * F(scale["y"]) + F(offset["y"]))).ToArray();
        return new NativeDamageSplatLibrary.Shape { source = (string)source["name"],
            points = mesh.vertices.Select(matrix.MultiplyPoint3x4).ToArray(), uv = uv,
            triangles = mesh.triangles, texture = paint, color = C(properties["m_Colors"]["_Color"]) };
    }
    static NativeDamageSplatLibrary.Definition Definition(JToken source)
    {
        var spell = source["spell"]; var text = source["textSettings"];
        Check((int)spell["m_Location"] == 2 && (int)spell["m_SetParentToLocation"] == 0 && (int)spell["m_Facing"] == 0,
            "Original damage-splat location/facing changed");
        Check((int)text["m_Alignment"] == 1 && (int)text["m_Anchor"] == 1 &&
            (int)text["m_WordWrap"] == 0 && (int)text["m_ResizeToFit"] == 1 && (int)text["m_ResizeToFitAndGrow"] == 0 &&
            (int)text["m_Outline"] == 1 && Mathf.Abs(F(text["m_OutlineSize"]) - 3.09f) < .00001f,
            "Original centered/fitted/outlined damage typography changed");
        return new NativeDamageSplatLibrary.Definition { source = (string)source["sourcePrefab"],
            standard = Shape(source, "m_StandardSplat"), heal = Shape(source, "m_HealSplat"),
            rootTransform = RootPose(source), textTransform = Chain(source["textTransforms"]), fontSize = F(text["m_FontSize"]),
            characterSize = F(text["m_CharacterSize"]), minimumCharacterSize = F(text["m_MinCharacterSize"]),
            width = F(text["m_Width"]), height = F(text["m_Height"]), textColor = C(text["m_TextColor"]) };
    }
    public static string Main()
    {
        Check(!EditorApplication.isPlaying, "Damage-splat baking requires Edit mode");
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        var config = JObject.Parse(File.ReadAllText(Folder + "SourceConfiguration.json"));
        var minion = config["definitions"].Single(item => (string)item["name"] == "Card_Play_Ally_DamageSplat");
        var hero = config["definitions"].Single(item => (string)item["name"] == "Card_Play_Hero_DamageSplat");
        Check((string)minion["font"] == (string)hero["font"], "Hero and minion source fonts differ");
        var originalFont = AssetDatabase.LoadAssetAtPath<Font>((string)minion["font"]);
        Check(originalFont != null && originalFont.name == "Belwe_Outline", "Missing exact original splat font");

        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Folder + "BelweOutline.asset");
        if (font == null)
        {
            font = TMP_FontAsset.CreateFontAsset(originalFont, 70, 12, GlyphRenderMode.SDFAA, 512, 512, AtlasPopulationMode.Dynamic, false);
            Check(font != null && font.TryAddCharacters("-+0123456789!"), "Could not prepare original numeric glyphs");
            font.name = "Original damage-splat Belwe Outline";
            font.atlasPopulationMode = AtlasPopulationMode.Static;
            AssetDatabase.CreateAsset(font, Folder + "BelweOutline.asset");
            AssetDatabase.AddObjectToAsset(font.material, font);
            foreach (var atlas in font.atlasTextures) AssetDatabase.AddObjectToAsset(atlas, font);
            EditorUtility.SetDirty(font); AssetDatabase.SaveAssetIfDirty(font);
        }
        // TMP's Static setter intentionally clears sourceFontFile at runtime.
        // Its serialized source GUID remains the durable editor provenance.
        var fontProperties = new SerializedObject(font);
        Check(fontProperties.FindProperty("m_SourceFontFileGUID").stringValue == AssetDatabase.AssetPathToGUID((string)minion["font"]) &&
            font.atlasPopulationMode == AtlasPopulationMode.Static &&
            "-+0123456789!".All(ch => font.HasCharacter(ch)),
            "Prepared font does not preserve the original source/glyphs");
        var material = AssetDatabase.LoadAssetAtPath<Material>(Folder + "BelweOutline.mat");
        if (material == null)
        {
            material = new Material(font.material); material.name = "Original damage-splat outline compatibility";
            AssetDatabase.CreateAsset(material, Folder + "BelweOutline.mat");
        }
        // Source outline3.09font pixels is expressed in TMP's atlas distance range.
        // Original UberText shader is unavailable; this conversion is an adapter.
        material.SetFloat("_OutlineWidth", 3.09f / (font.atlasPadding + 1));
        material.SetColor("_OutlineColor", C(minion["textSettings"]["m_OutlineColor"]));
        material.SetColor("_FaceColor", Color.white); material.EnableKeyword("OUTLINE_ON");
        EditorUtility.SetDirty(material); AssetDatabase.SaveAssetIfDirty(material);

        var library = AssetDatabase.LoadAssetAtPath<NativeDamageSplatLibrary>(Folder + "NativeDamageSplats.asset");
        if (library == null)
        {
            library = ScriptableObject.CreateInstance<NativeDamageSplatLibrary>();
            AssetDatabase.CreateAsset(library, Folder + "NativeDamageSplats.asset");
        }
        library.minion = Definition(minion); library.hero = Definition(hero);
        library.font = font; library.textMaterial = material;
        library.scaleDuration = 1; library.fadeDelay = 2; library.fadeDuration = 1; library.cleanupDelay = 1.1f;
        Check(NativeDamageSplatLibrary.SourceElastic(0) == 0 && NativeDamageSplatLibrary.SourceElastic(1) == 1 &&
            NativeDamageSplatLibrary.SourceElastic(.1f) > 1 && NativeDamageSplatLibrary.SourceOpacity(2) == 1 &&
            Mathf.Abs(NativeDamageSplatLibrary.SourceOpacity(2.5f) - .03125f) < .000001f,
            "Recovered elastic/fade function checks failed");
        EditorUtility.SetDirty(library); AssetDatabase.SaveAssetIfDirty(library);
        return "Baked original hero/minion splat quad, UVs, paint, child transforms, Belwe_Outline font; source1s elastic/2s fade-start/1s outExpo/.1s cleanup. No scene changes. Shader/font-outline compatibility remains explicit; alternate-cost armor/audio are not ordinary hits.";
    }
}
