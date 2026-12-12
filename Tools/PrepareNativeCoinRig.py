"""Prepare native physical Coin data without importing original client behaviours.

Only original GO/Transform/Mesh/Particle native components survive. Animation clips
are disconnected authoring data with events removed; read curves using
AnimationUtility, NEVER play/sample the mixed clips. Full original curve/event,
FSM/behaviour data and hashes remain in SourceConfiguration/SourceCurves JSON.
Running this preparation resets copied material shader bindings deliberately.
"""
from pathlib import Path
import hashlib,json,re,struct,yaml

P=Path(__file__).resolve().parent.parent
S=P.parent.parent/'recovery/Box-complete-source/ExportedProject/Assets'
D=P/'Assets/_Project/Art/NativeCoinOpening'

def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def guid(name):return hashlib.sha256(('HearthClone/NativeCoinOpening/'+name).encode()).hexdigest()[:32]
def blocks(text,loader=yaml.BaseLoader):
    return [(h,int(c),int(i),b,next(iter(yaml.load(b,Loader=loader).values()))) for h,c,i,b in re.findall(r'(--- !u!(\d+) &(-?\d+)\n)(.*?)(?=--- !u!|\Z)',text,re.S)]
def ints(text):return list(struct.unpack('<'+'I'*(len(text)//8),bytes.fromhex(text))) if text else []

def main():
    (D/'Source').mkdir(parents=True,exist_ok=True)
    index={}
    for meta in S.rglob('*.meta'):
        m=re.search(r'^guid: (\w+)',meta.read_text(errors='replace'),re.M)
        if m:index[m[1]]=meta.with_suffix('')
    source=S/'AssetBundles/essential_base_global-prefab-0.unity3d/Coin.prefab'
    raw=source.read_text();bs=blocks(raw);objects={i:(c,v) for h,c,i,b,v in bs}
    gos={i:v for i,(c,v) in objects.items() if c==1}
    ts={i:v for i,(c,v) in objects.items() if c==4}
    gt={int(v['m_GameObject']['fileID']):i for i,v in ts.items()}
    def path(go):
        names=[]
        while go in gos:
            names.append(gos[go]['m_Name']);parent=int(ts[gt[go]]['m_Father']['fileID']);go=int(ts[parent]['m_GameObject']['fileID']) if parent in ts else 0
        return '/'.join(reversed(names))
    keep={i for i,(c,v) in objects.items() if c in (1,4,23,33,198,199)}
    out=raw[:raw.index('--- !u!')]
    for h,c,i,b,v in bs:
        if i not in keep:continue
        if c==1:
            b=re.sub(r'^  - component: \{fileID: (-?\d+)\}\n',lambda m:m[0] if int(m[1]) in keep else '',b,flags=re.M)
            b=re.sub(r'^  m_TagString:.*$','  m_TagString: Untagged',b,flags=re.M)
        if c in (23,199):b=re.sub(r'^  m_Enabled:.*$','  m_Enabled: 0',b,flags=re.M)
        if c==198:b=re.sub(r'^  playOnAwake:.*$','  playOnAwake: 0',b,flags=re.M)
        out+=h+b
    # A direct AudioClip object binding in Birth is proven independently of its
    # SoundDef resource-address fallback. No guessed filename cues are copied.
    direct_audio={}
    for h,c,i,b,v in bs:
        if c!=114 or 'fsm' not in v:continue
        for state in v['fsm']['states']:
            for parameter in state['actionData']['fsmObjectParams']:
                if parameter['typeName']!='UnityEngine.AudioClip':continue
                g=parameter['value'].get('guid');f=index.get(g)
                if f:direct_audio[g]=f
    queue=sorted(set(re.findall(r'guid: (\w+)',out))|set(direct_audio));selected={}
    while queue:
        g=queue.pop()
        if g in selected or g not in index:continue
        f=index[g]
        if f.suffix not in ('.png','.tga','.mat','.asset','.wav','.ogg'):continue
        selected[g]=f
        if f.suffix in ('.mat','.asset'):queue+=sorted(set(re.findall(r'guid: (\w+)',f.read_text()))-set(selected))
    remap={g:guid(str(f.relative_to(S))) for g,f in selected.items()}
    def mapped(text):
        for old,new in remap.items():text=text.replace('guid: '+old,'guid: '+new)
        return text
    files=[];materials=[]
    assert len({f.name for f in selected.values()})==len(selected),'Source filename collision'
    for g,f in sorted(selected.items()):
        dest=D/'Source'/f.name
        if f.suffix in ('.png','.tga','.wav','.ogg'):dest.write_bytes(f.read_bytes())
        else:
            data=mapped(f.read_text())
            if f.suffix=='.mat':
                original=next(v for h,c,i,b,v in blocks(f.read_text(),yaml.SafeLoader) if c==21)
                sh=index.get(original['m_Shader'].get('guid'));mt=re.search(r'Shader "([^"]+)',sh.read_text()) if sh else None
                materials.append({'asset':str(dest.relative_to(P)),'name':original['m_Name'],'shader':mt[1] if mt else str(sh),'sourceShader':str(sh.relative_to(S)) if sh else None,'sourceShaderSha256':sha(sh) if sh else None,'savedProperties':original['m_SavedProperties']})
                data=re.sub(r'^  m_Shader:.*$','  m_Shader: {fileID: 0}',data,flags=re.M)
            dest.write_text(data)
        meta=Path(str(f)+'.meta').read_text();meta=re.sub(r'^guid:.*$','guid: '+remap[g],meta,flags=re.M);Path(str(dest)+'.meta').write_text(meta)
        files.append({'source':str(f.relative_to(S)),'sha256':sha(f),'sourceGuid':g,'asset':str(dest.relative_to(P)),'guid':remap[g]})
    prefab=D/'OriginalCoinRig.prefab';prefab.write_text(mapped(out));Path(str(prefab)+'.meta').write_text('fileFormatVersion: 2\nguid: '+guid(prefab.name)+'\n')
    animations=[];clips={};behaviours=[]
    for h,c,i,b,v in bs:
        target=path(int(v.get('m_GameObject',{}).get('fileID','0')))
        if c==111:
            animations.append({'path':target,'playAutomatically':v['m_PlayAutomatically'],'default':str(index.get(v['m_Animation'].get('guid'),'UNRESOLVED')).replace(str(S)+'/',''),'clips':[str(index.get(r.get('guid'),'UNRESOLVED')).replace(str(S)+'/','') for r in v['m_Animations']]})
            for r in v['m_Animations']:
                f=index.get(r.get('guid'))
                if not f or f.name in clips:continue
                rawclip=f.read_text();cv=next(v for h,c,i,b,v in blocks(rawclip,yaml.SafeLoader) if c==74)
                clips[f.name]={'source':str(f.relative_to(S)),'sha256':sha(f),'data':cv}
                # Disconnected data only: no source-event MonoBehaviour references
                # are imported. The complete source event list remains JSON below.
                clean=re.sub(r'^  m_Events:.*\Z','  m_Events: []\n',rawclip,flags=re.M|re.S)
                dest=D/'Source'/f.name;dest.write_text(clean)
                Path(str(dest)+'.meta').write_text(re.sub(r'^guid:.*$','guid: '+guid(str(f.relative_to(S))),Path(str(f)+'.meta').read_text(),flags=re.M))
        if c==114:
            sh=index.get(v['m_Script'].get('guid'))
            behaviours.append({'path':target,'fileId':i,'sourceScript':str(sh.relative_to(S)) if sh else None,'sourceData':v})
    (D/'SourceCurves.json').write_text(json.dumps({'method':'Original YAML parsed as data, no AnimationClip sampling or client code. Original keys/tangents/weights/events are preserved. Disconnected .anim copies remove events only.','clips':list(clips.values())},indent=2,allow_nan=False)+'\n')
    particles=[{'path':path(int(v['m_GameObject']['fileID'])),'fileId':i,'serializedModuleSha256':hashlib.sha256(b.encode()).hexdigest(),'playOnAwake':v.get('playOnAwake')} for h,c,i,b,v in bs if c==198]
    manifest={'sourceRoot':str(S),'source':str(source.relative_to(S)),'sourceSha256':sha(source),'files':files,'materials':materials,
      'hierarchy':[{'path':path(go),'goFileId':go,'transformFileId':gt[go],'active':gos[go]['m_IsActive'],'transform':ts[gt[go]]} for go in gos],
      'originalRenderers':[{'path':path(int(v['m_GameObject']['fileID'])),'fileId':i,'enabled':v['m_Enabled'],'materials':v.get('m_Materials')} for h,c,i,b,v in bs if c in (23,199)],
      'particleSystems':particles,'animations':animations,'removedBehaviours':behaviours,
      'removedAudioSources':[{'path':path(int(v['m_GameObject']['fileID'])),'sourceData':v} for h,c,i,b,v in bs if c==82],
      'directBirthAudio':[{'source':str(f.relative_to(S)),'sha256':sha(f),'asset':str((D/'Source'/f.name).relative_to(P)),'sourceGuid':g,'copiedGuid':remap[g]} for g,f in direct_audio.items()],
      'adaptations':['Only all original GO/Transform/MeshFilter/MeshRenderer/ParticleSystem/ParticleSystemRenderer retained; source MonoBehaviour/Animation/AudioSource removed.','All native renderers disabled and particle playOnAwake off for owned runtime simulation/offscreen composition.','Copied material shaders detached pending independently verified compatibility shader binding.','Disconnected AnimationClip data copies retain curves, remove ALL events; NEVER play/sample mixed clips. Full unmodified curves/events with hashes in SourceCurves.json.','Original root prefab pose remains authored; runtime must apply proven MulliganCoinPosition bone.'],
      'unresolvedSourceBindings':['CoinSpawn1_edit legacy class88 m_Emit on FX_SparksSuckin does not match FX_SparksSuckin_new hierarchy.','Coin2Card material slot[1] colour channels on TheCoinManaCap are outside its single serialized material; preserve as unresolved, do not remap.']}
    (D/'SourceConfiguration.json').write_text(json.dumps(manifest,indent=2)+'\n')
    # Execute our metadata inspector only. It reads source assemblies via Cecil;
    # none of the inspected client code is loaded into the process or Unity.
    from PrepareOriginalMulliganTransition import read,MANAGED
    evidence=D/'BehaviourEvidence';evidence.mkdir(exist_ok=True)
    queries=[('Spinner','^Spinner$','^(Update|\\.ctor)$',MANAGED),
      ('TransformOverride','^TransformOverride$','^(Awake|UpdateObject)$',MANAGED),
      ('ScreenCategory','^ScreenCategory$','.*',MANAGED),
      ('PlatformScreenMatch','^PlatformSettings$','^(GetBestScreenMatch|get_Screen)$',MANAGED),
      ('AudioPlaythrough','AudioPlaythroughAction','^(OnEnter|Play)$',MANAGED),
      ('AnimationPlaythrough','AnimationPlaythroughAction','^OnEnter$',MANAGED),
      ('ParticleActions','Particle(Play|Stop)Action','^OnEnter$',MANAGED.parent/'Blizzard.T5.PlayMakerCustomActions.Runtime.dll')]
    outputs=[]
    for name,types,methods,assembly in queries:
        result=read(types,methods,assembly)
        if not result:raise RuntimeError('Missing expected source type '+types)
        target=evidence/(name+'.il.txt');target.write_text(result)
        outputs.append({'asset':str(target.relative_to(P)),'sourceAssembly':str(assembly),'assemblySha256':sha(assembly),'typeQuery':types,'methodQuery':methods})
    (evidence/'Source.json').write_text(json.dumps({'method':'Cecil metadata inspection; never execute original client logic.','outputs':outputs},indent=2)+'\n')
    print('Prepared safe Coin:',len(gos),'objects,',len(particles),'particles,',len(materials),'materials,',len(files),'dependencies,',len(clips),'disconnected authoring clips')

if __name__=='__main__':main()
