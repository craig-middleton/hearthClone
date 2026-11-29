"""Recover original minion attack assets without importing original gameplay scripts.

Reads the Box export and exact Desktop WAVs only. Existing project GUIDs are reused
without rewriting their assets; new safe hierarchy/rendering copies go exclusively
under NativeAttacks. Original script data, material values and stripped dependencies
are retained as evidence for a separate compatibility/presentation adapter.
"""
from pathlib import Path
import hashlib
import json
import re
import shutil
import yaml


P = Path(__file__).resolve().parent.parent
S = P.parent.parent / 'recovery/Box-complete-source/ExportedProject/Assets'
B = S / 'AssetBundles/essential_base_global-prefab-0.unity3d'
D = P / 'Assets/_Project/Art/NativeAttacks'
AUDIO = Path.home() / 'Desktop/Hearthstone Export/AudioClip'
# AudioSource and original MonoBehaviours are intentionally omitted. Audio source
# settings are recorded separately and exact SoundDef WAVs copied for our adapter.
ALLOWED = {1, 4, 20, 23, 33, 95, 108, 111, 137, 198, 199}
SUFFIXES = {'.prefab', '.mat', '.png', '.asset', '.anim', '.controller', '.tga', '.jpg'}
BUILTIN_GUIDS = {'0000000000000000f000000000000000', '0000000000000000e000000000000000'}


def blocks(path):
    return {int(i): (int(c), next(iter(yaml.load(body, Loader=yaml.BaseLoader).values())))
            for c, i, body in re.findall(r'--- !u!(\d+) &(-?\d+)\n(.*?)(?=--- !u!|\Z)', path.read_text(), re.S)}


def guid(path):
    return re.search(r'^guid: (\w+)', Path(str(path) + '.meta').read_text(), re.M)[1]


def index(root):
    result = {}
    for meta in root.rglob('*.meta'):
        found = re.search(r'^guid: (\w+)', meta.read_text(), re.M)
        if found:
            result[found[1]] = meta.with_suffix('')
    return result


source = index(S)
existing = index(P / 'Assets')
paths, records, materials, sounds = {}, [], [], []
unresolved, stripped_scripts = [], []


def import_asset(original):
    key = guid(original)
    if key in paths:
        return paths[key]
    if original.suffix not in SUFFIXES:
        raise ValueError('Unexpected original dependency ' + str(original))
    reused = key in existing
    target = existing[key] if reused else D / 'Source' / original.name
    if not reused and target.exists() and guid(target) != key:
        target = D / 'Source' / (original.stem + '_' + key[:8] + original.suffix)
    paths[key] = str(target.relative_to(P))
    raw = original.read_bytes()
    if original.suffix in {'.prefab', '.mat', '.asset', '.anim', '.controller'}:
        text = raw.decode()
        if original.suffix == '.prefab':
            parts = re.findall(r'(--- !u!(\d+) &(-?\d+)\n)(.*?)(?=--- !u!|\Z)', text, re.S)
            keep = {int(i) for _, c, i, _ in parts if int(c) in ALLOWED}
            safe = text[:text.index('--- !u!')]
            for header, kind, object_id, body in parts:
                if int(object_id) not in keep:
                    continue
                if int(kind) == 1:
                    body = re.sub(r'(?m)^  - component: \{fileID: (-?\d+)\}\n',
                                  lambda m: m[0] if int(m[1]) in keep else '', body)
                    body = re.sub(r'(?m)^  m_TagString:.*$', '  m_TagString: Untagged', body)
                body = re.sub(r'\{fileID: (-?\d+)\}',
                              lambda m: m[0] if int(m[1]) in keep or int(m[1]) == 0 else '{fileID: 0}', body)
                safe += header + body
            text = safe
        if original.suffix == '.mat':
            value = next(v for c, v in blocks(original).values() if c == 21)
            shader_path = source.get(value['m_Shader'].get('guid'))
            shader_name = ''
            if shader_path and shader_path.exists():
                match = re.search(r'Shader\s+"([^"]+)"', shader_path.read_text())
                if match:
                    shader_name = match[1]
            materials.append({'sourcePath': str(original.relative_to(S)), 'sourceMaterial': value['m_Name'],
                              'asset': paths[key], 'shaderName': shader_name,
                              'sourceShaderPath': str(shader_path.relative_to(S)) if shader_path else '',
                              'sourceSavedProperties': value['m_SavedProperties']})
            text = re.sub(r'(?m)^  m_Shader:.*$', '  m_Shader: {fileID: 0}', text)
        for dependency in sorted(set(re.findall(r'guid: (\w+)', text))):
            if dependency in source and source[dependency].suffix in SUFFIXES:
                import_asset(source[dependency])
            elif dependency not in existing and dependency not in BUILTIN_GUIDS:
                reference = {'source': str(original.relative_to(S)), 'guid': dependency}
                if dependency in source and source[dependency].suffix == '.cs':
                    stripped_scripts.append(reference)
                else:
                    unresolved.append(reference)
                text = re.sub(r'\{fileID: [^,}]+, guid: ' + dependency + r', type: \d+\}', '{fileID: 0}', text)
        if not reused:
            target.write_text(text)
    elif not reused:
        shutil.copyfile(original, target)
    if not reused:
        shutil.copyfile(str(original) + '.meta', str(target) + '.meta')
    records.append({'source': str(original.relative_to(S)), 'asset': paths[key], 'guid': key,
                    'sourceSha256': hashlib.sha256(raw).hexdigest(), 'reused': reused,
                    'treatment': 'builtin hierarchy/rendering components only' if original.suffix == '.prefab'
                    else 'shader reference removed; original saved properties retained' if original.suffix == '.mat'
                    else 'original animation data; unavailable object/script references nulled; events not executed' if original.suffix == '.anim'
                    else 'original bytes'})
    return paths[key]


