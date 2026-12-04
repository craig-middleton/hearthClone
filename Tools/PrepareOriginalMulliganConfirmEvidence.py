"""Read original Confirm placement/widget metadata; no client code/actor execution."""
from pathlib import Path
import hashlib
import json
import re
import runpy
import yaml

P = Path(__file__).resolve().parent.parent
BASE = runpy.run_path(str(P/'Tools/PrepareOriginalMulliganTransition.py'))
COIN = runpy.run_path(str(P/'Tools/PrepareOriginalCoinOpeningEvidence.py'))
S = COIN['S']
F = S/'AssetBundles/essential_base_global-prefab-0.unity3d'
D = P/'Docs/Recovery/Mulligan-confirm-source'


def sha(p):
    return hashlib.sha256(p.read_bytes()).hexdigest()


def parsed(p):
    return {i:(kind,next(iter(yaml.safe_load(body).values()))) for i,(kind,body) in COIN['blocks'](p).items()}


def main():
    D.mkdir(parents=True,exist_ok=True)
    queries = {
        'Confirm-manager': ('^MulliganManager$', '^(LoadMulliganButton|OnMulliganButtonLoaded|SetConfirmationButtonVisibility|OnMulliganButtonReleased)$', None),
        'Confirm-load-birth': ('^MulliganManager/<(WaitForBoardThenLoadButton|WaitAFrameBeforeSendingEventToMulliganButton)>.*$', '^MoveNext$',None),
        'Confirm-placement': ('^MulliganManager/<DealStartingCards>.*$', '^MoveNext$', [(0xdd0,0xef8),(0xf68,0xf99),(0x118c,0x11aa)]),
        'Normal-button': ('^NormalButton$', '^(Awake|OnOver|OnOut|SetOriginalButtonPosition|SetText)$',None),
        'Hero-zone-height': ('^ZoneHero$', '^UpdateLayout$',None),
    }
    evidence=[]
    for name,(types,methods,regions) in queries.items():
        text=BASE['read'](types,methods)
        text=COIN['focus'](text,regions) if regions else '\n'.join(v.rstrip() for v in text.splitlines())+'\n'
        target=D/(name+'.il.txt');target.write_text(text)
        evidence.append(dict(asset=str(target.relative_to(P)),sha256=sha(target),types=types,methods=methods,ranges=regions))
    button=parsed(F/'MulliganButton.prefab')
    gos={i:v for i,(k,v) in button.items() if k==1}
    transforms={i:v for i,(k,v) in button.items() if k==4}
    graph=[]
    for i,v in transforms.items():
        graph.append(dict(id=i,name=gos[v['m_GameObject']['fileID']]['m_Name'],parent=v['m_Father']['fileID'],
            position=v['m_LocalPosition'],rotation=v['m_LocalRotation'],scale=v['m_LocalScale']))
    source_components=[]
    fsms=[]
    for i,(kind,v) in button.items():
        if kind!=114:continue
        if 'fsm' in v:
            f=v['fsm'];states=[]
            for st in f['states']:
                a=st['actionData'];parameters={}
                for key in ['fsmStringParams','fsmFloatParams','fsmColorParams','fsmBoolParams','fsmOwnerDefaultParams','fsmObjectParams']:
                    if a.get(key):parameters[key]=a[key]
                states.append(dict(name=st['name'],transitions=st.get('transitions',[]),actions=a.get('actionNames',[]),parameters=parameters))
            fsms.append(dict(id=i,gameObject=v['m_GameObject'],start=f['startState'],states=states))
        elif 'm_button' in v or 'm_Text' in v:
            source_components.append(dict(id=i,fields=v))
    files=[F/'MulliganManager.prefab',F/'MulliganButton.prefab',F/'BoardStandardGame.prefab']
    result=dict(method='Metadata/serialized data inspection only; no original execution',
        managedPath=str(BASE['MANAGED']),managedSha256=sha(BASE['MANAGED']),sourceRoot=str(S),
        inputs=[dict(path=str(p.relative_to(S)),sha256=sha(p)) for p in files],outputs=evidence,
        ordinaryLoadedPrefab='MulliganButton.prefab:f58c065fc711b604c891cefd1faf722a',
        runtimePositionFormula=['StartingHandZone.worldX','ZoneFriendlyHand.worldY','myHeroCardActor.worldZ'],
        ordinaryDesktopWorldPosition=[-7.740872,2.87161303,-8.0540152],
        rootLocalEuler=[90,90,90],rootUniformScale=1.1471478,
        normalMode='NormalButton active; embedded MulliganButton widget hidden outside choose-one mode',
        hierarchy=graph,sourceComponents=source_components,fsms=fsms,
        limitations=['World pose must be projected through current board camera; do not treat numbers as overlay anchoredPosition.',
          'Full birth/death shader/particles/animation require separate safe integration; source raw initial textalpha0 is not settled idle state.'])
    (D/'Source.json').write_text(json.dumps(result,indent=2)+'\n')
    print('Preserved five focused Confirm IL queries, source hierarchy/text/FSM metadata and exact runtime pose.')


if __name__=='__main__':
    main()
