"""Inventory canonical original opening Coin actor as data only.

Reads the laptop Box export and writes NEW evidence JSON. No source client logic,
Unity API, Animation sampling, asset import or production binding is performed.
"""
from pathlib import Path
import re,yaml,json,hashlib,collections
PROJECT=Path(__file__).resolve().parent.parent
S=PROJECT.parent.parent/'recovery/Box-complete-source/ExportedProject/Assets'
index={}
for m in S.rglob('*.meta'):
 g=re.search(r'^guid: (\w+)',m.read_text(errors='replace'),re.M)
 if g:index[g[1]]=m.with_suffix('')
def blocks(p):
 out={}
 for c,i,b in re.findall(r'--- !u!(\d+) &(-?\d+)\n(.*?)(?=--- !u!|\Z)',p.read_text(),re.S):
  out[int(i)]=(int(c),next(iter(yaml.safe_load(b).values())))
 return out
def name(g):return str(index.get(g,'UNRESOLVED')).replace(str(S)+'/','')
p=S/'AssetBundles/essential_base_global-prefab-0.unity3d/Coin.prefab';b=blocks(p)
gos={i:v for i,(c,v) in b.items() if c==1};trans={v['m_GameObject']['fileID']:(i,v) for i,(c,v) in b.items() if c==4};transid={i:v for i,(c,v) in b.items() if c==4}
def path(g):
 n=[]
 while g in gos:
  n.append(gos[g]['m_Name']);t=trans[g][1];parent=transid.get(t['m_Father']['fileID']);g=parent['m_GameObject']['fileID'] if parent else 0
 return '/'.join(reversed(n))
components=[]
for i,(c,v) in b.items():
 row={'id':i,'class':c,'path':path(v.get('m_GameObject',{}).get('fileID',0))}
 if 'm_Enabled' in v:row['enabled']=v['m_Enabled']
 if c==111:row.update(animation=name(v.get('m_Animation',{}).get('guid')),clips=[name(x.get('guid')) for x in v['m_Animations']])
 elif c==23:row['materials']=[name(x.get('guid')) for x in v['m_Materials']]
 elif c==33:row['mesh']=name(v['m_Mesh'].get('guid'))
 elif c==114:row['script']=name(v['m_Script'].get('guid'));row['fields']={k:val for k,val in v.items() if not k.startswith('m_') and k!='fsm'}
 elif c==198:row['particle']={k:v[k] for k in ['lengthInSec','looping','prewarm','playOnAwake','simulationSpeed'] if k in v}
 else:continue
 components.append(row)
refs=set(re.findall(r'guid: (\w+)',p.read_text()));assets=[]
for g in sorted(refs):
 f=index.get(g);row={'guid':g,'path':name(g),'exists':f.exists() if f else False}
 if f and f.suffix in ('.mat','.anim','.cs'):
  text=f.read_text();row['sha256']=hashlib.sha256(f.read_bytes()).hexdigest()
  if f.suffix=='.mat':
   mat=next(iter(blocks(f).values()))[1];row['shader']=name(mat['m_Shader'].get('guid'));envs=mat['m_SavedProperties']['m_TexEnvs']; envs=envs.items() if isinstance(envs,dict) else [(k,v) for pair in envs for k,v in pair.items()];row['textures']=[{'property':k,'path':name(val['m_Texture'].get('guid'))} for k,val in envs]
  if f.suffix=='.anim':
   a=next(iter(blocks(f).values()))[1];row['clipName']=a['m_Name'];row['stopTime']=a['m_AnimationClipSettings']['m_StopTime'];row['curves']=[]
   for k in ['m_RotationCurves','m_PositionCurves','m_ScaleCurves','m_FloatCurves','m_PPtrCurves']:
    for curve in a.get(k,[]):
     keys=curve.get('curve',{}).get('m_Curve',[]);row['curves'].append({'group':k,'path':curve.get('path'),'attribute':curve.get('attribute'),'classID':curve.get('classID'),'maxTime':max((x.get('time',0) for x in keys),default=0)})
   row['events']=a.get('m_Events')
  if f.suffix=='.cs':row['text']=text[:300]
 assets.append(row)
out={'transforms':[{'path':path(g),'position':t['m_LocalPosition'],'rotation':t['m_LocalRotation'],'scale':t['m_LocalScale'],'active':gos[g]['m_IsActive']} for g,(i,t) in trans.items()],'source':str(p),'sourceSha256':hashlib.sha256(p.read_bytes()).hexdigest(),'counts':dict(collections.Counter(c for c,v in b.values())),'components':components,'assets':assets}
# Preserve exact saved source data and file hashes; no original component executes.
for asset in assets:
    asset.pop('text',None)
    source=index.get(asset['guid'])
    if source and source.exists():asset['sourceSha256']=hashlib.sha256(source.read_bytes()).hexdigest()
    if asset.get('shader'):
        shader=S/asset['shader'];text=shader.read_text()
        match=re.search(r'Shader \"([^\"]+)',text)
        asset['shaderName']=match[1] if match else None
        asset['shaderSha256']=hashlib.sha256(shader.read_bytes()).hexdigest()
        mat=next(iter(blocks(source).values()))[1]
        asset['savedProperties']=mat['m_SavedProperties']
event_records=[]
for clip in assets:
    for event in clip.get('events') or []:
        g=event.get('objectReferenceParameter',{}).get('guid');definition=index.get(g)
        if definition is None:continue
        references=[]
        for reference in sorted(set(re.findall(r'guid: (\w+)',definition.read_text()))):
            child=index.get(reference)
            if child and child.suffix.lower() in ('.ogg','.wav','.mp3'):
                references.append({'source':str(child.relative_to(S)),'sourceSha256':hashlib.sha256(child.read_bytes()).hexdigest()})
        resource=re.search(r'^  m_AudioClip: (.+)$',definition.read_text(),re.M)
        resource=resource[1] if resource else None
        desktop=Path.home()/'Desktop/Hearthstone Export/AudioClip'/resource.split(':')[0] if resource else None
        event_records.append({'clip':clip['path'],'time':event['time'],'functionName':event['functionName'],'definition':str(definition.relative_to(S)),'definitionSha256':hashlib.sha256(definition.read_bytes()).hexdigest(),'audio':references,'resourceAddress':resource,'desktopAudio':{'path':str(desktop),'sha256':hashlib.sha256(desktop.read_bytes()).hexdigest(),'bindingLimit':'Exact original sound resource filename; logical resource ID not independently remapped'} if desktop and desktop.exists() else None})
out['animationSoundEvents']=event_records
out['method']='Read exported Unity YAML and original file bytes; no original client code, shader, prefab, Animation or script executed.'
out['sourceRoot']=str(S)
out['canonicalBinding']={'manager':'AssetBundles/essential_base_global-prefab-0.unity3d/MulliganManager.prefab','managerSha256':hashlib.sha256((S/'AssetBundles/essential_base_global-prefab-0.unity3d/MulliganManager.prefab').read_bytes()).hexdigest(),'field':'coinPrefab','sourceGuid':'537ad633a30e47341a5046734be9899c','rootScript':'CoinEffect','note':'Canonical original physical opening actor, not the Coin card portrait/Resource_Coin/TheCoin mesh prefab.'}
destination=PROJECT/'Docs/Recovery/Coin-opening-assets-source.json'
destination.write_text(json.dumps(out,indent=2)+'\n')
print('Recorded',len(components),'source component bindings and',len(assets),'direct dependencies; no game assets copied/imported.')
