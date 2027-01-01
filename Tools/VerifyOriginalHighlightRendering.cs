using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Isolated GPU arithmetic fixture; temporary diagnostic textures/mesh only.
// Nothing is instantiated in the scene or written to Assets. This does not
// certify the recovered mask compositor or the complete in-game appearance.
public static class VerifyOriginalHighlightRendering
{
    static readonly Vector4 Base = new Vector4(.043137256f, .8117647f, 0, .37f);
    static readonly Vector4 Hot = new Vector4(.3764706f, .7294118f, .32941177f, .61f);
    static readonly Vector4 Colorize = new Vector4(.25882354f, .7294118f, .1882353f, .8f);
    const int Size = 64, PatternSize = 128;
    const float Intensity = 1.3f, ColorIntensity = 1.5f, FlareIntensity = .6f;
    sealed class Case
    {
        public string name;
        public float mask, flare, red, alphaWeight, vertexAlpha = 1, uvWeight = 1, uiSeed;
        public bool pattern;
        public Vector2 uv0 = new Vector2(.1875f, .3125f), uv1 = new Vector2(.8125f, .6875f);
        public Vector2 st = Vector2.one, offset = Vector2.zero;
    }
    static void Check(bool value, string message) { if (!value) throw new Exception("Original highlight GPU: " + message); }
    static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    static Texture2D Constant(float red)
    {
        var texture = new Texture2D(1, 1, TextureFormat.RGBAFloat, false, true)
        { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
        texture.SetPixel(0, 0, new Color(red, .93f, .07f, .21f)); texture.Apply(); return texture;
    }
    static Texture2D Pattern(bool flare)
    {
        int n = flare ? PatternSize : 8;
        var texture = new Texture2D(n, n, TextureFormat.RGBAFloat, false, true)
        { hideFlags = HideFlags.HideAndDontSave, wrapMode = flare ? TextureWrapMode.Repeat : TextureWrapMode.Clamp,
            filterMode = flare ? FilterMode.Bilinear : FilterMode.Point };
        var pixels = new Color[n * n];
        for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            pixels[y * n + x] = new Color((float)(flare ? FlareTexel(x, y) : .05 + .05 * x + .015 * y), .93f, .07f, .21f);
        texture.SetPixels(pixels); texture.Apply(); return texture;
    }
    static double FlareTexel(int x, int y)
    {
        x = (x % PatternSize + PatternSize) % PatternSize; y = (y % PatternSize + PatternSize) % PatternSize;
        return .35 + .2 * Math.Sin(2 * Math.PI * (x + .5) / PatternSize) + .15 * Math.Cos(2 * Math.PI * (y + .5) / PatternSize);
    }
    static double SampleFlare(double u, double v)
    {
        double x = u * PatternSize - .5, y = v * PatternSize - .5;
        int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y); double fx = x - ix, fy = y - iy;
        return (FlareTexel(ix, iy) * (1 - fx) + FlareTexel(ix + 1, iy) * fx) * (1 - fy) +
            (FlareTexel(ix, iy + 1) * (1 - fx) + FlareTexel(ix + 1, iy + 1) * fx) * fy;
    }
    static double MaskSample(Case item)
    {
        if (!item.pattern) return item.mask;
        double u = item.uv0.x * item.st.x + item.offset.x, v = item.uv0.y * item.st.y + item.offset.y;
        int x = Math.Max(0, Math.Min(7, (int)Math.Floor(u * 8))), y = Math.Max(0, Math.Min(7, (int)Math.Floor(v * 8)));
        return .05 + .05 * x + .015 * y;
    }
    static Color Oracle(Case item, float clock, bool ui, float materialSeed, float uFlareScale, Color destination)
    {
        // Independent register transcription of original ps_4_0, offsets0060–0187,
        // and vs_4_0 offsets0116–0178 in Green-highlight-source. No production
        // include/function is loaded, invoked or parsed by this oracle.
        double r0w = MaskSample(item) * Intensity * 1.20000005;
        double uv0x = item.uv0.x * item.st.x + item.offset.x;
        double uv1x = item.uv1.x * item.st.x + item.offset.x;
        double perimeterX = uv0x * (1 - item.uvWeight) + uv1x * item.uvWeight;
        double time = clock / 20.0 + materialSeed + (ui ? item.uiSeed : 0);
        double r0x = perimeterX * uFlareScale + time * .0500000007;
        double r0y = time * 2.7 + r0w * .2;
        double sampledRed = item.pattern ? SampleFlare(r0x, r0y) : item.flare;
        r0x = sampledRed * item.red + r0w; //0109 mad
        r0x = (r0x * r0w + r0x * r0w) * FlareIntensity; //0118 dp2,0125 mul
        double alpha = (1 + item.alphaWeight * (item.red - 1)) * r0x * Colorize.w;
        if (ui) alpha *= item.vertexAlpha; // UI Canvas alpha compatibility only.
        Check(alpha >= 0 && alpha < 1, "Fixture left the unambiguous source-alpha blend interval");
        var result = new Color();
        for (int channel = 0; channel < 3; channel++)
        {
            double rgb = (Base[channel] + r0x * (Hot[channel] * r0x - Base[channel])) * ColorIntensity * Colorize[channel];
            result[channel] = (float)(rgb * alpha + destination[channel] * (1 - alpha));
        }
        // Source5/10 blend factors apply to alpha as well as RGB.
        result.a = (float)(alpha * alpha + destination.a * (1 - alpha)); return result;
    }
    static Color Draw(RenderTexture target, Mesh mesh, Material material, bool draw)
    {
        var oldView = Shader.GetGlobalMatrix("unity_MatrixV");
        var oldProjection = Shader.GetGlobalMatrix("glstate_matrix_projection");
        var oldVP = Shader.GetGlobalMatrix("unity_MatrixVP");
        var commands = new CommandBuffer { name = "Disposable original highlight arithmetic regression" };
        try
        {
            var view = Matrix4x4.Scale(new Vector3(1, 1, -1)) * Matrix4x4.Translate(new Vector3(0, 0, 5));
            var projection = GL.GetGPUProjectionMatrix(Matrix4x4.Ortho(-.7f, .7f, -.7f, .7f, .1f, 10), true);
            commands.SetRenderTarget(target); commands.ClearRenderTarget(true, true, new Color(.07f, .11f, .19f, .63f));
            commands.SetViewProjectionMatrices(view, projection);
            commands.SetGlobalMatrix("unity_MatrixVP", projection * view);
            if (draw) commands.DrawMesh(mesh, Matrix4x4.Rotate(Quaternion.Euler(90, 0, 0)), material, 0, 0);
            commands.SetViewProjectionMatrices(oldView, oldProjection); commands.SetGlobalMatrix("unity_MatrixVP", oldVP);
            Graphics.ExecuteCommandBuffer(commands);
        }
        finally { commands.Release(); }
        var previous = RenderTexture.active;
        var cpu = new Texture2D(1, 1, TextureFormat.RGBAFloat, false, true) { hideFlags = HideFlags.HideAndDontSave };
        try
        {
            RenderTexture.active = target; cpu.ReadPixels(new Rect(Size / 2, Size / 2, 1, 1), 0, 0); cpu.Apply(); return cpu.GetPixel(0, 0);
        }
        finally { RenderTexture.active = previous; UnityEngine.Object.DestroyImmediate(cpu); }
    }
    static void Compare(Color actual, Color expected, string name)
    {
        for (int i = 0; i < 4; i++) Check(Finite(actual[i]) && Mathf.Abs(actual[i] - expected[i]) < .002f,
            name + " channel" + i + " expected=" + expected + " actual=" + actual);
    }
    // The recovered plane is GPU-only in the player. Read its actual topology
    // through the Editor API and change attributes only on a disposable mesh.
    static Mesh TestPlane(Mesh source)
    {
        using var data = MeshUtility.AcquireReadOnlyMeshData(source);
        var plane = data[0];
        using var positions = new Unity.Collections.NativeArray<Vector3>(plane.vertexCount, Unity.Collections.Allocator.Temp);
        using var indices = new Unity.Collections.NativeArray<int>(plane.GetSubMesh(0).indexCount, Unity.Collections.Allocator.Temp);
        plane.GetVertices(positions);
        plane.GetIndices(indices, 0);
        var copy = new Mesh { hideFlags = HideFlags.HideAndDontSave };
        copy.SetVertices(positions);
        copy.SetIndices(indices, MeshTopology.Triangles, 0);
        return copy;
    }
    public static string Main()
    {
        Check(EditorApplication.isPlaying, "Play mode/current shader clock required");
        Check(SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat), "Linear float render target unavailable");
        var source = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/_Project/RecoveredInterface/AssetBundles/essential_base_global-mesh-0.unity3d/pPlane2.asset");
        Check(source != null && source.vertexCount == 32 && source.GetIndexCount(0) == 111, "Original highlight plane absent");
        var cases = new[]
        {
            new Case { name="zero-mask",mask=0,flare=.7f,red=1,alphaWeight=1 },
            new Case { name="zero-vertex-red",mask=.2f,flare=.65f,red=0,alphaWeight=.35f },
            new Case { name="half-vertex-red",mask=.25f,flare=.35f,red=.5f,alphaWeight=1 },
            new Case { name="full-vertex-red",mask=.4f,flare=.65f,red=1,alphaWeight=1 },
            new Case { name="no-flare",mask=.35f,flare=0,red=1,alphaWeight=.45f },
            new Case { name="planar-mask-radial-flare",pattern=true,red=.8f,alphaWeight=.6f,uiSeed=.37f },
            new Case { name="planar-flare-coordinate",pattern=true,red=.8f,alphaWeight=.6f,uvWeight=0,uiSeed=.71f },
            new Case { name="mixed-coordinate-and-ST",pattern=true,red=.65f,alphaWeight=.45f,uvWeight=.4f,
                st=new Vector2(.65f,.8f),offset=new Vector2(.07f,.04f),uiSeed=.19f },
            new Case { name="canvas-alpha",mask=.35f,flare=.6f,red=.75f,alphaWeight=.7f,vertexAlpha=.43f }
        };
        int checks = 0; var results = new List<string>();
        var previousTarget = RenderTexture.active;
        var target = new RenderTexture(Size, Size, 24, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear)
        { hideFlags = HideFlags.HideAndDontSave, antiAliasing = 1 };
        target.Create();
        try
        {
            foreach (bool ui in new[] { false, true })
            {
                var shader = Shader.Find(ui ? "HearthClone/UI/Source Hand Silhouette" : "HearthClone/Compatibility/Source Selection Highlight");
                Check(shader != null && shader.isSupported, "Actual highlight shader unavailable");
                var material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
                var mesh = TestPlane(source);
                try
                {
                    material.SetVector("_Color", Base); material.SetVector("_HiColor", Hot); material.SetVector("_Colorize", Colorize);
                    material.SetFloat("_Intensity", Intensity); material.SetFloat("_ColorIntensity", ColorIntensity);
                    material.SetFloat("_FlareIntensity", FlareIntensity); material.SetFloat("_VflareScale", .2f); material.SetFloat("_VflareSpeed", 2.7f);
                    float seed = .23f, uScale = ui ? .35f : .15f;
                    material.SetFloat("_Seed", seed); material.SetFloat("_UflareScale", uScale);
                    foreach (var item in cases)
                    {
                        var main = item.pattern ? Pattern(false) : Constant(item.mask);
                        var flare = item.pattern ? Pattern(true) : Constant(item.flare);
                        try
                        {
                            material.SetTexture("_MainTex", main); material.SetTexture("_FlareTex", flare);
                            material.SetTextureScale("_MainTex", item.st); material.SetTextureOffset("_MainTex", item.offset);
                            material.SetFloat("_ColorAlphaWeight", item.alphaWeight); material.SetFloat("_TexCoordTwoWeight", item.uvWeight);
                            mesh.uv = Enumerable.Repeat(item.uv0, 32).ToArray();
                            mesh.SetUVs(1, Enumerable.Repeat(new Vector4(item.uv1.x, item.uv1.y, item.uiSeed, 0), 32).ToList());
                            mesh.colors = Enumerable.Repeat(new Color(item.red, .12f, .91f, item.vertexAlpha), 32).ToArray();
                            // Use the stored mesh input if its color format quantizes.
                            item.red = mesh.colors[0].r; item.vertexAlpha = mesh.colors[0].a;
                            var background = Draw(target, mesh, material, false);
                            var actual = Draw(target, mesh, material, true);
                            float clock = Shader.GetGlobalVector("_Time").y;
                            Compare(actual, Oracle(item, clock, ui, seed, uScale, background), (ui ? "UI/" : "world/") + item.name);
                            checks++;
                        }
                        finally { UnityEngine.Object.DestroyImmediate(main); UnityEngine.Object.DestroyImmediate(flare); }
                    }
                    results.Add(ui ? "UI alpha/per-instance seed" : "world source material seed");
                }
                finally { UnityEngine.Object.DestroyImmediate(mesh); UnityEngine.Object.DestroyImmediate(material); }
            }
            return "PASS " + checks + " isolated actual-shader GPU cases versus independent source DXBC register oracle: red sampling, raw vectors, vertex-red/alpha weights, straight-alpha RGB+alpha blend, planar mask/radial flare UV selection+ST, current clock/seeds; " +
                string.Join(", ", results) + ". No scene/art/assets saved; in-game masks/appearance remain separate.";
        }
        finally { RenderTexture.active = previousTarget; target.Release(); UnityEngine.Object.DestroyImmediate(target); }
    }
}
