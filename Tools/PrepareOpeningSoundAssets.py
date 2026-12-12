"""Copy proven original opening WAV dependencies without resetting rig materials.

Initial Coin flip dispatch is proven. Drop shimmer/poof assets are inventoried but
NOT authorised as audible events: the original receiver has a null target. This
script preserves that blocker rather than inventing a new source route.
"""
from pathlib import Path
import hashlib
import importlib.util
import json
import re
import runpy
import subprocess
import yaml
from concurrent.futures import ThreadPoolExecutor

P = Path(__file__).resolve().parent.parent
R = P.parent.parent / 'recovery'
S = R / 'Box-complete-source/ExportedProject/Assets'
D = P / 'Assets/_Project/Art/NativeCoinOpening'
E = P / 'Docs/Recovery/Opening-finish-order-source'
B = Path.home() / '.local/share/Steam/steamapps/compatdata/2505554610/pfx/drive_c/Program Files (x86)/Hearthstone/Data/Win'
BASE = runpy.run_path(str(P / 'Tools/PrepareOriginalMulliganTransition.py'))

def sha(p):
    return hashlib.sha256(p.read_bytes()).hexdigest()

def guid(name):
    return hashlib.sha256(('HearthClone/NativeCoinOpening/ProvenOpeningSound/' + name).encode()).hexdigest()[:32]

def module(name, path):
    spec = importlib.util.spec_from_file_location(name, path)
    value = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(value)
    return value

