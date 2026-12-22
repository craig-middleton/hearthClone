"""Validate or stage a source-only visual closure from a complete installed-game export.

No game assemblies are executed. Scripts, colliders, listeners and animation players
are excluded. Artist transforms, meshes, skinning, UVs and texture bytes are retained.
"""
from pathlib import Path
import re, hashlib, yaml
import sys

# Validation must not create a bytecode cache in Tools.
sys.dont_write_bytecode = True
from native_source import SourcePlan, guid_of, read, unique

p = Path(__file__).resolve().parent.parent
plan = SourcePlan(p, 'NativeCollection')
s, d = plan.source, plan.folder
index, existing = plan.index, plan.existing
names=['CollectionManager.prefab','CollectionPage.prefab','PagingArrow.prefab','DeckCardBarNew.prefab','PageTurnLeft.anim','PageTurnRight.anim']
seeds=[unique(s, n) for n in names];queue=seeds.copy();seen=set();files=[];materials=[]
allowed={1,4,20,23,33,108,137}
while queue:
 f=queue.pop()
 if f in seen:continue
 if f.suffix not in ('.prefab','.mat','.asset','.png','.anim'):
  raise ValueError(f'Unsupported dependency {f}')
 seen.add(f);raw=read(f);text=raw.decode() if f.suffix in ('.prefab','.asset','.mat','.anim') else None
 guid=guid_of(read(Path(str(f)+'.meta')))
 if text is not None:
  if f.suffix=='.prefab':
   blocks=re.findall(r'(--- !u!(\d+) &(-?\d+)\n)(.*?)(?=--- !u!|\Z)',text,re.S);keep={int(i) for h,c,i,b in blocks if int(c) in allowed};out=text[:text.find('--- !u!')]
   for h,c,i,b in blocks:
    if int(i) not in keep:continue
    if int(c)==1:
     b=re.sub(r'(?m)^  - component: \{fileID: (\d+)\}\n',lambda m:m[0] if int(m[1]) in keep else '',b)
     b=re.sub(r'(?m)^  m_TagString:.*$','  m_TagString: Untagged',b)
    b=re.sub(r'\{fileID: (-?\d+)\}',lambda m:m[0] if int(m[1])==0 or int(m[1]) in keep else '{fileID: 0}',b)
    out+=h+b
   if not keep:raise ValueError(f'No supported prefab objects in {f}')
   text=out
  if f.suffix=='.mat':
   q=re.search(r'm_Shader: \{fileID: [^,]+, guid: (\w+)',text);shader=index.get(q[1]) if q else None;n=re.search(r'Shader "([^"]+)"',shader.read_text()) if shader else None
   # lambert2 uses a built-in Unity shader, with no external shader file.
   if not n and (not q or q[1]!='0000000000000000f000000000000000'):
    raise ValueError(f'Missing original shader for {f}')
   materials.append({'guid':guid,'name':f.stem,'sourceShader':n[1] if n else 'unresolved'})
   text=re.sub(r'(?m)^  m_Shader:.*$','  m_Shader: {fileID: 0}',text)
  queue.extend(plan.dependencies(f,text))
 target=existing.get(guid,d/'Source'/(f.name if f in seeds else guid[:8]+'_'+f.name))
 reused=guid in existing
 plan.asset(f,guid,target,text.encode() if text is not None else raw)
 files.append({'source':str(f.relative_to(s)),'guid':guid,'sha256':hashlib.sha256(raw).hexdigest(),'reused' if reused else 'asset':str(target.relative_to(p))})
plan.document('SourceManifest.json',{'sourceRoot':str(s),'seeds':[str(f.relative_to(s)) for f in seeds],'files':files,'unresolved':[],'note':'Visual source closure only. Dynamic book cover, original client runtime, offscreen page capture/material kernels and full shader/mixer behavior are separate dependencies.'})
# Preserve the original scroll volume as projection data after removing colliders.
f=seeds[0];objects={i:(int(c),next(iter(yaml.load(b,Loader=yaml.BaseLoader).values()))) for c,i,b in re.findall(r'--- !u!(\d+) &(-?\d+)\n(.*?)(?=--- !u!|\Z)',f.read_text(),re.S)}
gos={i:v for i,(c,v) in objects.items() if c==1};ts={i:v for i,(c,v) in objects.items() if c==4};gt={v['m_GameObject']['fileID']:i for i,v in ts.items()}
def path(go):
 names=[];t=gt[go]
 while t in ts:
  if len(names)>=len(ts):raise ValueError('Cyclic scroll hierarchy')
  names.append(gos[ts[t]['m_GameObject']['fileID']]['m_Name']);t=ts[t]['m_Father']['fileID']
 if t!='0':raise ValueError(f'Missing parent transform {t}')
 return '/'.join(names[::-1][1:])
scroll=next(v for c,v in objects.values() if c==114 and 'm_ScrollBounds' in v)
volume=objects[scroll['m_ScrollBounds']['fileID']][1]
scroll_data={'path':path(volume['m_GameObject']['fileID']),'center':{k:float(v) for k,v in volume['m_Center'].items()},'size':{k:float(v) for k,v in volume['m_Size'].items()}}
plan.document('SourceConfiguration.json',{'scrollBounds':scroll_data,'materials':materials,'columns':4,'rows':2,'cardScale':.73,'columnSpacing':1.65,'rowSpacing':2.6,'pagePosition':[0,.25,0],'note':'Layout variables from CollectionManagerDisplay desktop view0, card-slot math from CollectiblePageDisplay.GetCollectionCardVisual and current-page pose from BookPageManager static initializer. Source manager root and all child transforms preserved.'})
plan.finish()
print('Validated',len(files),'original collection visual assets with no unresolved references')
