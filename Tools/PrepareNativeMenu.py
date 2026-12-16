"""Select original TheBox geometry, paint, clips and source state metadata.

Client behaviours, colliders, source audio listeners and unsafe Animation drivers
are excluded. No original client code is executed. Original transforms/meshes/UVs
and animation assets remain unchanged. Source shaders require compatibility code.
"""
from pathlib import Path
import re, json, shutil, hashlib, struct, yaml
P=Path(__file__).resolve().parent.parent
S=P.parent.parent/'recovery/Box-complete-source/ExportedProject/Assets'
D=P/'Assets/_Project/Art/NativeMenu';(D/'Source').mkdir(parents=True,exist_ok=True)
index={}
for m in S.rglob('*.meta'):
 q=re.search(r'^guid: (\w+)',m.read_text(),re.M)
 if q:index[q[1]]=m.with_suffix('')
existing={}
for m in (P/'Assets').rglob('*.meta'):
 q=re.search(r'^guid: (\w+)',m.read_text(),re.M)
 if q and D not in m.parents:existing[q[1]]=m.with_suffix('')
base=S/'AssetBundles/essential_base_box_global-prefab-0.unity3d'
clips=['StartOfGame_BoxCameraPerspective','StartOfGame_BoxLightHaze','StartOfGame_BoxLightHazeHold','StartOfGame_BoxOpen','StartOfGame_BoxClose','TheBox_FakeShadowFadeIn','TheBox_FakeShadowFadeOut','TheBox_Dark','TheBoxFrame_Dark','TavernBrawl_ButtonRollover']
classic=S/'AssetBundles/essential_base_global_shared-mesh-0.unity3d/TheBox_TrayPacksCardsV2.prefab'
seeds=[base/'TheBox.prefab',classic]+[next(S.rglob(n+'.anim')) for n in clips]
# Read source behaviour as data only. Do not import or invoke original scripts.
source_text=(base/'TheBox.prefab').read_text()
blocks=re.findall(r'--- !u!(\d+) &(-?\d+)\n(.*?)(?=--- !u!|\Z)',source_text,re.S)
objects={i:(int(c),next(iter(yaml.load(b,Loader=yaml.BaseLoader).values()))) for c,i,b in blocks}
gos={i:v for i,(c,v) in objects.items() if c==1}
ts={i:v for i,(c,v) in objects.items() if c==4}
gt={v['m_GameObject']['fileID']:i for i,v in ts.items()}
def object_path(ident):
 if ident in objects and objects[ident][0]!=1:ident=objects[ident][1].get('m_GameObject',{}).get('fileID',ident)
 t=gt.get(ident);names=[]
 while t in ts:
  names.append(gos[ts[t]['m_GameObject']['fileID']]['m_Name']);t=ts[t]['m_Father']['fileID']
 return '/'.join(names[::-1][1:])
root=next(v for c,v in objects.values() if c==114 and 'm_StateInfoList' in v)
def ints(h,count):return [int.from_bytes(bytes.fromhex(h[i:i+8]),'little') for i in range(0,count*8,8)]
def actions(fsm,state):
 a=state['actionData'];count=len(a['paramName']);starts=ints(a['actionStartIndex'],len(a['actionNames']));types=ints(a['paramDataType'],count);positions=ints(a['paramDataPos'],count);blob=bytes.fromhex(a['byteData']);enabled=bytes.fromhex(a['actionEnabled'])
 for j,name in enumerate(a['actionNames']):
  if not enabled[j]:continue
  params={}
  for k in range(starts[j],starts[j+1] if j+1<len(starts) else count):
   ty,pos=types[k],positions[k]
   if ty in (15,):value=struct.unpack('<f',blob[pos:pos+4])[0]
   elif ty in (0,6,7,16):value=int.from_bytes(blob[pos:pos+4],'little',signed=True)
   elif ty in (1,17):value=bool(blob[pos])
   elif ty==18:value=a['fsmStringParams'][pos]['value']
   elif ty==24:value=a['fsmObjectParams'][pos]['value']
   else:continue
   params[a['paramName'][k]]=value
  yield name.split('.')[-1],params
