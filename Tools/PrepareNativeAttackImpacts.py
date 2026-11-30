"""Derive a safe attack-impact adapter from the already recovered original assets.

No existing source asset, GUID or shader is changed. Original scripts are evidence
only. The generated commands cover the concrete exported state/event channels;
unavailable targets and shake callbacks are explicitly retained as omissions.
"""
from pathlib import Path
import hashlib
import json
import re
import yaml

P = Path(__file__).resolve().parent.parent
D = P / 'Assets/_Project/Art/NativeAttackImpacts'
SOURCE = P / 'Assets/_Project/Art/NativeAttacks/SourceConfiguration.json'


def blocks(path):
    return {str(i): (int(c), next(iter(yaml.load(body, Loader=yaml.BaseLoader).values())))
            for c, i, body in re.findall(r'--- !u!(\d+) &(-?\d+)\n(.*?)(?=--- !u!|\Z)', path.read_text(), re.S)}


def paths(objects):
    gos = {i: v for i, (c, v) in objects.items() if c == 1}
    transforms = {i: v for i, (c, v) in objects.items() if c == 4}
    by_go = {v['m_GameObject']['fileID']: i for i, v in transforms.items()}
    def path(go):
        names, tid = [], by_go[go]
        while tid in transforms:
            t = transforms[tid]
            names.append(gos[t['m_GameObject']['fileID']]['m_Name'])
            tid = t['m_Father']['fileID']
        return '/'.join(reversed(names[:-1]))
    return path


