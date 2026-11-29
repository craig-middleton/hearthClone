using System;
using System.IO;
using System.Linq;
using HearthstoneClone.UI;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Targeted motion/launch authoring only. Never samples exported mixed clips or
// instantiates source fixtures; impact rendering remains a separate recovery step.
public static class InstallNativeAttacks
{
    const string Folder = "Assets/_Project/Art/NativeAttacks/";
    const string ScenePath = "Assets/Scenes/HearthstoneTable.unity";
    const string LaunchKey = "FX_Minion_AttackLaunch.wav:84aa8fcefb2bd49459fc5649299b8d17";

    static void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
    }

    static bool Close(float actual, float expected) => Mathf.Abs(actual - expected) < .00001f;

    static JToken State(JObject config, int type)
        => config["attackStates"].Single(state => (int)state["stateType"] == type);

    static AnimationClip Clip(JToken animation)
    {
        string path = (string)animation["clipAsset"];
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        Check(clip != null, "Missing recovered original attack clip " + path);
        return clip;
    }

    static JToken CasterAnimation(JToken state, string expectedName)
    {
        var animation = state["animations"].Single(item => (int)item["target"] == 1);
        var settings = animation["sourceSettings"];
        Check((string)animation["path"] == "" && (string)settings["m_GameObject"]["fileID"] == "0",
            "Original attack pose no longer targets the external caster root");
        Check((string)settings["m_Enabled"] == "1" && Close((float)settings["m_AnimSpeed"], 1) &&
            Close((float)settings["m_CrossFadeSec"], 0) && Close((float)state["sourceSettings"]["m_StartDelaySec"], 0),
            "Original attack caster speed/delay/crossfade changed");
        Check(Path.GetFileNameWithoutExtension((string)animation["clipAsset"]) == expectedName,
            "Unexpected source attack caster clip");
        return animation;
    }

    static float EventTime(JToken state, string functionName, float expected)
    {
        var clips = state["animations"].Where(item => (int)item["target"] == 0).Select(Clip).ToArray();
        var events = clips.SelectMany(AnimationUtility.GetAnimationEvents)
            .Where(item => item.functionName == functionName).ToArray();
        Check(events.Length == 1 && Close(events[0].time, expected),
            "Missing/changed original attack event " + functionName);
        return events[0].time;
    }

    static NativeAttackLibrary.Pose BakePose(AnimationClip clip)
    {
        var pose = new NativeAttackLibrary.Pose();
        int count = 0;
        foreach (var binding in AnimationUtility.GetCurveBindings(clip))
        {
            // Euler editor hints are redundant with the original quaternion channels.
            if (binding.propertyName.StartsWith("m_LocalEulerAnglesHint.")) continue;
            Check(binding.type == typeof(Transform) && string.IsNullOrEmpty(binding.path),
                "Unexpected non-root/source attack transform binding in " + clip.name);
            string field = binding.propertyName.StartsWith("m_LocalPosition.") ? "p" :
                binding.propertyName.StartsWith("m_LocalRotation.") ? "r" :
                binding.propertyName.StartsWith("m_LocalScale.") ? "s" : null;
            Check(field != null, "Unsupported source attack pose channel " + binding.propertyName);
            var member = typeof(NativeAttackLibrary.Pose).GetField(field + binding.propertyName.Last());
            Check(member != null, "Unexpected source attack pose axis " + binding.propertyName);
            var source = AnimationUtility.GetEditorCurve(clip, binding);
            Check(source != null && source.length > 0, "Empty original attack pose curve");
            var curve = new AnimationCurve(source.keys) { preWrapMode = source.preWrapMode, postWrapMode = source.postWrapMode };
            member.SetValue(pose, curve);
            count++;
        }
        Check(count == 10, "Original root attack pose must contain position3/rotation4/scale3");
        return pose;
    }

    public static string Main()
    {
        var scene = EditorSceneManager.GetActiveScene();
        Check(!EditorApplication.isPlaying && !scene.isDirty && scene.path == ScenePath,
            "Clean HearthstoneTable Edit scene required");
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        var config = JObject.Parse(File.ReadAllText(Folder + "SourceConfiguration.json"));
        var birth = State(config, 1);
        var death = State(config, 5);
        var readyClip = Clip(CasterAnimation(birth, "AllyInPlay_ReadyAttack"));
        var finishClip = Clip(CasterAnimation(death, "AllyInPlay_FinishAttack"));
        var ready = BakePose(readyClip);
        var finish = BakePose(finishClip);
        float birthDuration = EventTime(birth, "OnStateFinished", .53333336f);
        float finishEventTime = EventTime(death, "OnSpellFinished", .51666665f);
        EventTime(death, "OnStateFinished", .53333336f);
        var controller = config["controllerSettings"];
        float travelDuration = (float)controller["m_AllyInfo"]["m_MoveToTargetDuration"];
        Check(Close(travelDuration, .12f) && (int)controller["m_AllyInfo"]["m_MoveToTargetEaseType"] == 21,
            "Original minion attack controller is no longer .12-second linear travel");
        float impactOffset = (float)controller["m_SourceImpactOffset"];
        Check(Close(impactOffset, -.25f), "Original source impact offset changed");
        var launch = config["sounds"].Single(sound => sound["clips"].Any(clip => (string)clip["audioKey"] == LaunchKey));
        var launchSettings = launch["soundDefSettings"];
        Check(Close((float)launchSettings["m_RandomPitchMin"], 1) && Close((float)launchSettings["m_RandomPitchMax"], 1) &&
            Close((float)launchSettings["m_RandomVolumeMin"], 1) && Close((float)launchSettings["m_RandomVolumeMax"], 1),
            "Original launch SoundDef pitch/volume changed");
        var launchClip = AssetDatabase.LoadAssetAtPath<AudioClip>((string)launch["clips"].Single()["asset"]);
        Check(launchClip != null, "Exact recovered attack launch WAV missing");
        var match = UnityEngine.Object.FindObjectsByType<EffectTester>(FindObjectsInactive.Include)
            .Single(item => item.gameObject.scene == scene);
        Check(match.battleEffects != null && match.battleEffects.gameObject.scene == scene,
            "Expected existing match BattleEffects in the playable scene");

        var library = AssetDatabase.LoadAssetAtPath<NativeAttackLibrary>(Folder + "NativeAttacks.asset");
        if (library == null)
        {
            library = ScriptableObject.CreateInstance<NativeAttackLibrary>();
            AssetDatabase.CreateAsset(library, Folder + "NativeAttacks.asset");
        }
        library.ready = ready;
        library.finish = finish;
        library.birthDuration = birthDuration;
        library.travelDuration = travelDuration;
        // The return belongs to the source ZonePlay layout, not the caster-local
        // FinishAttack clip or AttackSpellController's HERO-only moveBack duration.
        // ZonePlay::.ctor IL0037/003d and IL0042/0048 set transition/base time to 1.
        library.returnDuration = 1f;
        library.finishEventTime = finishEventTime;
        library.sourceImpactOffset = impactOffset;
        library.launch = launchClip;
        EditorUtility.SetDirty(library);

        var effects = match.battleEffects;
        var presentation = effects.GetComponent<NativeAttackPresentation>();
        if (presentation == null) presentation = effects.gameObject.AddComponent<NativeAttackPresentation>();
        presentation.library = library;
        effects.originalAttacks = presentation;
        foreach (var component in new Component[] { presentation, effects })
        {
            if (PrefabUtility.IsPartOfPrefabInstance(component)) PrefabUtility.RecordPrefabInstancePropertyModifications(component);
            EditorUtility.SetDirty(component);
        }
        // Save only the intended library and playable scene, not unrelated dirty assets.
        AssetDatabase.SaveAssetIfDirty(library);
        EditorSceneManager.MarkSceneDirty(scene);
        Check(EditorSceneManager.SaveScene(scene), "Could not save the native attack scene binding");
        return "Original caster root ReadyAttack/FinishAttack channels baked safely; .53333336s birth event, .12s linear travel, source 1s zone return, .51666665s spell-finish event, -.25 impact offset and exact launch WAV installed. Impact rendering is not installed by this tool.";
    }
}
