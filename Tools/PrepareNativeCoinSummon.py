"""Prepare original ordinary Coin hand Summon dependencies as safe native data.

No source client behaviors/Animation players are imported. The .anim assets are
read-only channel evidence for an owned explicit-curve adapter, never SampleAnimation.
"""
from pathlib import Path
import re
import json
import hashlib
import yaml

P = Path(__file__).resolve().parent.parent
S = P.parent.parent / 'recovery/Box-complete-source/ExportedProject/Assets'
D = P / 'Assets/_Project/Art/NativeCoinSummon'

def sha(p):
    return hashlib.sha256(p.read_bytes()).hexdigest()

def guid(name):
    return hashlib.sha256(('HearthClone/NativeCoinSummon/' + name).encode()).hexdigest()[:32]

def blocks(text):
    return [(h, int(c), int(i), b, next(iter(yaml.load(b, Loader=yaml.BaseLoader).values())))
            for h, c, i, b in re.findall(r'(--- !u!(\d+) &(-?\d+)\n)(.*?)(?=--- !u!|\Z)', text, re.S)]

def main():
    (D / 'Source').mkdir(parents=True, exist_ok=True)
    source = S / 'AssetBundles/essential_base_global-prefab-0.unity3d/Card_Hand_Ability_SummonIn.prefab'
    raw = source.read_text()
    bs = blocks(raw)
    allowed = {1, 4, 23, 33, 198, 199}
    selected = {i for _, c, i, _, _ in bs if c in allowed}
    components = {i for _, c, i, _, _ in bs if c in allowed - {1}}
    out = raw[:raw.index('--- !u!')]
    for h, c, i, b, v in bs:
        if i not in selected:
            continue
        if c == 1:
            b = re.sub(r'^  - component: \{fileID: (-?\d+)\}\n', lambda m: m[0] if int(m[1]) in components else '', b, flags=re.M)
            b = re.sub(r'^  m_TagString:.*$', '  m_TagString: Untagged', b, flags=re.M)
        if c in (23, 199):
            b = re.sub(r'^  m_Enabled:.*$', '  m_Enabled: 0', b, flags=re.M)
        if c == 198:
            b = re.sub(r'^  playOnAwake:.*$', '  playOnAwake: 0', b, flags=re.M)
        out += h + b
    index = {}
    for meta in S.rglob('*.meta'):
        match = re.search(r'^guid: (\w+)', meta.read_text(errors='replace'), re.M)
        if match:
            index[match[1]] = meta.with_suffix('')
    queue = sorted(set(re.findall(r'guid: (\w+)', out)))
    # Native Animation components were deliberately stripped; retain their clips
    # separately for AnimationUtility.GetEditorCurve/clip.length authoring reads.
    clip_names = ('Secret_AbilityEchoOut.anim', 'Secret_AbilityEchoFade.anim')
    clips = [source.parent / name for name in clip_names]
    queue += [re.search(r'^guid: (\w+)', Path(str(f) + '.meta').read_text(), re.M)[1] for f in clips]
    files = {}
    while queue:
        g = queue.pop()
        if g in files or g not in index:
            continue
        f = index[g]
        if f.suffix not in ('.png', '.mat', '.asset', '.anim'):
            continue
        files[g] = f
        if f.suffix != '.png':
            queue += sorted(set(re.findall(r'guid: (\w+)', f.read_text())) - set(files))
    remap = {g: guid(str(f.relative_to(S))) for g, f in files.items()}
    def mapped(text):
        for old, new in remap.items():
            text = text.replace('guid: ' + old, 'guid: ' + new)
        return text
    manifest_files, materials = [], []
    for g, f in sorted(files.items()):
        dest = D / 'Source' / f.name
        if f.suffix == '.png':
            dest.write_bytes(f.read_bytes())
        else:
            data = mapped(f.read_text())
            if f.suffix == '.mat':
                original = next(v for _, c, _, _, v in blocks(f.read_text()) if c == 21)
                sh = index.get(original['m_Shader'].get('guid'))
                shader_name = re.search(r'Shader "([^"]+)', sh.read_text())[1] if sh else None
                materials.append(dict(asset=str(dest.relative_to(P)), name=original['m_Name'], shader=shader_name,
                                      sourceShader=str(sh.relative_to(S)) if sh else None,
                                      sourceShaderSha256=sha(sh) if sh else None,
                                      savedProperties=original['m_SavedProperties']))
                data = re.sub(r'^  m_Shader:.*$', '  m_Shader: {fileID: 0}', data, flags=re.M)
            if f.suffix == '.anim':
                data = re.sub(r'^  m_Events:.*\Z', '  m_Events: []\n', data, flags=re.M | re.S)
                assert not re.search(r'classID: 114\n', data)
            dest.write_text(data)
        meta = Path(str(f) + '.meta').read_text()
        Path(str(dest) + '.meta').write_text(re.sub(r'^guid:.*$', 'guid: ' + remap[g], meta, flags=re.M))
        manifest_files.append(dict(source=str(f.relative_to(S)), sourceSha256=sha(f), sourceGuid=g,
                                   asset=str(dest.relative_to(P)), guid=remap[g]))
    prefab = D / 'OriginalCoinSummon.prefab'
    prefab.write_text(mapped(out))
    Path(str(prefab) + '.meta').write_text('fileFormatVersion: 2\nguid: ' + guid(prefab.name) + '\n')
    safe_blocks = blocks(prefab.read_text())
    assert all(c in allowed for _, c, _, _, _ in safe_blocks)
    manifest = dict(sourceRoot=str(S), source=str(source.relative_to(S)), sourceSha256=sha(source),
                    files=manifest_files, materials=materials,
                    hierarchy=[dict(fileId=i, name=v['m_Name'], active=v['m_IsActive']) for _, c, i, _, v in bs if c == 1],
                    nativeCounts={str(c): sum(1 for _, k, _, _, _ in safe_blocks if k == c) for c in sorted(allowed)},
                    lifecycle='Birth .5scaled wait -> Secret_AbilityEchoOut -> Actor visible and highlight off; Secret_AbilityEchoFade -> None/SpellStateAction completion. PlayAnimation waits for actual native state completion; default speed1, no source speed change.',
                    clips=[dict(name=f.name, asset=str((D/'Source'/f.name).relative_to(P)),
                                maximumKeyTime=max(float(k) for k in re.findall(r'^        time: (.+)$', f.read_text(), re.M)),
                                exportedStopTime=1, timingLimit='Legacy AnimationState length must be checked independently; never substitute manager fixed1second wait for spell completion.') for f in clips],
                    adaptations=['Only original GO/Transform/Mesh/ParticleSystem/Renderer retained; no source MonoBehaviour, Animation, collider or AudioSource.',
                                 'Original native particle modules/gradients/shape/transform preserved; owned simulation must start explicitly.',
                                 'Renderers disabled for owned offscreen capture, playOnAwake disabled; shader references detached for tested compatibility binding.',
                                 'Source .anim curves copied without events for authoring extraction only; never AnimationClip.SampleAnimation.',
                                 'Coin CardDef binding proven only for ordinary GAME_005 nonpremium visible hand; cosmetic Coin variants outside scope.'])
    (D / 'SourceConfiguration.json').write_text(json.dumps(manifest, indent=2) + '\n')
    print('Prepared safe original Coin summon:', manifest['nativeCounts'], len(manifest_files), 'dependencies; shaders detached, no runtime behaviors or animation players.')

if __name__ == '__main__':
    main()
