using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Sprites;
namespace HearthstoneClone.UI
{
    // Original deck-bar mesh/UVs, fitted uniformly to the scroll viewport width.
    public sealed class NativeCollectionBar : MaskableGraphic
    {
        public Vector2[] points,uv;
        public int[] triangles;
        public Color32[] sourceColors;
        public Texture paint;
        public Image artworkSource;
        public override Texture mainTexture=>artworkSource!=null&&artworkSource.sprite!=null?artworkSource.sprite.texture:paint;
        protected override void OnPopulateMesh(VertexHelper vertices)
        {
            vertices.Clear();if(points==null)return;
            float width=rectTransform.rect.width;
            var sprite=artworkSource!=null?artworkSource.sprite:null;var crop=sprite!=null?DataUtility.GetOuterUV(sprite):new Vector4(0,0,1,1);
            for(int i=0;i<points.Length;i++)vertices.AddVert(points[i]*width,sourceColors!=null&&sourceColors.Length==points.Length?(Color)sourceColors[i]*color:color,sprite!=null?new Vector2(Mathf.Lerp(crop.x,crop.z,uv[i].x),Mathf.Lerp(crop.y,crop.w,uv[i].y)):uv[i]);
            for(int i=0;i<triangles.Length;i+=3)vertices.AddTriangle(triangles[i],triangles[i+1],triangles[i+2]);
        }
    }
}
