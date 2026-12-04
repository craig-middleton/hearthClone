"""Prepare canonical ordinary MulliganButton as original safe data only.

New source copies and render-only prefab; no original behaviours, Animation player,
colliders, particles or scripts are imported/executed. Root integrates shader ports.
"""
from pathlib import Path
import re,json,hashlib,yaml
P=Path(__file__).resolve().parent.parent
S=P.parent.parent/'recovery/Box-complete-source/ExportedProject/Assets'
D=P/'Assets/_Project/Art/NativeMulliganConfirm';(D/'Source').mkdir(parents=True,exist_ok=True)
source=S/'AssetBundles/essential_base_global-prefab-0.unity3d/MulliganButton.prefab'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def guid_for(name):return hashlib.sha256(('HearthClone/MulliganConfirm/'+name).encode()).hexdigest()[:32]
def blocks(text):
 return [(head,int(c),int(i),body,next(iter(yaml.safe_load(body).values()))) for head,c,i,body in re.findall(r'(--- !u!(\d+) &(-?\d+)\n)(.*?)(?=--- !u!|\Z)',text,re.S)]
index={}
for meta in S.rglob('*.meta'):
 m=re.search(r'^guid: (\w+)',meta.read_text(errors='replace'),re.M)
 if m:index[m[1]]=meta.with_suffix('')
raw=source.read_text();bs=blocks(raw);objects={i:(c,v) for h,c,i,b,v in bs};gos={i:v for i,(c,v) in objects.items() if c==1};ts={i:v for i,(c,v) in objects.items() if c==4};gt={v['m_GameObject']['fileID']:i for i,v in ts.items()}
def path(go):
 names=[]
 while go in gos:
  names.append(gos[go]['m_Name']);parent=ts[gt[go]]['m_Father']['fileID'];go=ts[parent]['m_GameObject']['fileID'] if parent in ts else 0
 return '/'.join(reversed(names))
keep_components={i for i,(c,v) in objects.items() if c in (23,33)};keep_go=set(gos);keep_t=set(ts)
# Retain original empty text/hover/FX marker transforms, but strip every unsafe component.
for go in list(keep_go):
 t=gt[go]
 while t in ts:
  keep_t.add(t);keep_go.add(ts[t]['m_GameObject']['fileID']);t=ts[t]['m_Father']['fileID']
keep=keep_components|keep_go|keep_t
out=raw[:raw.index('--- !u!')]
for head,c,i,body,v in bs:
 if i not in keep:continue
 if c==1:
  body=re.sub(r'^  - component: \{fileID: (-?\d+)\}\n',lambda m:m[0] if int(m[1]) in keep_components|keep_t else '',body,flags=re.M)
  body=re.sub(r'^  m_TagString:.*$','  m_TagString: Untagged',body,flags=re.M)
 if c==4:
  body=re.sub(r'^  - \{fileID: (-?\d+)\}\n',lambda m:m[0] if int(m[1]) in keep_t else '',body,flags=re.M)
 out+=head+body
out=out.replace('  m_Children:\n  m_Father:','  m_Children: []\n  m_Father:')
# Include original clip files as data, but no native Animation component remains.
refs=set(re.findall(r'guid: (\w+)',out))
for h,c,i,body,v in bs:
 if c==111:refs.update(x.get('guid') for x in v.get('m_Animations',[]) if x.get('guid'))
