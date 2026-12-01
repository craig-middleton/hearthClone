using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using HearthstoneClone.Cards;
using HearthstoneClone.UI;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

// Targeted data binding only. Never rerun a historical board/card installer here.
public static class InstallVerifiedCardPortraits
{
    const string Manifest = "Docs/Recovery/Card-portrait-bindings.json";
    static void Require(bool condition, string message)
    { if (!condition) throw new Exception("Verified card portraits: " + message); }
    static string Hash(string path)
    {
        using (var hash = SHA256.Create())
            return BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant();
    }

    public static string Main()
    {
        var scene = EditorSceneManager.GetActiveScene();
        Require(!EditorApplication.isPlaying && !scene.isDirty && scene.path == "Assets/Scenes/HearthstoneTable.unity",
            "clean saved HearthstoneTable Edit scene required");
        var match = UnityEngine.Object.FindObjectsByType<EffectTester>(FindObjectsInactive.Include)
            .Single(e => e.gameObject.scene == scene);
        Require(match.cardPool.Count == 26, "review the changed live pool before installing");
        var entries = (JArray)JObject.Parse(File.ReadAllText(Manifest))["entries"];
        Require(entries.Count == 7 && entries.Select(e => (string)e["sourceCardId"]).Distinct().Count() == 7,
            "exact seven-card provenance required");
        var cards = entries.Select(e => match.cardPool.Single(c => c.sourceCardId == (string)e["sourceCardId"])).ToArray();
        var untouched = match.cardPool.Where(c => !cards.Contains(c)).Select(c => (card: c, artwork: c.artwork)).ToArray();
        // Validate every saved live asset and original binding before changing any card.
        for (int i = 0; i < entries.Count; i++)
        {
            var entry = entries[i]; var card = cards[i]; string asset = (string)entry["asset"];
            Require(AssetDatabase.GetAssetPath(card) == (string)entry["cardAsset"] && card.cardName == (string)entry["cardName"],
                "saved pool identity/path mismatch for " + (string)entry["sourceCardId"]);
            Require(File.Exists(asset) && Hash(asset) == (string)entry["pngSha256"], "copied original bytes differ for " + asset);
            Require(Hash((string)entry["desktopOriginal"]) == (string)entry["pngSha256"], "laptop original changed for " + asset);
            string current = AssetDatabase.GetAssetPath(card.artwork);
            Require(current == asset || (current == (string)entry["expectedOldSprite"] &&
                AssetDatabase.AssetPathToGUID(current) == (string)entry["expectedOldSpriteGuid"]),
                "unexpected existing portrait; refusing overwrite for " + card.cardName);
        }
        var portraits = new Sprite[entries.Count];
        for (int i = 0; i < entries.Count; i++)
        {
            string asset = (string)entries[i]["asset"];
            AssetDatabase.ImportAsset(asset, ImportAssetOptions.ForceSynchronousImport);
            var importer = AssetImporter.GetAtPath(asset) as TextureImporter;
            Require(importer != null, "PNG importer missing for " + asset);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            // Portrait alpha is source reflection data, not a transparency mask.
            // Preserve RGB at those pixels; NativeCardPaint already ignores alpha.
            importer.alphaIsTransparency = false;
            importer.mipmapEnabled = false;
            importer.sRGBTexture = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 2048;
            importer.spritePixelsPerUnit = 100;
            var settings = new TextureImporterSettings(); importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            var portrait = AssetDatabase.LoadAssetAtPath<Sprite>(asset);
            Require(portrait != null && portrait.rect.x == 0 && portrait.rect.y == 0 &&
                portrait.rect.width == portrait.texture.width && portrait.rect.height == portrait.texture.height,
                "source full-rectangle Sprite missing for " + asset);
            Require(Hash(asset) == (string)entries[i]["pngSha256"], "import changed original PNG bytes");
            portraits[i] = portrait;
        }
        int changed = 0;
        for (int i = 0; i < cards.Length; i++)
        {
            if (cards[i].artwork == portraits[i]) continue;
            cards[i].artwork = portraits[i];
            EditorUtility.SetDirty(cards[i]);
            AssetDatabase.SaveAssetIfDirty(cards[i]);
            changed++;
        }
        Require(untouched.All(c => c.card.artwork == c.artwork), "an unaffected card portrait changed");
        Require(!scene.isDirty, "targeted data installation unexpectedly changed the scene");
        return "Installed seven verified original CardDef portraits; CardData artwork changed=" + changed +
            ", unchanged other pool cards=" + untouched.Length + ". Original PNG hashes/full rectangles validated; no scene, name, font, geometry or broad asset save.";
    }
}
