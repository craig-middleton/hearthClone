"""Copy a source-only visual closure from a complete installed-game export.

No game assemblies are executed. Scripts, colliders, listeners and animation players
are excluded. Artist transforms, meshes, skinning, UVs and texture bytes are retained.
"""
from pathlib import Path
import argparse,hashlib,json,re,shutil,yaml
p=Path(__file__).resolve().parent.parent
parser=argparse.ArgumentParser();parser.add_argument('--source',type=Path,required=True);args=parser.parse_args();s=args.source.resolve()
d=p/'Assets/_Project/Art/NativeCollection';(d/'Source').mkdir(parents=True,exist_ok=True)
index={}
for m in s.rglob('*.meta'):
 q=re.search(r'^guid: (\w+)',m.read_text(),re.M)
 if q:index[q[1]]=m.with_suffix('')
existing={}
for m in (p/'Assets').rglob('*.meta'):
 q=re.search(r'^guid: (\w+)',m.read_text(),re.M)
 if q and d not in m.parents:existing[q[1]]=m.with_suffix('')
names=['CollectionManager.prefab','CollectionPage.prefab','PagingArrow.prefab','DeckCardBarNew.prefab','PageTurnLeft.anim','PageTurnRight.anim']
seeds=[next(s.rglob(n)) for n in names];queue=seeds.copy();seen=set();files=[];missing=[];materials=[]
allowed={1,4,20,23,33,108,137}
while queue:
 f=queue.pop()
 if f in seen:continue
 seen.add(f);raw=f.read_bytes();text=raw.decode() if f.suffix in ('.prefab','.asset','.mat','.anim') else None
 guid=re.search(r'^guid: (\w+)',Path(str(f)+'.meta').read_text(),re.M)[1]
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
   text=out
  if f.suffix=='.mat':
   q=re.search(r'm_Shader: \{fileID: [^,]+, guid: (\w+)',text);shader=index.get(q[1]) if q else None;n=re.search(r'Shader "([^"]+)"',shader.read_text()) if shader else None
   materials.append({'guid':guid,'name':f.stem,'sourceShader':n[1] if n else 'unresolved'})
   text=re.sub(r'(?m)^  m_Shader:.*$','  m_Shader: {fileID: 0}',text)
  for dep in set(re.findall(r'guid: (\w+)',text)):
   if dep in index:
    if index[dep].suffix not in ('.shader','.cs','.controller'):queue.append(index[dep])
   elif dep not in existing and dep!='0000000000000000e000000000000000':missing.append({'source':str(f.relative_to(s)),'guid':dep})
 target=existing.get(guid,d/'Source'/(f.name if f in seeds else guid[:8]+'_'+f.name))
 reused=guid in existing
 if not reused:
  if text is not None:
   if f.suffix!='.mat' or not target.exists():target.write_text(text)
  else:shutil.copyfile(f,target)
  shutil.copyfile(str(f)+'.meta',str(target)+'.meta')
 files.append({'source':str(f.relative_to(s)),'guid':guid,'sha256':hashlib.sha256(raw).hexdigest(),'reused' if reused else 'asset':str(target.relative_to(p))})
(d/'SourceManifest.json').write_text(json.dumps({'sourceRoot':str(s),'seeds':[str(f.relative_to(s)) for f in seeds],'files':files,'unresolved':missing,'note':'Visual source closure only. Dynamic book cover, original client runtime, offscreen page capture/material kernels and full shader/mixer behavior are separate dependencies.'},indent=2)+'\n')
# Preserve the original scroll volume as projection data after removing colliders.
f=seeds[0];objects={i:(int(c),next(iter(yaml.load(b,Loader=yaml.BaseLoader).values()))) for c,i,b in re.findall(r'--- !u!(\d+) &(-?\d+)\n(.*?)(?=--- !u!|\Z)',f.read_text(),re.S)}
gos={i:v for i,(c,v) in objects.items() if c==1};ts={i:v for i,(c,v) in objects.items() if c==4};gt={v['m_GameObject']['fileID']:i for i,v in ts.items()}
def path(go):
 names=[];t=gt[go]
 while t in ts:names.append(gos[ts[t]['m_GameObject']['fileID']]['m_Name']);t=ts[t]['m_Father']['fileID']
 return '/'.join(names[::-1][1:])
scroll=next(v for c,v in objects.values() if c==114 and 'm_ScrollBounds' in v)
volume=objects[scroll['m_ScrollBounds']['fileID']][1]
scroll_data={'path':path(volume['m_GameObject']['fileID']),'center':{k:float(v) for k,v in volume['m_Center'].items()},'size':{k:float(v) for k,v in volume['m_Size'].items()}}
(d/'SourceConfiguration.json').write_text(json.dumps({'scrollBounds':scroll_data,'materials':materials,'columns':4,'rows':2,'cardScale':.73,'columnSpacing':1.65,'rowSpacing':2.6,'pagePosition':[0,.25,0],'note':'Layout variables from CollectionManagerDisplay desktop view0, card-slot math from CollectiblePageDisplay.GetCollectionCardVisual and current-page pose from BookPageManager static initializer. Source manager root and all child transforms preserved.'},indent=2)+'\n')
print('Prepared',len(files),'original collection visual assets;',len(missing),'unresolved references')
if missing:raise SystemExit(1)