def main():
    E.mkdir(exist_ok=True)
    (D / 'Source').mkdir(parents=True, exist_ok=True)
    unpacker = module('opening_sound_bundle_reader', R / 'unbundle-corner-audio.py')
    reader = module('opening_sound_serialized_reader', R / 'read-corner-serialized.py')
    def serialized(bundle, cab):
        return next(reader.Ser(raw) for name, raw in unpacker.unpack_bundle(B / bundle) if name == cab)
    catalog = reader.read_object(serialized('asset_manifest.unity3d', 'CAB-ce9d06bb1dab252999d7dd94341e5250'), -1673838845360317036)
    def asset(g):
        entry = next(v for v in catalog['m_assets']['#49'] if v['guid'] == g)
        return dict(entry, bundle=catalog['m_bundleNames']['#49'][entry['bundleId']])
    cache = {}
    def clip_record(logical):
        name, logical_guid = logical.split(':')
        binding = asset(logical_guid)
        if binding['bundle'] not in cache:
            entries = []
            for cab, raw in unpacker.unpack_bundle(B / binding['bundle']):
                try:
                    ser = reader.Ser(raw)
                except (ValueError, UnicodeDecodeError, EOFError, IndexError):
                    continue
                except Exception:
                    continue  # .resource payloads are not serialized files.
                entries += [(cab, ser, pid) for pid, obj in ser.objects.items() if ser.types[obj['tid']]['cid'] == 83]
            cache[binding['bundle']] = entries
        cab, ser, pid, data = next((cab, ser, pid, v) for cab, ser, pid in cache[binding['bundle']]
                                  if (v := reader.read_object(ser, pid)).get('#427') == Path(name).stem)
        desktop = Path.home() / 'Desktop/Hearthstone Export/AudioClip' / name
        destination = D / 'Source' / name
        destination.write_bytes(desktop.read_bytes())
        template = (D / 'Source/the_coin_card.wav.meta').read_text()
        template = re.sub(r'^guid:.*$', 'guid: ' + guid(logical), template, flags=re.M)
        template = re.sub(r'^  assetBundleName:.*$', '  assetBundleName:', template, flags=re.M)
        Path(str(destination) + '.meta').write_text(template)
        return dict(logicalResource=logical, asset=str(destination.relative_to(P)), guid=guid(logical),
                    originalDesktop=str(desktop), sha256=sha(desktop), bundleBinding=binding,
                    bundleSha256=sha(B / binding['bundle']), cab=cab, audioClipPathId=str(pid), clipMetadata=data,
                    exportLimit='WAV bytes copied unchanged from original desktop export; not byte-identical to original compressed resource.')
    flip = json.loads((E / 'Source.json').read_text())
    initial = clip_record(flip['soundBinding']['audioResource'])
    initial.update(dispatch='DealStartingCards IL0785–079a LoadAndPlay immediately after physical Coin DoAnim, both branches.',
                   sourceVolume=.7, sourcePitch=1, sourceSpatialBlend=.75, integrated2DLimit='2D spatial/mixer retargeting is compatibility; original mix is not certified.')
    inventory = json.loads((P / 'Docs/Recovery/Coin-opening-assets-source.json').read_text())
    events = []
    for row in inventory['animationSoundEvents']:
        definition = S / row['definition']
        objs = [(int(c), next(iter(yaml.safe_load(v).values()))) for c, v in re.findall(r'--- !u!(\d+) &-?\d+\n(.*?)(?=--- !u!|\Z)', definition.read_text(), re.S)]
        sound = next(v for c, v in objs if c == 114)
        audio = next(v for c, v in objs if c == 82)
        assert sound['m_AudioClip'] == row['resourceAddress']
        clip = clip_record(sound['m_AudioClip'])
        event = dict(clip=Path(row['clip']).stem, time=row['time'], function=row['functionName'],
                     soundDef=str(definition.relative_to(S)), soundDefSha256=sha(definition),
                     soundDefData=sound, sourceAudioData=audio, audio=clip,
                     dispatchProven=False, blocker='Drop TargetAnimUtils.m_Target is null; Awake disables behavior, PlaySound returns immediately. No direct m_Target field writes in48 client assemblies. Do not invent a target/event route.')
        events.append(event)
    calls = R / 'card-animation-audit/FindManagedCalls.exe'
    assemblies = [p for p in BASE['MANAGED'].parent.glob('*.dll') if not any(p.name.startswith(v) for v in ['Unity.', 'UnityEngine', 'System.', 'mscorlib', 'netstandard', 'Mono.'])]
    def scan(p):
        result = subprocess.run([str(BASE['MONO']), str(calls), str(p), 'TargetAnimUtils::m_Target'], check=True, capture_output=True, text=True)
        return p, result.stdout
    scans, hits = [], []
    for assembly, text in ThreadPoolExecutor(4).map(scan, assemblies):
        scans.append(dict(path=str(assembly), sha256=sha(assembly)))
        if text:
            output = E / ('TargetAnimUtils-field-references-' + assembly.name + '.txt')
            output.write_text(text)
            assert not any('stfld' in line and 'TargetAnimUtils::m_Target' in line for line in text.splitlines()), 'Target injection found; inspect before dispatch decision'
            hits.append(str(output.relative_to(P)))
    target = E / 'TargetAnimUtils-Awake-PlaySound.il.txt'
    target.write_text(BASE['read']('^TargetAnimUtils$', '^(Awake|PlaySound)$'))
    result = dict(initialFlip=initial, dropEvents=events, targetFieldScan=scans, hits=hits,
                  limits=['Only initial flip sound has proven dispatcher and is ready to bind.', 'Drop event assets are original resolved dependencies, not permission to play absent target injection.', 'No live audio listening, import or mixer-equivalence check by this tool.'])
    (E / 'Opening-sounds.json').write_text(json.dumps(result, indent=2) + '\n')
    manifest_path = D / 'SourceConfiguration.json'
    manifest = json.loads(manifest_path.read_text())
    manifest['openingSoundEvidence'] = dict(path=str((E / 'Opening-sounds.json').relative_to(P)), initialFlip=initial,
        dormantDropEvents=[dict(clip=e['clip'], time=e['time'], audioAsset=e['audio']['asset'], dispatchProven=False, blocker=e['blocker']) for e in events])
    manifest_path.write_text(json.dumps(manifest, indent=2) + '\n')
    print('Copied3 original WAVs with deterministic GUIDs; initialFlip volume.7 binding proven. Drop sounds remain blocked by null source target; scanned', len(scans), 'assemblies.')

if __name__ == '__main__':
    main()
