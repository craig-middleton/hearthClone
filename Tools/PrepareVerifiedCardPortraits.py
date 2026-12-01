"""Copy seven exact laptop portraits after validating original CardDef bindings.

Reads installed Unity bundles/type trees using existing recovery readers; it never
loads client gameplay code. Existing project art/data is never rewritten here.
Unity imports/binds the new PNGs through InstallVerifiedCardPortraits separately.
"""
from pathlib import Path
import hashlib
import importlib.util
import json
import re
import sys

sys.dont_write_bytecode = True
P = Path(__file__).resolve().parent.parent
RECOVERY = P.parent.parent / 'recovery'
BUNDLES = Path.home() / '.local/share/Steam/steamapps/compatdata/2505554610/pfx/drive_c/Program Files (x86)/Hearthstone/Data/Win'
TEXTURES = Path.home() / 'Desktop/Hearthstone Export/Texture2D'
DESTINATION = P / 'Assets/_Project/Art/VerifiedCardPortraits'
MANIFEST = P / 'Docs/Recovery/Card-portrait-bindings.json'

# Card identity, current live data asset and old Sprite are deliberately explicit.
# No identity is guessed from a title or the prototype's artwork.
TARGETS = [
    ('CS2_125', 'Ironfur Grizzly', 'Assets/_Project/ScriptableObjects/KeywordMinions/IronfurGrizzly.asset',
     'df2460857a02ceb3180b5ccba337a994', 'carddef_base_global-244154c1-prefab-0.unity3d', 1054636668620719842,
     'W6_239_D.psd:e8898c484b485ae4fb9aa832b1310b79'),
    ('CS2_124', 'Wolf Rider', 'Assets/_Project/ScriptableObjects/KeywordMinions/WolfRider.asset',
     '46cdd99b549f96c32b2e075a057c24e8', 'carddef_base_global-244154c1-prefab-0.unity3d', 7852410957058295740,
     'W11_116_D.psd:2b61061d91a8c0045a1815daf6202511'),
    ('CS2_028', 'Blizzard', 'Assets/_Project/Art/HearthstoneTable/Cards/TestCard_Blizzard.asset',
     '05e4dd13d0ec16ae383c2f88061894e4', 'carddef_base_global-775a814d-prefab-0.unity3d', -8552064318796770055,
     'R6_a081_D.psd:2276eb5b2151c5b4b9b999aeec76ceab'),
    ('CS2_231', 'Wisp', 'Assets/_Project/Art/HearthstoneTable/Cards/TestCard_Wisp.asset',
     '65dd97da35f45c877b1610e43ed59bd5', 'carddef_base_global-775a814d-prefab-0.unity3d', 1134873760715370303,
     'W2_332_D.psd:e222f023b4041ad41b704404f8578cb1'),
    ('EX1_405', 'Shieldbearer', 'Assets/_Project/Art/HearthstoneTable/Cards/TestCard_Shieldbearer.asset',
     'd3549d0d87d873ffa9d6ed452f30c2bd', 'carddef_base_global-775a814d-prefab-1.unity3d', -1140087001813868547,
     'W5_186_D.psd:434e4d503a1a61145a553fd996fc9f28'),
    ('EX1_275', 'Cone of Cold', 'Assets/_Project/ScriptableObjects/MageSpells/ConeofCold.asset',
     '3272684a39b5b914586d94ee49f9dc26', 'carddef_base_global-775a814d-prefab-1.unity3d', 5570633222450065568,
     'W12_a049(EA)_D.psd:cefba6a957f679b44a5e81a7393d67c8'),
    ('RLK_843', 'Arcane Bolt', 'Assets/_Project/Art/HearthstoneTable/Cards/TestCard_ArcaneBolt.asset',
     'bf0fc3a86384bbd3291fe7f6a78bdd4d', 'carddef_base_global-7a441cb3-prefab-2.unity3d', -4139930857884974374,
     'HS27-159_S.tif:b745f8cfcab4434783fca255dac126a1'),
]


def module(name, filename):
    spec = importlib.util.spec_from_file_location(name, RECOVERY / filename)
    value = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(value)
    return value


def sha(raw):
    return hashlib.sha256(raw).hexdigest()


def guid(path):
    return re.search(r'^guid: (\w+)', Path(str(path) + '.meta').read_text(), re.M)[1]