sounds=[];sound_sources=[];button_evidence=[]
interesting=['DrawerClose','DrawerOpen','DiskLoading','DiskMainMenu','DoorsClose','DoorsOpen','FirstButton','SecondButton','ButtonCollection']
for c,v in objects.values():
 if c!=114 or 'fsm' not in v:continue
 path=object_path(v['m_GameObject']['fileID'])
 if path.rsplit('/',1)[-1] not in interesting:continue
 for state in v['fsm']['states']:
  for kind,params in actions(v['fsm'],state):
   if kind=='AudioPlaythroughAction':
    ref=params.get('m_OneShotSound',{});sf=index.get(ref.get('guid'))
    clip=index.get(params.get('m_OneShotClip',{}).get('guid'))
    # SoundDef takes precedence over the legacy OneShotClip; its weak path is
    # resolved against the original export's matching audio, never substituted.
    weak=None
    if sf:
     match=re.search(r'(?m)^  m_AudioClip: (.+):([^:\n]+)$',sf.read_text())
     if match:
      weak=match[1];stem=Path(weak).stem
      found=[f for f in index.values() if f.stem==stem and f.suffix in ('.wav','.ogg')]
      if len(found)!=1:raise ValueError('Ambiguous/missing SoundDef audio: '+weak)
      clip=found[0]
    if clip is None:raise ValueError('Missing enabled source audio: '+path+' '+state['name'])
    sound_sources.append(clip);seeds.append(clip)
    sounds.append({'name':path.rsplit('/',1)[-1]+'/'+state['name'],'clipSource':str(clip.relative_to(S)),'volume':params.get('m_VolumeScale',1),'delay':params.get('m_Delay',0),'soundDef':str(sf.relative_to(S)) if sf else '', 'weakSource':weak})
   elif kind in ('SetPosition','SetRotation','AnimatorPlayAction'):
    button_evidence.append({'path':path,'state':state['name'],'action':kind,'values':params})
queue=list(seeds);seen=set();records=[];missing=set();materials=[]
# Visual scene graph and original particles only; remove original client scripts,
# listeners, colliders, Animation and Animator. Owned playback begins explicitly.
allowed={1,4,20,23,33,108,137,198,199}
while queue:
 f=queue.pop()
 if f in seen:continue
 seen.add(f);guid=re.search(r'^guid: (\w+)',Path(str(f)+'.meta').read_text(),re.M)[1]
 if f.suffix not in ('.prefab','.mat','.asset','.png','.anim','.wav','.ogg'):
  missing.add(str(f.relative_to(S)));continue
 original=f.read_bytes();text=original.decode() if f.suffix in ('.prefab','.mat','.asset','.anim') else None
 if text is not None:
  if f.suffix=='.prefab':
   blocks=re.findall(r'(--- !u!(\d+) &(-?\d+)\n)(.*?)(?=--- !u!|\Z)',text,re.S)
   keep={int(i) for h,c,i,b in blocks if int(c) in allowed}
   out=text[:text.find('--- !u!')]
   for h,c,i,b in blocks:
    if int(i) not in keep:continue
    if int(c)==1:
     b=re.sub(r'(?m)^  - component: \{fileID: (\d+)\}\n',lambda m:m[0] if int(m[1]) in keep else '',b)
     b=re.sub(r'(?m)^  m_TagString:.*$','  m_TagString: Untagged',b)
    if int(c)==198:b=re.sub(r'(?m)^  playOnAwake:.*$','  playOnAwake: 0',b)
    b=re.sub(r'\{fileID: (-?\d+)\}',lambda m:m[0] if int(m[1]) in keep or int(m[1])==0 else '{fileID: 0}',b)
    out+=h+b
   text=out
  if f.suffix=='.mat':
   shader=re.search(r'm_Shader: \{fileID: [^,]+, guid: (\w+)',text)
   shaderText=index[shader[1]].read_text() if shader and shader[1] in index else ''
   name=re.search(r'Shader "([^"]+)"',shaderText)
   materials.append({'guid':guid,'name':f.stem,'sourceShader':name[1] if name else 'unresolved'})
   text=re.sub(r'(?m)^  m_Shader:.*$','  m_Shader: {fileID: 0}',text)
  text=re.sub(r'\{fileID: [^,}]+, guid: 0000000deadbeef15deadf00d0000000, type: \d+\}','{fileID: 0}',text)
  for dep in set(re.findall(r'guid: (\w+)',text)):
   if dep in index and index[dep].suffix not in ('.shader','.cs','.controller'):queue.append(index[dep])
   elif dep not in index and dep not in existing and dep!='0000000000000000e000000000000000':missing.add(str(f.relative_to(S))+': '+dep)
 if guid in existing:
  target=existing[guid];records.append({'source':str(f.relative_to(S)),'reused':str(target.relative_to(P)),'guid':guid,'sha256':hashlib.sha256(original).hexdigest()});continue
 target=D/'Source'/ (f.name if f in seeds else guid[:8]+'_'+f.name)
 if text is not None:
  # Existing source materials may hold installed compatible shader bindings.
  # Updating the visual prefab must not reset those bindings.
  if f.suffix!='.mat' or not target.exists():target.write_text(text)
 else:shutil.copyfile(f,target)
 shutil.copyfile(str(f)+'.meta',str(target)+'.meta')
 records.append({'source':str(f.relative_to(S)),'asset':str(target.relative_to(P)),'guid':guid,'sha256':hashlib.sha256(original).hexdigest()})
# The desktop export contains the V2 faces on an alternate PC atlas. This is
# a separate checked-in input, not a dependency of the modern TheBox material.
atlas=D/'Source/TheBox_Catchup_PC.png'
atlas_meta=atlas.with_suffix('.png.meta')
if not atlas.exists():
 shutil.copyfile(Path.home()/'Desktop/Hearthstone Export/Texture2D'/atlas.name,atlas)
