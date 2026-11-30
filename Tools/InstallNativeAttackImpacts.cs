using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using HearthstoneClone.UI;
using Newtonsoft.Json.Linq;

// Data/prefab installation only. Combat scene binding belongs to the caller.
public static class InstallNativeAttackImpacts
{
    const string Folder = "Assets/_Project/Art/NativeAttackImpacts/";
    [Serializable] public sealed class Binding { public string asset, shaderName; public string[] activeProperties; }
    [Serializable] public sealed class Data { public NativeAttackImpactLibrary.Entry[] entries; public Binding[] materials; }
    static Transform At(Transform root, string path) => string.IsNullOrEmpty(path) ? root : root.Find(path);
    static float Number(Material source, Binding binding, string property, float fallback)
        => binding.activeProperties.Contains(property) ? SourceMaterialProperties.Float(source, property) : fallback;
    static Color ColorValue(Material source, Binding binding, string property)
        => binding.activeProperties.Contains(property) ? SourceMaterialProperties.Color(source, property) : Color.white;

    static Material MaterialFor(Material source, Data data)
    {
        string sourcePath = AssetDatabase.GetAssetPath(source);
        var binding = data.materials.Single(b => b.asset == sourcePath);
        string path = Folder + source.name.Replace(" ", "_") + "_Compatibility.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        bool urp = binding.shaderName == "Universal Render Pipeline/Particles/Simple Lit";
        var shader = Shader.Find(urp ? binding.shaderName : "HearthClone/Prototype/Fireball Source Surface");
        if (shader == null || !shader.isSupported) throw new Exception("Unavailable compatible impact shader " + binding.shaderName);
        if (material == null)
        {
            material = new Material(shader);
            material.name = Path.GetFileNameWithoutExtension(path);
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = shader;
        if (urp)
        {
            // This recovered material already contains exported URP properties.
            // Copy those saved properties, without mutating its original asset.
            EditorUtility.CopySerialized(source, material);
            material.shader = shader;
            if (SourceMaterialProperties.Texture(source, "_BaseMap") == null)
                throw new Exception("Missing original URP impact paint " + source.name);
        }
        else
        {
            int kind = binding.shaderName == "Hero/Unlit/Unlit_Cutout" ? 3
                : binding.shaderName == "Hero/Particle/Particles_Transparent" ? 5
                : binding.shaderName == "Hero/Particle/Particle Additive + 1" ? 1
                : binding.shaderName == "Hero/Additive/Additive" ? 0
                : throw new Exception("Unaudited impact shader family " + binding.shaderName);
            Texture texture = SourceMaterialProperties.Texture(source, "_MainTex");
            if (texture == null) throw new Exception("Missing original impact paint " + source.name);
            material.SetTexture("_MainTex", texture);
            material.SetTextureScale("_MainTex", SourceMaterialProperties.Scale(source, "_MainTex"));
            material.SetTextureOffset("_MainTex", SourceMaterialProperties.Offset(source, "_MainTex"));
            material.SetColor("_Color", ColorValue(source, binding, "_Color"));
            material.SetColor("_TintColor", ColorValue(source, binding, "_TintColor"));
            material.SetFloat("_ColorMul", kind == 5 ? 2 : Number(source, binding, "_ColorMul", 1));
            material.SetFloat("_Intensity", Number(source, binding, "_Intensity", 1));
            material.SetFloat("_Alpha", Number(source, binding, "_Alpha", 1));
            material.SetFloat("_offsetU", Number(source, binding, "_offsetU", 0));
            material.SetFloat("_offsetV", Number(source, binding, "_offsetV", 0));
            material.SetFloat("_Cutoff", Number(source, binding, "_Cutoff", 0));
            material.SetFloat("_Kind", kind);
            material.SetFloat("_SourceAlpha", 1);
            material.SetFloat("_SrcBlend", kind == 3 ? 1 : Number(source, binding, "_RgbSrcBlend", 5));
            material.SetFloat("_DstBlend", kind == 3 ? 0 : Number(source, binding, "_RgbDstBlend", 1));
            material.SetFloat("_ZWrite", kind == 3 ? 1 : 0);
            material.renderQueue = kind == 3 ? 2450 : 3000;
        }
        EditorUtility.SetDirty(material);
        return material;
    }

    public static string Main()
    {
        if (EditorApplication.isPlaying) throw new Exception("Edit mode required for attack-impact assets");
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        string json = File.ReadAllText(Folder + "SourceConfiguration.json");
        // Runtime Entry is a compiled Unity-serializable type. Editor helper
        // Binding may live in the task runner's dynamic assembly, which Unity's
        // serializer can silently omit. Read this plain metadata with JObject.
        var data = JsonUtility.FromJson<Data>(json);
        var document = JObject.Parse(json);
        data.materials = document["materials"].Select(token => new Binding
        {
            asset = (string)token["asset"], shaderName = (string)token["shaderName"],
            activeProperties = token["activeProperties"].Select(property => (string)property).ToArray()
        }).ToArray();
        if (data == null || data.entries == null || data.entries.Length != 3 || data.materials == null || data.materials.Length != 10)
            throw new Exception("Incomplete attack-impact JSON: entries=" + (data?.entries?.Length.ToString() ?? "null") +
                ", materials=" + (data?.materials?.Length.ToString() ?? "null") + "; rerun preparation before installing");
        var library = AssetDatabase.LoadAssetAtPath<NativeAttackImpactLibrary>(Folder + "NativeAttackImpacts.asset");
        if (library == null)
        {
            library = ScriptableObject.CreateInstance<NativeAttackImpactLibrary>();
            AssetDatabase.CreateAsset(library, Folder + "NativeAttackImpacts.asset");
        }
        foreach (var entry in data.entries)
        {
            var template = AssetDatabase.LoadAssetAtPath<GameObject>(entry.sourcePrefab);
            if (template == null) throw new Exception("Missing safe original impact " + entry.sourcePrefab);
            var actor = UnityEngine.Object.Instantiate(template);
            try
            {
                actor.name = "OriginalAttackImpact_" + entry.tier;
                foreach (var animation in actor.GetComponentsInChildren<Animation>(true))
                { animation.enabled = false; animation.playAutomatically = false; }
                foreach (var animator in actor.GetComponentsInChildren<Animator>(true)) animator.enabled = false;
                if (actor.GetComponentsInChildren<MonoBehaviour>(true).Length != 0)
                    throw new Exception("Impact source unexpectedly contains executable scripts");
                foreach (var renderer in actor.GetComponentsInChildren<Renderer>(true))
                {
                    renderer.sharedMaterials = renderer.sharedMaterials.Select((source, index) =>
                    {
                        if (source != null) return MaterialFor(source, data);
                        var particles = renderer as ParticleSystemRenderer;
                        if (particles != null && index == 1 && !particles.GetComponent<ParticleSystem>().trails.enabled) return null;
                        throw new Exception("Null active impact material " + renderer.name);
                    }).ToArray();
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
                    renderer.receiveShadows = false;
                }
                foreach (var particle in entry.particles)
                    if (At(actor.transform, particle.path)?.GetComponent<ParticleSystem>() == null)
                        throw new Exception("Original particle target missing " + particle.path);
                foreach (var command in entry.events)
                    if (At(actor.transform, command.path)?.GetComponent<ParticleSystem>() == null)
                        throw new Exception("Original particle event target missing " + command.path);
                foreach (var curve in entry.curves)
                {
                    if (curve.property != "_Color.a" || At(actor.transform, curve.path)?.GetComponent<Renderer>() == null)
                        throw new Exception("Unaudited impact animation channel " + curve.property);
                    curve.curve = new AnimationCurve(curve.keys.Select(k => new Keyframe(k.time, k.value, k.inSlope, k.outSlope,
                        k.inWeight, k.outWeight) { weightedMode = (WeightedMode)k.weightedMode }).ToArray());
                    curve.curve.preWrapMode = curve.curve.postWrapMode = WrapMode.ClampForever;
                }
                foreach (var sound in entry.sounds)
                {
                    if (At(actor.transform, sound.path) == null) throw new Exception("Original SoundDef target missing " + sound.path);
                    sound.clips = sound.clipPaths.Select(p => AssetDatabase.LoadAssetAtPath<AudioClip>(p)).ToArray();
                    if (sound.clips.Any(c => c == null) || sound.clips.Length != sound.weights.Length || sound.weights.Sum() <= 0)
                        throw new Exception("Invalid recovered SoundDef " + sound.path);
                    if (sound.clips.Any(c => sound.delay + c.length / sound.pitchMin > entry.lifetime))
                        throw new Exception("Source lifetime would cut an original sound tail " + sound.path);
                }
                entry.prefab = PrefabUtility.SaveAsPrefabAsset(actor, Folder + actor.name + "_Playable.prefab");
            }
            finally { UnityEngine.Object.DestroyImmediate(actor); }
        }
        library.entries = data.entries;
        EditorUtility.SetDirty(library);
        AssetDatabase.SaveAssets();
        return "Installed original small/medium/mega impact prefabs, exact particle data, source decal curve and embedded weighted sounds. Large ATK6-7 remains unavailable; no scene changed.";
    }
}