queue=sorted(refs);selected={};materials=[];clips=[]
while queue:
 g=queue.pop()
 if g in selected or g not in index:continue
 f=index[g]
 if f.suffix not in ('.asset','.mat','.png','.anim'):continue
 selected[g]=f
 if f.suffix in ('.asset','.mat','.anim'):
  text=f.read_text()
  for other in sorted(set(re.findall(r'guid: (\w+)',text))):
   if other in index and index[other].suffix!='.shader':queue.append(other)
  if f.suffix=='.mat':
   mat=next(v for h,c,i,b,v in blocks(text) if c==21);shader=index.get(mat['m_Shader'].get('guid'));shadertext=shader.read_text() if shader else ''
   m=re.search(r'Shader "([^"]+)',shadertext)
   materials.append({'sourceGuid':g,'source':str(f.relative_to(S)),'sourceSha256':sha(f),'shader':str(shader.relative_to(S)) if shader else None,'shaderName':m[1] if m else None,'savedProperties':mat['m_SavedProperties']})
  elif f.suffix=='.anim':
   a=next(v for h,c,i,b,v in blocks(text) if c==74)
   times=[x.get('time',0) for key in ['m_RotationCurves','m_PositionCurves','m_ScaleCurves','m_FloatCurves'] for curve in a.get(key,[]) for x in curve.get('curve',{}).get('m_Curve',[])]
   clips.append({'sourceGuid':g,'source':str(f.relative_to(S)),'name':a['m_Name'],'sourceSha256':sha(f),'maxKeyTime':max(times,default=0),'exportStopTime':a['m_AnimationClipSettings']['m_StopTime']})
newguids={g:guid_for(str(f.relative_to(S))) for g,f in selected.items()}
def remap(text):
 for old,new in newguids.items():text=text.replace('guid: '+old,'guid: '+new)
 return text
files=[]
for old,f in selected.items():
 dest=D/'Source'/f.name
 if f.suffix=='.png':dest.write_bytes(f.read_bytes())
 else:
  text=remap(f.read_text())
  if f.suffix=='.mat':text=re.sub(r'^  m_Shader:.*$','  m_Shader: {fileID: 0}',text,flags=re.M)
  dest.write_text(text)
 meta=Path(str(f)+'.meta').read_text();meta=re.sub(r'^guid:.*$','guid: '+newguids[old],meta,flags=re.M);Path(str(dest)+'.meta').write_text(meta)
 files.append({'source':str(f.relative_to(S)),'sourceGuid':old,'sourceSha256':sha(f),'asset':str(dest.relative_to(P)),'assetGuid':newguids[old],'treatment':'byte-identical PNG' if f.suffix=='.png' else 'original data with dependency GUID remap; material shader detached only'})
prefab=D/'MulliganButton_Renderable.prefab';prefab.write_text(remap(out));Path(str(prefab)+'.meta').write_text('fileFormatVersion: 2\nguid: '+guid_for('MulliganButton_Renderable.prefab')+'\n')
components=[]
for h,c,i,b,v in bs:
 if c not in (114,111,23,33):continue
 row={'class':c,'fileId':i,'path':path(v.get('m_GameObject',{}).get('fileID',0))}
 if c==114:
  script=index.get(v['m_Script'].get('guid'));row['script']=str(script.relative_to(S)) if script else None
  # Script payload remains evidence only, not in the safe prefab.
  row['data']=v
 elif c==111:row['data']=v
 else:row['data']=v
 components.append(row)
result={'sourceRoot':str(S),'source':str(source.relative_to(S)),'sourceSha256':sha(source),'sourceGuid':re.search(r'^guid: (\w+)',Path(str(source)+'.meta').read_text(),re.M)[1],'safePrefab':str(prefab.relative_to(P)),'files':files,'materials':materials,'clips':clips,'transforms':[{'path':path(go),'active':gos[go]['m_IsActive'],'position':ts[t]['m_LocalPosition'],'rotation':ts[t]['m_LocalRotation'],'scale':ts[t]['m_LocalScale']} for go,t in gt.items()],'originalComponents':components,'limits':['Safe prefab contains only original render meshes/hierarchy/material placeholders; original MonoBehaviours, Animation, colliders and particle components removed.','Source material properties/clips are data; root must assign verified compatibility shaders and safe channel evaluation.','Root position is an authored source pose; runtime widget/mulligan placement must use independently recovered logic.','No scene or existing asset/binding changed.']}
(D/'SourceConfiguration.json').write_text(json.dumps(result,indent=2)+'\n')
print('Prepared',len(files),'source dependencies;',len(materials),'materials;',len(clips),'clips; only NEW safe actor/assets/config.')
