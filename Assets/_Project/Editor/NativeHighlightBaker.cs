using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Editor-side CPU compatibility implementation of HighlightRender's original
// runtime silhouette passes. Projection, grey levels, R8 targets and kernels are
// recovered from source IL/DXBC; raster edge coverage remains a CPU/GPU difference.
// Only source meshes contribute: no authored replacement outline or animation.
public static class NativeHighlightBaker
{
    struct Triangle { public Vector2 a,b,c; }
    public static Texture2D Bake(Transform sourceRoot,MeshRenderer plane,IEnumerable<MeshRenderer> include,string path)
    {
        if(EditorApplication.isPlaying)throw new Exception("Highlight bake requires Edit mode");
        var bounds=plane.bounds;float w=bounds.size.x,h=Mathf.Max(bounds.size.y,bounds.size.z),ortho=h*.5f;
        if(w<=0||h<=0)throw new Exception("Original highlight plane has empty bounds");
        int width=w>h?256:Mathf.Max(1,(int)(256*w/h)),height=w>h?Mathf.Max(1,(int)(256*h/w)):256;
        // Original SetupRenderObjects uses the render-plane position/rotation,
        // an X90/Y180 camera correction and a negative-Z view scale. Unlike the
        // perimeter UV1, this is a real orthographic projection of the source mesh.
        var view=Matrix4x4.TRS(plane.transform.position,
            plane.transform.rotation*Quaternion.Euler(90,180,0),new Vector3(1,1,-1)).inverse;
        Vector2 Map(Vector3 point)
        {
            var p=view.MultiplyPoint3x4(point);return new Vector2(p.x,p.y)/(2*ortho)+Vector2.one*.5f;
        }
        var triangles=new List<Triangle>();
        foreach(var renderer in include)
        {
            if(renderer==plane||!renderer.enabled)continue;
            var mesh=renderer.GetComponent<MeshFilter>()?.sharedMesh;if(mesh==null)continue;
            var points=mesh.vertices.Select(v=>Map(renderer.transform.TransformPoint(v))).ToArray();
            var indices=mesh.triangles;
            for(int i=0;i<indices.Length;i+=3)triangles.Add(new Triangle{a=points[indices[i]],b=points[indices[i+1]],c=points[indices[i+2]]});
        }
        // Source .ctor render/clip sizes are both1; these minion actors have no
        // overrides. Every intermediate is R8, with bilinear reads and no mipmaps.
        var dark=Render(triangles,(int)(width*.3f),(int)(height*.3f),ortho,.2f,.25f);
        var grey=Render(triangles,(int)(width*.3f),(int)(height*.3f),ortho,.25f,.5f);
        var first=BlendBlur(dark,grey,1.25f);
        var light=Render(triangles,(int)(width*.5f),(int)(height*.5f),ortho,.01f,.75f);
        var mid=BlendBlur(first,light,1.25f);
        var body=Render(triangles,width,height,ortho,-.05f,.75f);
        var full=Blur(BlendBlur(mid,body,1),1.5f);
        var clip=Render(triangles,(int)(width*.92f),(int)(height*.92f),ortho,-.1f,1);
        var pixels=new Color[width*height];
        for(int y=0;y<height;y++)for(int x=0;x<width;x++)
        {
            float u=(x+.5f)/width,v=(y+.5f)/height;
            // HighlightMaskBlend samples BOTH inputs at offsets measured in the
            // first/full-resolution texture's texels, not the clip's texels.
            float value=R8(1.2f*(Four(full,u,v,.8f/width,.8f/height)-Four(clip,u,v,.8f/width,.8f/height)));
            pixels[y*width+x]=new Color(value,value,value,1);
        }
        var texture=new Texture2D(width,height,TextureFormat.RGBA32,false,true);texture.SetPixels(pixels);texture.Apply();
        File.WriteAllBytes(path,texture.EncodeToPNG());UnityEngine.Object.DestroyImmediate(texture);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.sRGBTexture=false;importer.alphaSource=TextureImporterAlphaSource.None;importer.wrapMode=TextureWrapMode.Clamp;importer.filterMode=FilterMode.Bilinear;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
    static float R8(float value)=>Mathf.Round(Mathf.Clamp01(value)*255)/255;
    static float Cross(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
    static float[,] Render(List<Triangle> triangles,int width,int height,float ortho,float delta,float shade)
    {
        width=Mathf.Max(1,width);height=Mathf.Max(1,height);var buffer=new float[width,height];float factor=ortho/(ortho-delta);
        foreach(var triangle in triangles)
        {
            Vector2 a=(triangle.a-Vector2.one*.5f)*factor+Vector2.one*.5f,b=(triangle.b-Vector2.one*.5f)*factor+Vector2.one*.5f,c=(triangle.c-Vector2.one*.5f)*factor+Vector2.one*.5f;
            a=Vector2.Scale(a,new Vector2(width,height));b=Vector2.Scale(b,new Vector2(width,height));c=Vector2.Scale(c,new Vector2(width,height));float area=Cross(b-a,c-a);if(Mathf.Abs(area)<1e-8f)continue;
            int left=Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(a.x,b.x,c.x)),0,width-1),right=Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(a.x,b.x,c.x)),0,width-1),bottom=Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(a.y,b.y,c.y)),0,height-1),top=Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(a.y,b.y,c.y)),0,height-1);
            for(int y=bottom;y<=top;y++)for(int x=left;x<=right;x++){var p=new Vector2(x+.5f,y+.5f);float u=Cross(b-p,c-p)/area,v=Cross(c-p,a-p)/area;if(u>=0&&v>=0&&u+v<=1)buffer[x,y]=R8(shade);}
        }
        return buffer;
    }
    static float Read(float[,] image,float u,float v)
    {
        int w=image.GetLength(0),h=image.GetLength(1);float x=u*w-.5f,y=v*h-.5f;int i=Mathf.FloorToInt(x),j=Mathf.FloorToInt(y);float fx=x-i,fy=y-j;
        float At(int a,int b)=>image[Mathf.Clamp(a,0,w-1),Mathf.Clamp(b,0,h-1)];return Mathf.Lerp(Mathf.Lerp(At(i,j),At(i+1,j),fx),Mathf.Lerp(At(i,j+1),At(i+1,j+1),fx),fy);
    }
    static float Four(float[,] image,float u,float v,float dx,float dy)=>
        .25f*(Read(image,u-dx,v-dy)+Read(image,u+dx,v-dy)+Read(image,u-dx,v+dy)+Read(image,u+dx,v+dy));
    static float[,] BlendBlur(float[,] first,float[,] second,float offset)
    {
        int w=second.GetLength(0),h=second.GetLength(1);var result=new float[w,h];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)result[x,y]=R8(Mathf.Max(Four(first,(x+.5f)/w,(y+.5f)/h,offset/first.GetLength(0),offset/first.GetLength(1)),second[x,y]));return result;
    }
    static float[,] Blur(float[,] image,float offset)
    {
        int w=image.GetLength(0),h=image.GetLength(1);var result=new float[w,h];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)result[x,y]=R8(Four(image,(x+.5f)/w,(y+.5f)/h,offset/w,offset/h));return result;
    }
}
