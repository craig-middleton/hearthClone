using System;
using System.Linq;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEngine;

// Extracts data from an already loaded, sanitized original actor. No source
// instantiation, original script execution, asset writes or scene writes occur.
public static class NativeHandHighlightBaker
{
    public sealed class Recipe
    {
        public NativeCardMesh geometry;
        public Color[] sourceColors;
    }

    // Exactly the source-to-card projection used by InstallNativeCards and the
    // existing NativeCardLibrary. Child transforms and both UV channels survive.
    static readonly Vector2 Center = new Vector2(-.055f, .041f);
    const float Scale = 180f / 2.17f;

    public static Recipe Bake(GameObject sourceActor, Texture silhouette)
    {
        if (EditorApplication.isPlaying) throw new Exception("Hand highlight extraction requires Edit mode");
        if (sourceActor == null || silhouette == null) throw new ArgumentNullException(
            sourceActor == null ? nameof(sourceActor) : nameof(silhouette));
        var renderer = sourceActor.GetComponentsInChildren<MeshRenderer>(true)
            .Single(item => item.name == "Highlight_Card_Plane");
        var mesh = renderer.GetComponent<MeshFilter>()?.sharedMesh;
        if (mesh == null || mesh.vertexCount != 32 || mesh.subMeshCount != 1 || mesh.triangles.Length != 111)
            throw new Exception("Expected the original 32-vertex/111-index hand highlight plane");

        var points = mesh.vertices;
        var uv = mesh.uv;
        var perimeter = mesh.uv2;
        var colors = mesh.colors;
        if (uv.Length != points.Length || perimeter.Length != points.Length || colors.Length != points.Length)
            throw new Exception("Original hand highlight lost a UV channel or source vertex colors");
        if (!colors.Any(value => value.r < .5f) || !colors.Any(value => value.r > .5f))
            throw new Exception("Original hand highlight vertex-red flare weights are absent");
        var triangles = mesh.triangles;
        if (triangles.Any(index => index < 0 || index >= points.Length))
            throw new Exception("Original hand highlight contains an invalid triangle index");

        var projected = points.Select(point =>
        {
            var relative = renderer.transform.TransformPoint(point) - sourceActor.transform.position;
            return (new Vector2(relative.x, relative.z) - Center) * Scale;
        }).ToArray();
        var normals = mesh.normals;
        var projectedNormals = normals.Length == points.Length ? normals.Select(normal =>
        {
            var world = renderer.transform.TransformDirection(normal);
            return new Vector3(world.x, world.z, -world.y);
        }).ToArray() : null;

        return new Recipe
        {
            geometry = new NativeCardMesh
            {
                source = AnimationUtility.CalculateTransformPath(renderer.transform, sourceActor.transform) + " [0]",
                role = NativeCardRole.Paint,
                points = projected,
                uv = uv,
                secondaryUV = perimeter,
                sourceNormals = projectedNormals,
                triangles = triangles,
                paint = silhouette
            },
            sourceColors = colors
        };
    }
}
