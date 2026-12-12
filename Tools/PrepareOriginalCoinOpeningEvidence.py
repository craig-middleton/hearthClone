"""Inspect original Coin opening metadata; never load/invoke original client code."""
from pathlib import Path
import hashlib
import json
import re
import runpy
import yaml

P = Path(__file__).resolve().parent.parent
S = P.parent.parent / 'recovery/Interface-native-source/ExportedProject/Assets'
D = P / 'Docs/Recovery/Coin-opening-source'
BASE = runpy.run_path(str(P / 'Tools/PrepareOriginalMulliganTransition.py'))


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def focus(text, ranges):
    result = []
    omitted = False
    for line in text.splitlines():
        match = re.match(r'  IL_([0-9a-fA-F]+):', line)
        if match and not any(a <= int(match[1], 16) < b for a, b in ranges):
            if not omitted:
                result.append('  // unrelated instructions omitted; original offsets retained')
            omitted = True
            continue
        result.append(line.rstrip())
        omitted = False
    return '\n'.join(result) + '\n'


def blocks(path):
    return {int(i): (int(c), body) for c, i, body in re.findall(
        r'--- !u!(\d+) &(-?\d+)\n(.*?)(?=--- !u!|\Z)', path.read_text(), re.S)}


def bones(path):
    objs = blocks(path)
    result = {}
    for index, (kind, body) in objs.items():
        if kind != 1 or not re.search(r'm_Name: MulliganCoin(?:CardSpawn)?Position\n', body):
            continue
        go = yaml.safe_load(body)['GameObject']
        transform = go['m_Component'][0]['component']['fileID']
        chain = []
        while transform in objs:
            node = yaml.safe_load(objs[transform][1])['Transform']
            parent_go = yaml.safe_load(objs[node['m_GameObject']['fileID']][1])['GameObject']
            chain.append(dict(name=parent_go['m_Name'], position=node['m_LocalPosition'],
                              rotation=node['m_LocalRotation'], scale=node['m_LocalScale']))
            transform = node['m_Father']['fileID']
        result[go['m_Name']] = chain[::-1]
    return result


def main():
    D.mkdir(parents=True, exist_ok=True)
    queries = {
        'Coin-manager': ('^MulliganManager$', '^(ShouldHandleCoinCard|GetCoinCardFromFriendlyHand|PutCoinCardInSpawnPosition|CoinCardSummonFinishedCallback)$', None),
        'Coin-effect': ('^CoinEffect$', '.*', None),
        'Coin-initial-creation': ('^MulliganManager$', '^HandleGameStart$', [(0xbc, 0xe5)]),
        'Coin-initial-deal-order': ('^MulliganManager/<DealStartingCards>.*$', '^MoveNext$', [(0x604, 0xb28), (0x10ff, 0x11bf)]),
        'Coin-game-option': ('^GameEntityOption$', '.*', None),
    }
    evidence = []
    for name, (types, methods, regions) in queries.items():
        text = BASE['read'](types, methods)
        text = focus(text, regions) if regions else '\n'.join(line.rstrip() for line in text.splitlines())+'\n'
        target = D / (name+'.il.txt')
        target.write_text(text)
        evidence.append(dict(asset=str(target.relative_to(P)), sha256=sha(target), typeRegex=types, methodRegex=methods, ranges=regions))
    folder = S / 'AssetBundles/essential_base_global-prefab-0.unity3d'
    assets = [folder/name for name in ['MulliganManager.prefab', 'Coin.prefab', 'BoardStandardGame.prefab',
        'Card_Hand_Ability.prefab', 'Card_Hand_Ability_SpellTable.prefab', 'Card_Hand_Ability_SummonIn.prefab']]
    record = dict(method='Own Mono.Cecil inspector reads original client DLL as data; never original code execution',
        managedPath=str(BASE['MANAGED']), managedSha256=sha(BASE['MANAGED']),
        sourceRoot=str(S), sourceFiles=[dict(path=str(p.relative_to(S)), sha256=sha(p)) for p in assets],
        outputs=evidence, boardBones=bones(folder/'BoardStandardGame.prefab'),
        conditional='IsMulliganPhase && GameEntityOption.HANDLE_COIN (8)',
        initialPhysicalCoin='Created inactive at HandleGameStart; activated and CoinEffect.DoAnim called during DealStartingCards after base deal and before extra fourth-card deal/Confirm',
        endSecondPlayer='If active physicalCoin: .5s -> Birth -> .1s; then Coin CARD Summon spell, fixed1s wait; later1.5s board wait',
        summonFinished='RefreshActor, UpdateActorComponents, DoNotSortfalse, destroy physicalCoin, VERY_SLOW2, friendlyZone.UpdateLayout',
        actorSpellBoundary='Generic Card_Hand_Ability SpellTable type2 maps SummonIn, but exact Coin CardDef actor/override binding remains unverified; do not assume')
    (D/'Source.json').write_text(json.dumps(record, indent=2)+'\n')
    print('Preserved five focused IL queries, six source hashes and exact bone chains; no original assets modified.')


if __name__ == '__main__':
    main()
