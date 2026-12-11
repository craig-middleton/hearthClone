"""Copy only original ordinary banner/FX hierarchy and native particle modules.
Original files are read-only. No client MonoBehaviour or Animation is imported.
"""
from pathlib import Path
import re,json,hashlib,yaml,sys
CONFIRM="--confirm" in sys.argv
P=Path(__file__).resolve().parent.parent
S=P.parent.parent/'recovery/Box-complete-source/ExportedProject/Assets'
D=P/('Assets/_Project/Art/NativeMulliganConfirmEffects' if CONFIRM else 'Assets/_Project/Art/NativeMulliganBannerEffects');(D/'Source').mkdir(parents=True,exist_ok=True)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def guid(name):return hashlib.sha256((('HearthClone/ConfirmEffects/' if CONFIRM else 'HearthClone/BannerEffects/')+name).encode()).hexdigest()[:32]
def blocks(text):return [(h,int(c),int(i),b,next(iter(yaml.load(b,Loader=yaml.BaseLoader).values()))) for h,c,i,b in re.findall(r'(--- !u!(\d+) &(-?\d+)\n)(.*?)(?=--- !u!|\Z)',text,re.S)]
source=S/('AssetBundles/essential_base_global-prefab-0.unity3d/MulliganButton.prefab' if CONFIRM else 'AssetBundles/essential_base_global-prefab-0.unity3d/Mulligan_Banner_Choose.prefab');raw=source.read_text();bs=blocks(raw);objects={i:(c,v) for h,c,i,b,v in bs};gos={i:v for i,(c,v) in objects.items() if c==1};ts={i:v for i,(c,v) in objects.items() if c==4};gt={int(v['m_GameObject']['fileID']):i for i,v in ts.items()}
def path(go):
 names=[]
 while go in gos:
  names.append(gos[go]['m_Name']);parent=int(ts[gt[go]]['m_Father']['fileID']);go=int(ts[parent]['m_GameObject']['fileID']) if parent in ts else 0
 return '/'.join(reversed(names))
allowed={'Mulligan_Banner_Choose','Mulligan_Banner_Choose/BannerMulligan','Mulligan_Banner_Choose/BannerMulligan/GlowOutline_Quad'}
selected={go for go in gos if path(go) in allowed or path(go).startswith('Mulligan_Banner_Choose/BannerMulligan/FX_FloatyMotes1')}
if CONFIRM:
 selected={go for go in gos if path(go).startswith('MulliganButton/Button_FloatyButton/GameObjectContainer/FX_FloatyMotes1')}
 root_go=next(go for go in selected if gos[go]['m_Name']=='FX_FloatyMotes1')
 root_transform=gt[root_go]
components={i for i,(c,v) in objects.items() if c in (4,23,33,198,199) and int(v.get('m_GameObject',{}).get('fileID','0')) in selected};keep=selected|components
out=raw[:raw.index('--- !u!')]
for h,c,i,b,v in bs:
 if i not in keep:continue
 if c==1:
  b=re.sub(r'^  - component: \{fileID: (-?\d+)\}\n',lambda m:m[0] if int(m[1]) in components else '',b,flags=re.M);b=re.sub(r'^  m_TagString:.*$','  m_TagString: Untagged',b,flags=re.M)
 if c==4:b=re.sub(r'^  - \{fileID: (-?\d+)\}\n',lambda m:m[0] if int(m[1]) in components else '',b,flags=re.M)
 if CONFIRM and i==root_transform:b=re.sub(r'^  m_Father:.*$','  m_Father: {fileID: 0}',b,flags=re.M)
 if c in (23,199):b=re.sub(r'^  m_Enabled:.*$','  m_Enabled: 0',b,flags=re.M)
 if c==198:b=re.sub(r'^  playOnAwake:.*$','  playOnAwake: 0',b,flags=re.M)
 out+=h+b
out=out.replace('  m_Children:\n  m_Father:','  m_Children: []\n  m_Father:')
index={}
for meta in S.rglob('*.meta'):
 m=re.search(r'^guid: (\w+)',meta.read_text(errors='replace'),re.M)
 if m:index[m[1]]=meta.with_suffix('')
queue=sorted(set(re.findall(r'guid: (\w+)',out)));selected_files={}
while queue:
 g=queue.pop()
 if g in selected_files or g not in index:continue
 f=index[g]
 if f.suffix not in ('.png','.mat','.asset'):continue
 selected_files[g]=f
 if f.suffix!='.png':queue+=sorted(set(re.findall(r'guid: (\w+)',f.read_text()))-set(selected_files))
remap={g:guid(str(f.relative_to(S))) for g,f in selected_files.items()}
def mapped(text):
 for old,new in remap.items():text=text.replace('guid: '+old,'guid: '+new)
 return text
files=[];materials=[]
for g,f in sorted(selected_files.items()):
 dest=D/'Source'/f.name
 if f.suffix=='.png':dest.write_bytes(f.read_bytes())
 else:
  data=mapped(f.read_text())
  if f.suffix=='.mat':
   original=next(v for h,c,i,b,v in blocks(f.read_text()) if c==21);sh=index.get(original['m_Shader'].get('guid'));mt=re.search(r'Shader "([^"]+)',sh.read_text()) if sh else None
   materials.append({'asset':str(dest.relative_to(P)),'name':original['m_Name'],'shader':mt[1] if mt else str(sh),'savedProperties':original['m_SavedProperties']})
   data=re.sub(r'^  m_Shader:.*$','  m_Shader: {fileID: 0}',data,flags=re.M)
  dest.write_text(data)
 meta=Path(str(f)+'.meta').read_text();meta=re.sub(r'^guid:.*$','guid: '+remap[g],meta,flags=re.M);Path(str(dest)+'.meta').write_text(meta)
 files.append({'source':str(f.relative_to(S)),'sha256':sha(f),'sourceGuid':g,'asset':str(dest.relative_to(P)),'guid':remap[g]})
prefab=D/('OriginalConfirmParticles.prefab' if CONFIRM else 'OriginalBannerEffects.prefab');prefab.write_text(mapped(out));Path(str(prefab)+'.meta').write_text('fileFormatVersion: 2\nguid: '+guid(prefab.name)+'\n')
manifest={'sourceRoot':str(S),'source':str(source.relative_to(S)),'sourceSha256':sha(source),'files':files,'materials':materials,'safeHierarchy':[{'path':path(go),'active':gos[go]['m_IsActive']} for go in selected],'particleSystems':[{'path':path(int(v['m_GameObject']['fileID'])),'fileId':i,'serializedModuleSha256':hashlib.sha256(b.encode()).hexdigest()} for h,c,i,b,v in bs if c==198 and i in components],'adaptations':['Only original GO/Transform/Mesh/ParticleSystem/Renderer retained; no MonoBehaviours/Animation players.','Particle playOnAwake off and all renderer.enabled off; owned runtime starts simulation and captures meshes offscreen.','Original serialized native particle modules, transforms, seeds, emission, colour/size/velocity curves preserved.','Copied material shaders detached until narrow installer binds tested Ubuntu compatibility shader.']}
(D/'SourceConfiguration.json').write_text(json.dumps(manifest,indent=2)+'\n')
print('Prepared ordinary banner FX:',len(selected),'objects,',len(manifest['particleSystems']),'native particle systems,',len(files),'dependencies')