def graph(objects):
    gos = {str(i): v for i, (c, v) in objects.items() if c == 1}
    transforms = {str(i): v for i, (c, v) in objects.items() if c == 4}
    by_go = {v['m_GameObject']['fileID']: i for i, v in transforms.items()}

    def path(go):
        if go == '0':
            return ''
        names, tid = [], by_go[go]
        while tid in transforms:
            t = transforms[tid]
            names.append(gos[t['m_GameObject']['fileID']]['m_Name'])
            tid = t['m_Father']['fileID']
        return '/'.join(reversed(names[:-1]))
    return gos, transforms, path


def copy_audio_key(key):
    original = AUDIO / key.split(':')[0]
    if not original.is_file():
        raise FileNotFoundError('Missing exact original audio ' + str(original))
    target = D / original.name
    digest = hashlib.sha256(original.read_bytes()).hexdigest()
    if target.exists() and hashlib.sha256(target.read_bytes()).hexdigest() != digest:
        raise ValueError('Refusing to overwrite a different audio asset ' + str(target))
    if not target.exists():
        shutil.copyfile(original, target)
    return {'audioKey': key, 'asset': str(target.relative_to(P)), 'sha256': digest}


def prefab_config(original):
    objects = blocks(original)
    gos, transforms, path = graph(objects)
    state_list, audio_list, playback, shake = [], [], [], []
    for component, (kind, value) in objects.items():
        if kind != 114:
            continue
        if 'm_AudioClip' in value:
            keys = ([{'key': value['m_AudioClip'], 'weight': 1}] if value['m_AudioClip'] else [])
            keys += [{'key': item['m_Clip'], 'weight': float(item['m_Weight'])} for item in value.get('m_RandomClips', [])]
            record = {'sourceSoundDef': str(original.relative_to(S)), 'sourceComponent': str(component),
                      'path': path(value['m_GameObject']['fileID']), 'soundDefSettings': value,
                      'clips': [dict(copy_audio_key(item['key']), weight=item['weight']) for item in keys]}
            # Scenario-specific crowd selection is evidence, not a silently chosen variant.
            record['scenarioClipsCopied'] = False
            if keys:
                audio_list.append(record)
                sounds.append(record)
        if 'm_StateType' in value:
            state = {'sourceComponent': str(component), 'path': path(value['m_GameObject']['fileID']),
                     'stateType': int(value['m_StateType']), 'sourceSettings': value,
                     'animations': [], 'audioSources': []}
            for animation in value.get('m_ExternalAnimatedObjects', []):
                clip_ref = animation['m_AnimClip']
                clip_source = source.get(clip_ref.get('guid'))
                state['animations'].append({'path': path(animation['m_GameObject']['fileID']),
                                            'target': int(animation['m_Target']),
                                            'clipAsset': import_asset(clip_source) if clip_source else None,
                                            'sourceSettings': animation})
            for audio in value.get('m_AudioSources', []):
                audio_source = objects[int(audio['m_AudioSource']['fileID'])][1]
                state['audioSources'].append({'path': path(audio_source['m_GameObject']['fileID']),
                                              'sourceSettings': audio, 'audioSourceSettings': audio_source})
            state_list.append(state)
        if 'm_ParticlePlaybackSpeed' in value:
            playback.append({'path': path(value['m_GameObject']['fileID']), 'sourceSettings': value})
        if 'm_IntensityCurve' in value:
            shake.append({'path': path(value['m_GameObject']['fileID']), 'sourceSettings': value})
    return {'source': str(original.relative_to(S)), 'prefabAsset': import_asset(original),
            'states': state_list, 'sounds': audio_list, 'particlePlayback': playback,
            'cameraShake': shake,
            'sourceTransforms': [{'path': path(v['m_GameObject']['fileID']), 'transform': v} for v in transforms.values()]}


