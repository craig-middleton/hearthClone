"""Prove the ordinary GAME_005 hand Summon binding using original data only.

Reads installed UnityFS/type trees, original prefab YAML and managed IL. Never
loads client code, plays a source actor or changes production assets.
"""
from pathlib import Path
import hashlib
import importlib.util
import json
import re
import runpy
import struct
import yaml

P = Path(__file__).resolve().parent.parent
R = P.parent.parent / 'recovery'
S = R / 'Interface-native-source/ExportedProject/Assets'
B = Path.home() / '.local/share/Steam/steamapps/compatdata/2505554610/pfx/drive_c/Program Files (x86)/Hearthstone/Data/Win'
D = P / 'Docs/Recovery/Coin-card-binding-source'
BASE = runpy.run_path(str(P / 'Tools/PrepareOriginalMulliganTransition.py'))

def sha(p):
    return hashlib.sha256(p.read_bytes()).hexdigest()

def module(name, path):
    spec = importlib.util.spec_from_file_location(name, path)
    result = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(result)
    return result

def blocks(p):
    return {int(i): (int(c), next(iter(yaml.safe_load(v).values())))
            for c, i, v in re.findall(r'--- !u!(\d+) &(-?\d+)\n(.*?)(?=--- !u!|\Z)', p.read_text(), re.S)}