def main():
    data = json.loads(SOURCE.read_text())
    root = Path(data['sourceRoot'])
    entries, used_materials = [], set()
    for impact in data['impacts']:
        original = root / impact['source']
        objects = blocks(original)
        path = paths(objects)
        entry = {k: impact[k] for k in ('tier', 'minimumAttack', 'maximumAttack')}
        entry.update(sourcePrefab=impact['prefabAsset'], source=impact['source'],
                     sourceSha256=hashlib.sha256(original.read_bytes()).hexdigest(),
                     particles=[], curves=[], events=[], sounds=[], omissions=[], lifetime=0)
        # Source play-on-awake and explicit PlayNewParticles callbacks are separate.
        for _, (kind, value) in objects.items():
            if kind == 198:
                entry['particles'].append({'path': path(value['m_GameObject']['fileID']),
                    'playOnAwake': value['playOnAwake'] == '1', 'simulationSpeed': float(value['simulationSpeed'])})
            if kind in (23, 199):
                for material in value['m_Materials']:
                    if material.get('guid'):
                        used_materials.add(material['guid'])
        for speed in impact['particlePlayback']:
            prefix = speed['path']
            for particle in entry['particles']:
                if particle['path'] == prefix or particle['path'].startswith(prefix + '/'):
                    # Managed ParticlePlaybackSpeed.Update sets an absolute speed,
                    # never multiplies the serialized speed.
                    particle['simulationSpeed'] = float(speed['sourceSettings']['m_ParticlePlaybackSpeed'])
        for state in impact['states']:
            assert state['stateType'] == 5 and float(state['sourceSettings']['m_StartDelaySec']) == 0
            for animation in state['animations']:
                settings = animation['sourceSettings']
                if settings['m_Enabled'] != '1':
                    continue
                if settings['m_GameObject']['fileID'] == '0':
                    entry['omissions'].append({'clip': animation['clipAsset'], 'reason': 'source null GameObject, target enum 0; source Play returns without playback'})
                    continue
                assert settings['m_Target'] == '0' and settings['m_CrossFadeSec'] == '0'
                speed = float(settings['m_AnimSpeed'])
                clip = next(v for c, v in blocks(P / animation['clipAsset']).values() if c == 74)
                assert not any(clip[k] for k in ('m_PositionCurves', 'm_RotationCurves', 'm_ScaleCurves', 'm_EulerCurves', 'm_PPtrCurves'))
                for curve in clip['m_FloatCurves']:
                    assert curve['classID'] == '21' and curve['attribute'] == '_Color.a' and not curve['path']
                    entry['curves'].append({'path': animation['path'], 'property': '_Color.a', 'clip': animation['clipAsset'],
                        'keys': [{k: float(key[k]) / speed if k == 'time' else float(key[k]) * speed if k in ('inSlope', 'outSlope') else int(key[k]) if k == 'weightedMode' else float(key[k])
                                  for k in ('time', 'value', 'inSlope', 'outSlope', 'inWeight', 'outWeight', 'weightedMode')}
                                 for key in curve['curve']['m_Curve']]})
                for event in clip['m_Events']:
                    name, time = event['functionName'], float(event['time']) / speed
                    if name == 'OnStateFinished':
                        entry['lifetime'] = max(entry['lifetime'], time)
                    elif name == 'PlayNewParticles3andChilds':
                        component = next(v for c, v in objects.values() if c == 114 and
                            v.get('m_GameObject') == settings['m_GameObject'] and 'm_Target2' in v)
                        target = component['m_Target2']['fileID']
                        assert target != '0'
                        entry['events'].append({'path': path(target), 'time': time, 'children': True, 'sourceEvent': name})
                    else:
                        assert name in ('StartShake', 'ShakeAllMinionsRandomLarge')
                        entry['omissions'].append({'event': name, 'time': time, 'reason': 'original camera/minion shake implementation not reconstructed; no replacement motion'})
            for audio in state['audioSources']:
                settings = audio['sourceSettings']
                if settings['m_Enabled'] != '1':
                    continue
                sound = next(s for s in impact['sounds'] if s['path'] == audio['path'])
                definition, source = sound['soundDefSettings'], audio['audioSourceSettings']
                assert definition['m_InstanceLimited'] == '0' and source['Loop'] == '0'
                entry['sounds'].append({'path': audio['path'], 'delay': float(settings['m_StartDelaySec']),
                    'clipPaths': [c['asset'] for c in sound['clips']], 'weights': [c['weight'] for c in sound['clips']],
                    'pitchMin': float(definition['m_RandomPitchMin']), 'pitchMax': float(definition['m_RandomPitchMax']),
                    'volumeMin': float(definition['m_RandomVolumeMin']), 'volumeMax': float(definition['m_RandomVolumeMax']),
                    'baseVolume': float(source['m_Volume']), 'priority': int(source['Priority']),
                    'spatialBlend': float(source['panLevelCustomCurve']['m_Curve'][0]['value']),
                    'pan': float(source['Pan2D']), 'doppler': float(source['DopplerLevel']),
                    'minDistance': float(source['MinDistance']), 'maxDistance': float(source['MaxDistance']),
                    'rolloff': int(source['rolloffMode']), 'scenarioAlternativesOmitted': bool(definition.get('m_ScenarioSpecificRandomClips'))})
        assert entry['lifetime'] > 0
        entries.append(entry)
    materials = []
    for m in data['materials']:
        meta = Path(str(P / m['asset']) + '.meta').read_text()
        if re.search(r'^guid: (\w+)', meta, re.M)[1] not in used_materials:
            continue
        shader = root / m['sourceShaderPath']
        active = sorted(set(re.findall(r'(?m)^\s*(?:\[.*?\]\s*)?(_[A-Za-z0-9_]+)\s*\(', shader.read_text())))
        materials.append({'asset': m['asset'], 'shaderName': m['shaderName'], 'activeProperties': active})
    output = {'entries': entries, 'materials': materials, 'missingTiers': data['missingImpactTiers'],
        'tierInput': 'AttackSpellController.DetermineImpactSpellPrefab: source.GetEntity().GetATK(), not damage after armor/shield or retaliation',
        'placement': 'ActivateImpactEffects: target Card world position; Quaternion.LookRotation(sourceToTarget)',
        'compatibility': ['Only source data channels are evaluated; original scripts/events are never executed.',
            'Source event/key times are retained despite exporter m_StopTime=1 on clips containing later keys/events.',
            'Existing Fireball Source Surface / URP shader bindings; original glow, lighting, soft particles, camera/minion shake and sound mixer ducking are incomplete.',
            'Scenario-specific crowd alternatives are not imported or selected; base SoundDef list is used.',
            'Missing large 6-7 tier is deliberately not replaced by another tier.']}
    D.mkdir(exist_ok=True)
    # Editor tools may read the configuration while other work imports assets.
    # Publish atomically so they cannot observe a truncated, permissively parsed
    # JSON object with entries but no trailing material bindings.
    temporary = D / 'SourceConfiguration.json.tmp'
    temporary.write_text(json.dumps(output, indent=2) + '\n')
    temporary.replace(D / 'SourceConfiguration.json')
    print('Prepared', len(entries), 'impact tiers;', len(materials), 'material bindings; no existing assets rewritten')


if __name__ == '__main__':
    main()
