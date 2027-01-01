"""Rebuild the in-play Freeze surfaces and shatter effect from Craig's supplied export, without scripts or particle systems."""
from pathlib import Path
import hashlib
import re
import shutil

project = Path(__file__).resolve().parents[1]
source = project.parents[1] / 'recovery/Interface-native-source/ExportedProject/Assets/AssetBundles'
target = project / 'Assets/_Project/Art/NativeMinions/Frozen'
target.mkdir(exist_ok=True)


def asset(bundle, name):
    return source / ('essential_base_global-' + bundle + '.unity3d') / name


def write(path, text):
    path.write_text('\n'.join(line.rstrip() for line in text.splitlines()) + '\n')


def meta(path):
    return Path(str(path) + '.meta')


def guid(path):
    return re.search(r'^guid: (\w+)', meta(path).read_text(), re.M)[1]


original = asset('prefab-0', 'Card_Play_Ally_Frozen.prefab')
assert hashlib.sha256(original.read_bytes()).hexdigest() == 'ceb1195e5625453f17bfb8f4d845d86ca0fe21e6c5f0f56698ea2bb6c61d15bb'
raw = original.read_text()
parts = re.findall(r'(--- !u!(\d+) &(\d+)\n)(.*?)(?=--- !u!|\Z)', raw, re.S)
base = {'Card_Play_Ally_Frozen', 'GameObjectContainer'}
def extract(names):
    objects = {i for _, kind, i, body in parts if kind == '1' and re.search(r'^  m_Name: (.*)$', body, re.M)[1] in names}
    keep = set(objects)
    for _, kind, i, body in parts:
        # Transforms, mesh and particle renderers, filters, particle systems and the audio source.
        if kind in ('4', '23', '33', '198', '199', '82') and re.search(r'm_GameObject: \{fileID: (\d+)', body)[1] in objects:
            keep.add(i)
    assert len(objects) == len(names)
    prefab = raw[:raw.index('--- !u!')]
    for header, kind, i, body in parts:
        if i not in keep:
            continue
        if kind in ('1', '4'):
            body = re.sub(r'^  - (?:component: )?\{fileID: (\d+)\}\n',
                          lambda m: m[0] if m[1] in keep else '', body, flags=re.M)
            body = body.replace('m_Children:\n  m_Father:', 'm_Children: []\n  m_Father:')
        if kind == '23':  # EnableIce sets all three renderers visible.
            body = body.replace('m_Enabled: 0', 'm_Enabled: 1')
        prefab += header + body
    return prefab


prefab = extract(base | {'Frozen_Frost', 'Frozen_mesh', 'InPlay_AllyInnerDisk', 'FX_Mist_new'})
thaw = extract(base | {'FX_Shatter', 'Plane Transform 1', 'FX_Mist_burst', 'SFX_Shatter'})
thaw = thaw.replace('m_Name: Card_Play_Ally_Frozen', 'm_Name: InPlayThaw')
write(target / 'InPlayThaw.prefab', thaw)

shader = guid(target / 'InPlayIce.shader')
for mesh, material, texture, bundle, queue in [
    ('AllyInnerDisk', 'InPlay_AllyInnerDisk-Frozen', 'Gradient_smokey', 'texture-1', 3001),
    ('Stealth_Glass_mesh', 'FX_FrozenFrost', 'FrozenFrost_D', 'texture-1', 3002),
    ('polySurface4', 'GenFX_Frozen-mat_frozenq', 'GenFX_AllyInPlayFrozen_D', 'texture-2', 3003)
]:
    geometry = asset('mesh-0', mesh + '.asset')
    paint = asset('material-0', material + '.mat')
    image = asset(bundle, texture + '.png')
    text = paint.read_text()
    assert guid(geometry) in prefab and guid(paint) in prefab and guid(image) in text
    for path in (geometry, paint, image):
        write(meta(target / path.name), meta(path).read_text())
    write(target / geometry.name, geometry.read_text())
    shutil.copyfile(image, target / image.name)
    # Original shader references are missing. Retain the exported material parameters.
    text = re.sub(r'^  m_Shader: .*$', '  m_Shader: {fileID: 4800000, guid: ' + shader + ', type: 3}', text, flags=re.M)
    text = text.replace('m_CustomRenderQueue: -1', f'm_CustomRenderQueue: {queue}')
    write(target / paint.name, text)

write(target / original.name, prefab)

particles = guid(project / 'Assets/_Project/Art/SourceBoardParticles.shader')
for material, texture in [('GenFX_IceMist1', 'GenFX_Fireball_10_Blue'),
                          ('GenFX_IceShards4', 'GenFX_Ice_Shards4'),
                          ('GenFX_SoftGlow_Trans', 'GenFX_GlowSoft1')]:
    paint = asset('material-0', material + '.mat')
    image = asset('texture-2', texture + '.png')
    text = paint.read_text()
    assert guid(paint) in prefab + thaw and guid(image) in text
    if texture == 'GenFX_GlowSoft1':  # Already tracked under RecoveredInterface.
        shared = project / 'Assets/_Project/RecoveredInterface/AssetBundles' / image.parent.name / image.name
        assert guid(shared) == guid(image)
    else:
        shutil.copyfile(image, target / image.name)
        write(meta(target / image.name), meta(image).read_text())
    text = re.sub(r'^  m_Shader: .*$', '  m_Shader: {fileID: 4800000, guid: ' + particles + ', type: 3}', text, flags=re.M)
    # The two light textures encode falloff in RGB against black. Keep standard
    # alpha blending for the separate transparent shard atlas.
    if material != 'GenFX_IceShards4':
        text = text.replace('    m_Floats:\n', '    m_Floats:\n      _DstBlend: 1\n')
    write(meta(target / paint.name), meta(paint).read_text())
    write(target / paint.name, text)

# The prefab lists the three equally weighted shatter clips. Use the supplied PCM export.
audio = Path.home() / 'Desktop/Hearthstone Export/AudioClip'
clips = re.findall(r'm_Clip: (Shared_Frost_Impact_Small_\d.wav):(\w+)', raw)
assert len(clips) == 3
for name, key in clips:
    shutil.copyfile(audio / name, target / name)
    assert guid(target / name) == key