def main():
    unpack = module('coin_binding_unbundle', R / 'unbundle-corner-audio.py')
    reader = module('coin_binding_serialized', R / 'read-corner-serialized.py')
    bundle = B / 'carddef_base_global-244154c1-prefab-1.unity3d'
    wanted = 4442805947996811336
    cab, serialized = next((cab, reader.Ser(raw)) for cab, raw in unpack.unpack_bundle(bundle)
                           if cab == 'CAB-44a1731e53dbbbf681a40ead8d1bfe82')
    definition = reader.read_object(serialized, wanted)
    go = reader.read_object(serialized, definition['#374']['m_PathID'])
    assert go['#427'] == 'GAME_005'
    assert definition['m_SpellTableOverrides']['#49'] == []
    assert definition['m_CustomSummonSpellPath'] == ''
    D.mkdir(exist_ok=True)
    (D / 'GAME_005.CardDef.json').write_text(json.dumps(definition, indent=2) + '\n')
    folder = S / 'AssetBundles/essential_base_global-prefab-0.unity3d'
    actor = folder / 'Card_Hand_Ability.prefab'
    table = folder / 'Card_Hand_Ability_SpellTable.prefab'
    summon = folder / 'Card_Hand_Ability_SummonIn.prefab'
    assert 'm_spellTablePrefab: Card_Hand_Ability_SpellTable.prefab:62c19ebc0789b4f00b9f393b17349cb2' in actor.read_text()
    table_obj = next(v for c, v in blocks(table).values() if c == 114)
    entry = next(v for v in table_obj['m_Table'] if v['m_Type'] == 2)
    assert entry['m_SpellPrefabName'] == 'Card_Hand_Ability_SummonIn.prefab:58d7bdf9c104f4c1fb04bd97e3435ebc'
    fsm = next(v['fsm'] for c, v in blocks(summon).values() if c == 114 and 'fsm' in v)
    birth = next(v for v in fsm['states'] if v['name'] == 'Birth')['actionData']
    data = bytes.fromhex(birth['byteData'])
    birth_text = summon.read_text().split('    - name: Birth\n', 1)[1].split('    - name: State 1\n', 1)[0]
    position_hex = re.search(r'^        paramDataPos: (\w+)$', birth_text, re.M)[1]
    positions = struct.unpack('<' + 'i' * (len(position_hex) // 8), bytes.fromhex(position_hex))
    wait = struct.unpack_from('<f', data, positions[birth['paramName'].index('time')])[0]
    assert wait == .5
    database = Path.home() / 'Desktop/Hearthstone Card Database'
    cards = json.loads((database / 'Cards.json').read_text())
    coin = next(v for v in cards if v['cardId'] == 'GAME_005')
    overrides = database / 'All tables (raw)/CARD_SET_SPELL_OVERRIDE.txt'
    override_text = overrides.read_text()
    assert re.search(r'int size = 1\s', override_text)
    assert 'int m_cardSetId = 1143' in override_text
    assert 'string m_spellType = "SUMMON_IN_FORGE"' in override_text
    queries = {
        'Card-actor-path': ('^Card$', '^DetermineActorPathForZone$'),
        'ActorNames-hand': ('^ActorNames$', '^(GetHandActor|GetHandActorByTags|GetNameWithPremiumType)$'),
        'Actor-LoadSpell': ('^Actor$', '^(LoadSpell|AssignSpells)$'),
        'Card-spell-overrides': ('^Card$', '^(GetSpellTableOverride|ActivateActorSpell)$'),
        'CardSet-spell-override': ('^GameDbfIndex$', '^GetCardSetSpellOverride$'),
        'Summon-state-callback': ('^HutongGames.PlayMaker.Actions.SpellStateAction$', '^OnEnter$'),
    }
    outputs = []
    for name, (t, m) in queries.items():
        output = D / (name + '.il.txt')
        output.write_text(BASE['read'](t, m))
        outputs.append(dict(path=str(output.relative_to(P)), sha256=sha(output), typeRegex=t, methodRegex=m))
    names = BASE['read']('^ActorNames$', '^\\.cctor$')
    head = names[:names.index('  IL_001d:')]
    (D / 'ActorNames-default-ability.il.txt').write_text(head + '  // Remaining dictionary entries omitted; original offsets preserved.\n')
    playmaker = BASE['MANAGED'].parent / 'Blizzard.T5.PlayMaker.Runtime.dll'
    (D / 'PlayAnimation-waits.il.txt').write_text(BASE['read']('^HutongGames.PlayMaker.Actions.PlayAnimation$', '^(DoPlayAnimation|OnUpdate)$', playmaker))
    record = dict(
        scope='Ordinary base GAME_005, friendly visible hand, non-premium, no server/runtime actor override. Not every cosmetic Coin identity.',
        method='Own UnityFS/type-tree and Mono.Cecil readers inspect original bytes; never execute original managed client code or prefabs.',
        bundle=str(bundle), bundleSha256=sha(bundle), cab=cab, cardDefPathId=str(wanted),
        gameObjectPathId=str(definition['#374']['m_PathID']), gameObjectName=go['#427'],
        cardDatabase=dict(path=str(database / 'Cards.json'), sha256=sha(database / 'Cards.json'), record=coin),
        overrideDatabase=dict(path=str(overrides), sha256=sha(overrides), recordCount=1, onlyCardSet=1143, onlySpellType='SUMMON_IN_FORGE', ordinaryCoinSummonOverride=False),
        managed=dict(path=str(BASE['MANAGED']), sha256=sha(BASE['MANAGED']), animationActionAssembly=str(playmaker), animationActionSha256=sha(playmaker)),
        sourceFiles=[dict(path=str(f.relative_to(S)), sha256=sha(f)) for f in [actor, table, summon, folder/'Secret_AbilityEchoOut.anim', folder/'Secret_AbilityEchoFade.anim']],
        binding=dict(cardType=5, cardTypeName='SPELL', premium=0, actorAssetEnum=1,
                     actor='Card_Hand_Ability.prefab:3c3f5189f0d0b3745a1c1ca21d41efe0',
                     spellTable='Card_Hand_Ability_SpellTable.prefab:62c19ebc0789b4f00b9f393b17349cb2',
                     spellType=2, summon=entry['m_SpellPrefabName'],
                     customSummon=definition['m_CustomSummonSpellPath'], overrides=definition['m_SpellTableOverrides']['#49']),
        lifecycle=dict(birthWaitSeconds=wait, birthClock='scaled',
                       state2Clip='Secret_AbilityEchoOut', state1Clip='Secret_AbilityEchoFade',
                       completion='None state SpellStateAction; PlayAnimation waits for actual AnimationState end/disabled. Not immediate Finish, not the manager fixed1second wait.'),
        outputs=outputs,
        limits=['Binding evidence only; no Unity import/play/visual test.', 'Do not infer original legacy clip length solely from exported MuscleClip StopTime1 or latest key.'])
    (D / 'Source.json').write_text(json.dumps(record, indent=2) + '\n')
    print('Verified ordinary GAME_005 CardDef/actor/override/table/Summon binding; preserved original evidence without production edits.')

if __name__ == '__main__':
    main()
