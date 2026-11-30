using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using HearthstoneClone.UI;

// Asset/selector regression. Root combat tests separately exercise real contact,
// acceptance snapshots, concurrent tails and menu/reset cleanup in Play mode.
public static class VerifyNativeAttackImpacts
{
    static int checks;
    static void Require(bool value, string message)
    {
        checks++;
        if (!value) throw new Exception("Original attack impact regression: " + message);
    }
    static bool Near(float a, float b) => Mathf.Abs(a - b) < .00001f;
    public static string Main()
    {
        checks = 0;
        var library = AssetDatabase.LoadAssetAtPath<NativeAttackImpactLibrary>(
            "Assets/_Project/Art/NativeAttackImpacts/NativeAttackImpacts.asset");
        Require(library != null && library.entries.Length == 3, "all three recovered tiers installed");
        int[] attacks = { int.MinValue, -1, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 9999, 10000, int.MaxValue };
        string[] tiers = { "medium", "medium", "small", "small", "small", "medium", "medium", "medium", null, null,
            "mega", "mega", "mega", "medium", "medium" };
        for (int i = 0; i < attacks.Length; i++)
            Require(library.Find(attacks[i])?.tier == tiers[i], "source ATK boundary " + attacks[i] + " selects " + (tiers[i] ?? "unavailable large"));
        foreach (var entry in library.entries)
        {
            Require(entry.prefab != null && Near(entry.lifetime, 7.016667f), entry.tier + " source finish marker and playable prefab");
            Require(entry.prefab.GetComponentsInChildren<MonoBehaviour>(true).Length == 0, entry.tier + " no original scripts can execute");
            Require(entry.prefab.GetComponentsInChildren<Animation>(true).All(a => !a.enabled && !a.playAutomatically),
                entry.tier + " mixed exports cannot execute animation events");
            Require(entry.prefab.GetComponentsInChildren<AudioSource>(true).Length == 0, entry.tier + " no duplicate automatic source audio");
            int expectedParticles = entry.tier == "small" ? 6 : entry.tier == "medium" ? 7 : 10;
            Require(entry.particles.Length == expectedParticles && entry.prefab.GetComponentsInChildren<ParticleSystem>(true).Length == expectedParticles,
                entry.tier + " exact source particle-system count");
            Require(entry.particles.All(p => Near(p.simulationSpeed, 1.5f) ||
                (entry.tier == "medium" && (p.path == "FX_Debris1_new" || p.path.EndsWith("/FX_Debris2_new")) && Near(p.simulationSpeed, 1))),
                entry.tier + " source absolute particle speeds");
            Require(entry.particles.All(p => p.playOnAwake == (entry.tier == "medium")), entry.tier + " exact source startup mode");
            Require(entry.events.Length == (entry.tier == "medium" ? 0 : 1), entry.tier + " source explicit particle event count");
            if (entry.events.Length > 0)
                Require(Near(entry.events[0].time, 0) && entry.events[0].children &&
                    entry.events[0].path == (entry.tier == "small" ? "FX_Debris2_new" : "FX_Debris1_new"),
                    entry.tier + " frame-zero recursive particle callback target");
            Require(entry.curves.Length == (entry.tier == "small" ? 0 : 1), entry.tier + " no invented missing-target animation");
            if (entry.curves.Length > 0)
            {
                var curve = entry.curves.Single();
                Require(curve.path == "Decal_Splat1_Quad" && curve.property == "_Color.a" &&
                    // Source key5 has outgoing slope0; key6 incoming slope-1.
                    // Their Hermite midpoint is .625, rather than a linear fade.
                    Near(curve.curve.Evaluate(0), 1) && Near(curve.curve.Evaluate(5), 1) && Near(curve.curve.Evaluate(5.5f), .625f) &&
                    Near(curve.curve.Evaluate(6), 0), entry.tier + " original decal hold/fade keys");
            }
            Require(entry.sounds.Length == (entry.tier == "small" ? 1 : 2), entry.tier + " exact source SoundDef count");
            var impact = entry.sounds.Single(s => s.path.EndsWith("/Impact sound"));
            Require(impact.clips.Length == 1 && impact.clips[0].name == (entry.tier == "mega" ? "FX_Minion_AttackImpactLarge" : "FX_Minion_AttackImpact") &&
                Near(impact.delay, 0) && Near(impact.pitchMin, .9f) && Near(impact.pitchMax, 1.1f) &&
                Near(impact.volumeMin, 1) && Near(impact.volumeMax, 1), entry.tier + " exact impact sound selection/ranges");
            if (entry.tier != "small")
            {
                var crowd = entry.sounds.Single(s => s.path.Contains("Crowd react"));
                string prefix = "tavern_crowd_play_reaction_" + (entry.tier == "mega" ? "very" : "quite") + "_positive_";
                Require(crowd.clips.Length == 5 && crowd.weights.All(w => Near(w, 1)) &&
                    crowd.clips.Select((c, i) => c.name == prefix + (i + 1)).All(v => v) && Near(crowd.delay, .1f) &&
                    Near(crowd.pitchMin, entry.tier == "mega" ? .8f : .9f) && Near(crowd.pitchMax, 1.1f) &&
                    Near(crowd.volumeMin, .8f) && Near(crowd.volumeMax, .8f), entry.tier + " exact crowd list/weights/delay/ranges");
            }
            Require(entry.sounds.All(s => s.clips.All(c => c != null && s.delay + c.length / s.pitchMin < entry.lifetime)),
                entry.tier + " original finish marker preserves longest low-pitch audio tail");
        }
        return "PASS " + checks + " attack-impact asset/selector checks; finite source ranges + fallback/missing large, exact startup/events, decal keys, embedded SoundDefs and complete audio tails. Runtime contact/reset checks separate.";
    }
}