if not atlas_meta.exists():
 meta=(D/'Source/21623c22_TheBox_Top.png.meta').read_text()
 meta=re.sub(r'(?m)^guid: .*$', 'guid: 712897b2c2612942901955851f10d770',meta)
 atlas_meta.write_text(re.sub(r'(?m)^  assetBundleName:.*$', '  assetBundleName:',meta))
records.append({'source':'Hearthstone Export/Texture2D/'+atlas.name,'asset':str(atlas.relative_to(P)),
 'guid':re.search(r'^guid: (\w+)',atlas_meta.read_text(),re.M)[1],'sha256':hashlib.sha256(atlas.read_bytes()).hexdigest()})
(D/'SourceManifest.json').write_text(json.dumps({'seeds':[str(f.relative_to(S)) for f in seeds],'files':records,'unresolved':sorted(missing),'note':'Original source meshes/UVs/transforms/paint, camera/haze/hover/open-close/shadow clips and enabled menu-event audio. Client code, colliders, listeners and Animation/Animator removed; original ParticleSystems retained with playOnAwake off. Material copies preserve any existing compatible bindings. Shader, source readiness and full mixer parity remain explicit integration limits.'},indent=2)+'\n')
def asset_path(source):
 guid=re.search(r'^guid: (\w+)',Path(str(source)+'.meta').read_text(),re.M)[1]
 record=next(v for v in records if v['guid']==guid)
 return record.get('asset',record.get('reused')).removeprefix('Assets/_Project/Art/NativeMenu/')
for sound,source in zip(sounds,sound_sources):sound['clipPath']=asset_path(source)
state=root['m_StateInfoList']
rig={k:object_path(root[v]['fileID']) for k,v in {'rootObject':'m_rootObject','leftDoor':'m_LeftDoor','rightDoor':'m_RightDoor','disk':'m_Disk','drawer':'m_Drawer','camera':'m_Camera','logo':'m_Logo'}.items()}
for name,group,field in [('closedCamera','m_CameraInfo','m_ClosedBone'),('hubCamera','m_CameraInfo','m_ClosedWithDrawerBone'),('openCamera','m_CameraInfo','m_OpenedBone'),('closedDrawer','m_DrawerInfo','m_ClosedBone'),('openDrawer','m_DrawerInfo','m_OpenedBone'),('openBoxDrawer','m_DrawerInfo','m_ClosedBoxOpenedBone')]:rig[name]=object_path(state[group][field]['fileID'])
rig.update({'haze':'RootObject/TheBox_SpotLightHaze','backLight':'RootObject/Light_SpotBacklight','motes':'RootObject/FX_LightMotes1','glowRing':'RootObject/TheBox_Outer/GlowRingQuad1'})
def transition(group,prefix,verb):
 values=state[group];return {'seconds':float(values['m_'+prefix+verb+'Sec']),'delay':float(values['m_'+prefix+'DelaySec']),'ease':int(values['m_'+prefix+verb+'EaseType'])}
config={'states':state,'materials':materials,'sourceEnabledButtonColor':root['m_EnabledColor'],'sourceDisabledButtonColor':root['m_DisabledColor'],'cameraIntroSeconds':4.983333,'rig':rig,
 'startup':{'sourceCameraClip':asset_path(next(S.rglob('StartOfGame_BoxCameraPerspective.anim'))),'sourceHazeClip':asset_path(next(S.rglob('StartOfGame_BoxLightHaze.anim'))),'hubSpellSeconds':5.5,'cameraSeconds':4.983333,'lightFadeSeconds':.5,'lightFrom':[0,0,0,1],'lightTo':[1,.4915069043636322,.2549019455909729,1],'particleSpeed':.35},
 'transitions':{'collectionReadyDelay':.15,'camera':transition('m_CameraInfo','Closed','Move'),'doors':transition('m_LeftDoorInfo','Opened','Rotate'),'disk':transition('m_DiskInfo','MainMenu','Rotate'),'drawerOpen':transition('m_DrawerInfo','Opened','Move'),'drawerClose':transition('m_DrawerInfo','Closed','Move')},'sounds':sounds,'buttonActions':button_evidence,
 'note':'Original source hierarchy, poses, clips, state durations/ease IDs and enabled FSM sounds. Startup_Hub source light fade .5 + wait5 = nominal5.5 seconds; camera clip runs concurrently. Original login/download readiness triggers HUB_WITH_DRAWER independently; local readiness is an explicit integration adapter. Doors open only when leaving hub, not during Startup_Hub. Compiled shaders/lighting/audio mixer remain compatibility limits. SoundDef-selected clips take precedence over dormant legacy clip fields.'}
(D/'SourceConfiguration.json').write_text(json.dumps(config,indent=2)+'\n')
print('Prepared',len(records),'source assets;',len(missing),'unresolved references;',len(sounds),'enabled source sound events; original client scripts excluded')