def main():
    (D / 'Source').mkdir(parents=True, exist_ok=True)
    controller_source = B / 'AttackSpellController.prefab'
    controller = next(v for c, v in blocks(controller_source).values() if c == 114 and 'm_ImpactDefHandles' in v)
    attack = prefab_config(B / 'Card_Play_Ally_Friendly_Attack.prefab')
    impacts, missing = [], []
    for index_number, handle in enumerate(controller['m_ImpactDefHandles']):
        name, key = handle['m_spellPrefabName'].split(':')
        minimum, maximum = (int(handle['m_range'][k]) for k in ('m_minValue', 'm_maxValue'))
        # AssetHandle string IDs are source client lookup keys, not necessarily
        # AssetRipper's generated Unity .meta GUIDs. Preserve both in evidence.
        original = B / name
        tier = ('small', 'medium', 'large', 'mega')[index_number]
        if original is None or not original.is_file():
            missing.append({'tier': tier, 'minimumAttack': minimum, 'maximumAttack': maximum,
                            'sourceHandle': handle['m_spellPrefabName'], 'reason': 'Source prefab absent from this export; no substitute imported'})
            continue
        if original.name != name:
            raise ValueError('Source impact handle/name mismatch: ' + str(original))
        impacts.append(dict(prefab_config(original), tier=tier, minimumAttack=minimum,
                            maximumAttack=maximum, sourceHandle=handle['m_spellPrefabName']))
    # Store controller hierarchy separately even though its original MonoBehaviour is stripped.
    config = {'sourceRoot': str(S), 'sourceAttackPrefab': attack['prefabAsset'],
              'sourceControllerPrefab': import_asset(controller_source), 'controllerSettings': controller,
              'attackStates': attack['states'], 'attack': attack, 'impacts': impacts,
              'missingImpactTiers': missing, 'materials': materials, 'sounds': sounds,
              'unresolvedReferences': unresolved, 'strippedOriginalScriptReferences': stripped_scripts,
              'notes': ['No original client scripts imported or executed; safe prefabs retain only builtin rendering/hierarchy components.',
                        'Original shader bodies unavailable; null shader references require a separate disclosed compatibility adapter.',
                        'Animation data is for safe channel baking; do not call AnimationClip.SampleAnimation on exported mixed bindings.',
                        'Original SpellState timings, animation targets, AudioSource and SoundDef settings retained verbatim for reconstruction.',
                        'Scenario-specific crowd clip keys retained as evidence; their WAVs are not imported or substituted.',
                        'Missing large attack tier remains missing; no substitute effect or motion invented.']}
    manifest = {'purpose': 'Original minion attack source recovery; compatibility/runtime integration remains separate.',
                'sourceRoot': str(S), 'files': records,
                'sounds': [{k: v for k, v in sound.items() if k != 'soundDefSettings'} for sound in sounds],
                'missingImpactTiers': missing, 'unresolvedReferences': unresolved,
                'strippedOriginalScriptReferences': stripped_scripts}
    # Validate safe imported prefab contents before producing a successful manifest.
    for record in records:
        target = P / record['asset']
        if target.suffix == '.prefab' and not record['reused']:
            kinds = {int(c) for c in re.findall(r'^--- !u!(\d+) &', target.read_text(), re.M)}
            if not kinds <= ALLOWED:
                raise ValueError('Unexpected component survived import: ' + str(target))
    (D / 'SourceConfiguration.json').write_text(json.dumps(config, indent=2) + '\n')
    (D / 'SourceManifest.json').write_text(json.dumps(manifest, indent=2) + '\n')
    print(json.dumps({'files': len(records), 'newAssets': sum(not r['reused'] for r in records),
                      'impactTiers': [impact['tier'] for impact in impacts], 'missingImpactTiers': missing,
                      'sounds': len(sounds), 'unresolvedReferences': unresolved}, indent=2))


if __name__ == '__main__':
    main()
