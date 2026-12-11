"""Read original camera/viewport metadata and IL only; never execute client logic."""
from pathlib import Path
import json,hashlib,re,subprocess,concurrent.futures,yaml
from PrepareOriginalMulliganTransition import read,MANAGED,RECOVERY,MONO,READER
P=Path(__file__).resolve().parent.parent
DEST=P/'Docs/Recovery/Mulligan-projection-source'
CAM=RECOVERY/'Box-complete-source/ExportedProject/Assets/AssetBundles/essential_base_qualityhigh_global-content-0.unity3d/BoardCameras.prefab'
CALLS=RECOVERY/'card-animation-audit/FindManagedCalls.exe'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 DEST.mkdir(exist_ok=True)
 data={}
 queries={
  'Board-camera':('^BoardCameras$','^(Awake|GetCamera|GetCameras|\\.ctor)$'),
  'Main-camera':('^MainCamera$','^(Awake|OnDestroy)$'),
  'Camera-manager':('^CameraManager$','^set_BaseCamera$'),
  'Popup-projection':('^Hearthstone.UI.PopupRoot$','^(SetMatrixProjection|PerspectiveMtxZRange)$'),
  'Camera-override-dispatch':('^CameraOverridePass$','^(OverrideProjectionMatrix|OverrideViewMatrix)$'),
  'Aspect-position':('^AspectRatioDependentPosition$|^TransformUtil$','^(Awake|GetAspectRatioDependentPosition|GetAspectRatioDependentValue|PhoneAspectRatioScale)$'),
  'Screen-resize':('^ScreenResizeDetector$','^(BeginContextRendering|SaveScreenSize|GetNextBestAspectRatio)$'),
 }
 for label,(types,methods) in queries.items():(DEST/(label+'.il.txt')).write_text(read(types,methods))
 objects={int(i):(int(c),next(iter(yaml.load(b,Loader=yaml.BaseLoader).values()))) for c,i,b in re.findall(r'--- !u!(\d+) &(-?\d+)\n(.*?)(?=--- !u!|\Z)',CAM.read_text(),re.S)}
 camera=next(v for c,v in objects.values() if c==20)
 data['camera']={k:camera[k] for k in ['m_projectionMatrixMode','m_GateFitMode','m_FOVAxisMode','m_SensorSize','m_NormalizedViewPortRect','field of view','orthographic','near clip plane','far clip plane']}
 aspect_guid='f9aa3a079167e4378ba7215e1003cf79'
 board=CAM.parents[1]/'essential_base_global-prefab-0.unity3d/BoardStandardGame.prefab'
 banner=board.with_name('Mulligan_Banner_Choose.prefab')
 raw=board.read_text(); selected={}
 for c,i,b in re.findall(r'--- !u!(\d+) &(-?\d+)\n(.*?)(?=--- !u!|\Z)',raw,re.S):
  if c in ('1','4') or (c=='114' and aspect_guid in b):selected[int(i)]=(int(c),next(iter(yaml.load(b,Loader=yaml.BaseLoader).values())))
 gos={i:v for i,(c,v) in selected.items() if c==1}
 data['headerAspectCheck']={'boardSource':str(board),'boardSha256':sha(board),'bannerSource':str(banner),'bannerSha256':sha(banner),'bannerHasAspectDependentPosition':aspect_guid in banner.read_text(),'boardAspectComponents':[{'gameObject':gos[int(v['m_GameObject']['fileID'])]['m_Name'],'data':v} for c,v in selected.values() if c==114]}
 data['cameraTransforms']=[{k:v[k] for k in ['m_GameObject','m_Father','m_LocalPosition','m_LocalRotation','m_LocalScale']} for c,v in objects.values() if c==4]
 dlls=[p for p in MANAGED.parent.glob('*.dll') if not p.name.startswith(('UnityEngine','System','mscorlib','netstandard','Unity.','Microsoft.'))]
 needles=['Camera::set_projectionMatrix','Camera::set_aspect','Camera::set_rect','Camera::set_pixelRect','Camera::set_nonJitteredProjectionMatrix','Camera::set_fieldOfView','CameraOverridePass::OverrideProjectionMatrix']
 def scan(args):
  asm,needle=args
  result=subprocess.run([str(MONO),str(CALLS),str(asm),needle],capture_output=True,text=True,check=True).stdout
  return asm,needle,result
 hits=[]
 with concurrent.futures.ThreadPoolExecutor(max_workers=6) as pool:
  for asm,needle,result in pool.map(scan,[(asm,n) for asm in dlls for n in needles]):
   if result:
    name=asm.stem+'-'+needle.replace('::','-')+'.il.txt';(DEST/name).write_text(result)
    hits.append({'assembly':asm.name,'needle':needle,'callers':[s for s in result.splitlines() if not s.startswith('IL_')],'evidence':name})
 data.update(method='Own Mono.Cecil inspection programs read source DLLs and native camera YAML only; no source code loaded/invoked.',cameraSource=str(CAM),cameraSha256=sha(CAM),managedSource=str(MANAGED),managedSha256=sha(MANAGED),readerSha256=sha(READER),callReaderSha256=sha(CALLS),queries=queries,scannedAssemblies=[{'path':str(p),'sha256':sha(p)} for p in sorted(dlls)],hits=hits,limits=['Scan covers48 non-Unity/non-framework assemblies; generic Unity camera internals are not fully audited.','Separately inspected URP library setters and stock Perspective callers; no4:3 camera correction was established.','Only PopupRoot uses CameraOverridePass projection override in these client binaries; its math derives current main-camera FOV/aspect, not an authored4:3 board fit.','A4:3-based match to the supplied image is compatibility/reference framing, not recovered ordinary current-client camera behavior.'])
 (DEST/'Source.json').write_text(json.dumps(data,indent=2)+'\n')
 print('Camera metadata and',len(hits),'camera-call groups from',len(dlls),'assemblies preserved; no original camera adjustment proved.')
if __name__=='__main__':main()