def main():
    unpacker = module('portrait_bundle_reader', 'unbundle-corner-audio.py')
    reader = module('portrait_type_tree_reader', 'read-corner-serialized.py')
    index = {}
    for meta in (P / 'Assets').rglob('*.meta'):
        match = re.search(r'^guid: (\w+)', meta.read_text(errors='replace'), re.M)
        if match:
            index[match[1]] = meta.with_suffix('')
    cache, entries = {}, []
    # Validate every source before copying any PNG.
    for identity, name, card_asset, old_guid, bundle_name, pid, logical in TARGETS:
        if bundle_name not in cache:
            bundle = BUNDLES / bundle_name
            cache[bundle_name] = [(cab, reader.Ser(raw)) for cab, raw in unpacker.unpack_bundle(bundle)]
        cab, serialized = next((cab, s) for cab, s in cache[bundle_name] if pid in s.objects)
        definition = reader.read_object(serialized, pid)
        game_object = reader.read_object(serialized, definition['#374']['m_PathID'])
        assert game_object['#427'] == identity, ('CardDef identity changed', identity, game_object)
        assert definition['m_PortraitTexturePath'] == logical, ('CardDef portrait changed', identity)
        filename = Path(logical.split(':')[0]).stem + '.png'
        original, target = TEXTURES / filename, DESTINATION / filename
        raw = original.read_bytes()
        assert raw[:8] == b'\x89PNG\r\n\x1a\n', original
        if target.exists():
            assert target.read_bytes() == raw, ('Existing verified portrait differs; refusing overwrite', target)
        card_text = (P / card_asset).read_text()
        assert re.search(r'^  sourceCardId: (\S+)', card_text, re.M)[1] == identity
        assert re.search(r'^  cardName: (.+)', card_text, re.M)[1] == name
        current = re.search(r'^  artwork: \{fileID: \d+, guid: (\w+)', card_text, re.M)[1]
        allowed = {old_guid}
        if Path(str(target) + '.meta').exists():
            allowed.add(guid(target))
        assert current in allowed, ('Unexpected existing card binding', card_asset, current)
        old_sprite = index[old_guid]
        sprite_text = old_sprite.read_text()
        old_texture_guid = re.search(r'^    texture: \{fileID: \d+, guid: (\w+)', sprite_text, re.M)[1]
        entries.append({'sourceCardId': identity, 'cardName': name, 'cardAsset': card_asset,
            'expectedOldSpriteGuid': old_guid, 'expectedOldSprite': str(old_sprite.relative_to(P)),
            'expectedOldTexture': str(index[old_texture_guid].relative_to(P)),
            'sourceBundle': bundle_name, 'sourceBundleSha256': sha((BUNDLES / bundle_name).read_bytes()),
            'sourceCab': cab, 'sourceCardDefPathId': str(pid),
            'sourceGameObjectPathId': str(definition['#374']['m_PathID']),
            'sourceLogicalPortrait': logical, 'sourceLogicalGuid': logical.split(':')[1],
            'desktopOriginal': str(original), 'pngBytes': len(raw), 'pngSha256': sha(raw),
            'asset': str(target.relative_to(P)), 'import': 'Single Sprite, full rectangle; source RGB/alpha retained, no hand crop'})
    DESTINATION.mkdir(exist_ok=True)
    for entry in entries:
        target = P / entry['asset']
        if not target.exists():
            target.write_bytes(Path(entry['desktopOriginal']).read_bytes())
    result = {'purpose': 'Correct only seven verified live CardData portrait bindings using original laptop bytes.',
        'sourceBundleRoot': str(BUNDLES), 'desktopTextureRoot': str(TEXTURES),
        'identityProof': 'Original CardDef m_GameObject resolves to the exact sourceCardId GameObject name; m_PortraitTexturePath supplies the logical portrait key.',
        'unchanged': 'Other four verified portraits, all fifteen unmapped cards, names, fonts, geometry, rules, scene, source images and recovered source GUID assets.',
        'entries': entries}
    temporary = MANIFEST.with_suffix('.json.tmp')
    temporary.write_text(json.dumps(result, indent=2) + '\n')
    temporary.replace(MANIFEST)
    print('Prepared seven byte-identical original PNGs and CardDef provenance; no CardData/scene/source asset changed.')


if __name__ == '__main__':
    main()
