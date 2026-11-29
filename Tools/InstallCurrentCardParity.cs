using System;
using System.Linq;
using HearthstoneClone.Cards;
using HearthstoneClone.Effects;
using HearthstoneClone.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Target the playable scene's existing cards. Never rerun a historical card/board installer.
public static class InstallCurrentCardParity
{
    const string Folder = "Assets/_Project/ScriptableObjects/CurrentParity";
    // Enable only after the current primary card library has been checked, not a Classic copy.
    static readonly bool VerifiedCurrentConeCost = true;
    static readonly bool VerifiedCurrentWispShieldbearer = true;
    static void Check(bool value, string message) { if (!value) throw new Exception(message); }
    static T Effect<T>(string name) where T : CardEffect
    {
        string path = Folder + "/" + name + ".asset";
        var effect = AssetDatabase.LoadAssetAtPath<T>(path);
        if (effect == null)
        {
            effect = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(effect, path);
        }
        return effect;
    }
    static void Save(UnityEngine.Object asset)
    {
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssetIfDirty(asset);
    }
    public static string Main()
    {
        var scene = EditorSceneManager.GetActiveScene();
        Check(!EditorApplication.isPlaying && !scene.isDirty && scene.path == "Assets/Scenes/HearthstoneTable.unity",
            "Clean HearthstoneTable Edit scene required");
        var match = UnityEngine.Object.FindObjectsByType<EffectTester>(FindObjectsInactive.Include)
            .Single(e => e.gameObject.scene == scene);
        Check(match.cardPool.Count == 26, "Review the changed playable pool before applying this targeted migration");
        if (!AssetDatabase.IsValidFolder(Folder))
            AssetDatabase.CreateFolder("Assets/_Project/ScriptableObjects", "CurrentParity");
        CardData Card(string name, string id)
        {
            var card = match.cardPool.Single(c => c.cardName == name);
            card.sourceCardId = id;
            return card;
        }

        // Distinct assets: the previous Deal3Damage is shared with the Arcane Bolt prototype.
        var fireEffect = Effect<DealDamageEffect>("FireballDamage"); fireEffect.damageAmount = 6; Save(fireEffect);
        var fire = Card("Fireball", "CS2_029"); fire.manaCost = 4;
        fire.onPlayEffect = fireEffect; fire.description = "Deal 6 damage."; Save(fire);
        var frostEffect = Effect<FrostDamageEffect>("FrostboltDamage"); frostEffect.damageAmount = 3; Save(frostEffect);
        var frost = Card("Frostbolt", "CS2_024"); frost.manaCost = 2;
        frost.onPlayEffect = frostEffect; frost.description = "Deal 3 damage to a character and <b>Freeze</b> it."; Save(frost);
        var blizzardEffect = Effect<EnemyBoardFrostDamageEffect>("BlizzardDamage"); blizzardEffect.damageAmount = 2; Save(blizzardEffect);
        var blizzard = Card("Blizzard", "CS2_028"); blizzard.manaCost = 6;
        blizzard.onPlayEffect = blizzardEffect; blizzard.description = "Deal 2 damage to all enemy minions and <b>Freeze</b> them."; Save(blizzard);
        var boltEffect = Effect<ManathirstDamageEffect>("ArcaneBoltDamage");
        boltEffect.damageAmount = 2; boltEffect.upgradedDamageAmount = 3; boltEffect.manaThreshold = 8; Save(boltEffect);
        var bolt = Card("Arcane Bolt", "RLK_843"); bolt.manaCost = 1;
        bolt.onPlayEffect = boltEffect; bolt.description = "Deal 2 damage.\n<b>Manathirst (8):</b> Deal 3 damage instead."; Save(bolt);
        var flameEffect = Effect<EnemyBoardDamageEffect>("FlamestrikeDamage"); flameEffect.damageAmount = 5; Save(flameEffect);
        var flame = Card("Flamestrike", "CS2_032"); flame.manaCost = 7;
        flame.onPlayEffect = flameEffect; flame.description = "Deal 5 damage to all enemy minions."; Save(flame);
        var explosion = Card("Arcane Explosion", "CS2_025"); Save(explosion);
        var grizzly = Card("Ironfur Grizzly", "CS2_125"); Save(grizzly);
        var rider = Card("Wolf Rider", "CS2_124"); Save(rider);
        if (VerifiedCurrentConeCost)
        {
            var cone = Card("Cone of Cold", "EX1_275"); cone.manaCost = 3;
            cone.description = "<b>Freeze</b> a minion and the minions next to it, and deal 1 damage to them."; Save(cone);
        }
        if (VerifiedCurrentWispShieldbearer)
        {
            var wisp = Card("Wisp", "CS2_231"); wisp.manaCost = 0; wisp.attack = 1; wisp.health = 1; Save(wisp);
            var shield = Card("Shieldbearer", "EX1_405"); shield.manaCost = 1;
            shield.attack = 0; shield.health = 4; shield.hasTaunt = true; Save(shield);
        }
        // Cost/stats/description are bound live by NativeCardFace. Only names are baked;
        // names, original artwork, fonts and approved native geometry are unchanged here.
        Check(!scene.isDirty, "Card migration unexpectedly changed the scene");
        return "Current verified spell corrections, three-mana Cone, zero-mana Wisp and one-mana 0/4 Shieldbearer installed using original identities and isolated effect data. Original card art/fonts/geometry preserved; no scene or broad asset save.";
    }
}
