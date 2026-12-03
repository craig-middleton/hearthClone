"""Prepare exact original highlight inputs, without changing existing bindings.

Original PNG bytes, material settings, state choices, plane vertices/indices/UVs
and local transforms are evidence. Shader math belongs to the independently read
original GPU programs; stale saved floats are not proof of active shader behavior.
"""
from pathlib import Path
import hashlib
import json
import re
import struct
import yaml

P = Path(__file__).resolve().parent.parent
S = P.parent.parent / 'recovery/Box-complete-source/ExportedProject/Assets'
B = S / 'AssetBundles/essential_base_global-prefab-0.unity3d'
D = P / 'Assets/_Project/Art/NativeHighlights'
TEXTURES = ('GenFX_Lines.png', 'GenFX_Black32x32.png', 'Card_InHand_Ally_Silhouette.png',
            'Card_Inhand_Ability_Silhouette.png', 'Hero_Power_Silhouette.png')
PREFABS = ('Card_Hand_Ally', 'Card_Hand_Ability', 'Card_Play_Ally', 'Card_Play_HeroPower')
MATERIALS = ('GenFX_HighlightGreen', 'GenFX_HighlightGreenMouseOver',
             'HighlightGreenInPlay', 'HighlightGreenMouseOverInPlay')
HIGHLIGHT_SCRIPT = '00f3f6ae0ce9ff7dfc22cb8e9b7135e7'


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def blocks(path):
    return {i: (int(k), next(iter(yaml.load(body, Loader=yaml.BaseLoader).values())))
            for k, i, body in re.findall(r'--- !u!(\d+) &(-?\d+)\n(.*?)(?=--- !u!|\Z)', path.read_text(), re.S)}


def guid(path):
    return re.search(r'^guid: (\w+)', Path(str(path) + '.meta').read_text(), re.M)[1]


def graph(objects):
    gos = {i: v for i, (k, v) in objects.items() if k == 1}
    transforms = {i: v for i, (k, v) in objects.items() if k == 4}
    by_go = {v['m_GameObject']['fileID']: i for i, v in transforms.items()}
    def chain(go):
        result, tid = [], by_go[go]
        while tid in transforms:
            t = transforms[tid]
            result.append({'name': gos[t['m_GameObject']['fileID']]['m_Name'],
                'position': [float(t['m_LocalPosition'][axis]) for axis in 'xyz'],
                'rotation': [float(t['m_LocalRotation'][axis]) for axis in 'xyzw'],
                'scale': [float(t['m_LocalScale'][axis]) for axis in 'xyz']})
            tid = t['m_Father']['fileID']
        return list(reversed(result))
    return chain


def main():
    sources = {}
    for meta in S.rglob('*.meta'):
        match = re.search(r'^guid: (\w+)', meta.read_text(errors='replace'), re.M)
        if match:
            sources[match[1]] = meta.with_suffix('')
    texture_records = []
    # First validate destination contents; never silently replace a different copy.
    for name in TEXTURES:
        original = next(p for p in sources.values() if p.name == name)
        target = D / 'Source' / name
        if target.exists() and target.read_bytes() != original.read_bytes():
            raise ValueError('Refusing to replace different highlight source ' + str(target))
        importer = yaml.load(Path(str(original) + '.meta').read_text(), Loader=yaml.BaseLoader)['TextureImporter']
        texture_records.append({'name': name, 'source': str(original.relative_to(S)), 'sourceGuid': guid(original),
            'sourceSha256': sha(original), 'asset': str(target.relative_to(P)), 'bytes': original.stat().st_size,
            'sourceImporter': {key: importer.get(key) for key in ('textureType', 'textureShape', 'alphaIsTransparency', 'alphaSource',
                'textureSettings', 'maxTextureSize', 'textureCompression', 'mipmapEnabled')},
            'sourceMipmaps': importer['mipmaps'], 'treatment': 'byte-identical original PNG; new project GUID, existing assets untouched'})
    tex_by_guid = {t['sourceGuid']: t for t in texture_records}
    material_records = []
    for name in MATERIALS:
        path = S / 'AssetBundles/essential_base_global-material-0.unity3d' / (name + '.mat')
        material = next(v for k, v in blocks(path).values() if k == 21)
        shader_path = sources[material['m_Shader']['guid']]
        declared = sorted(set(re.findall(r'(?m)^\s*(?:\[.*?\]\s*)?(_[A-Za-z0-9_]+)\s*\(', shader_path.read_text())))
        settings = material['m_SavedProperties']
        material_records.append({'name': name, 'source': str(path.relative_to(S)), 'sourceGuid': guid(path), 'sourceSha256': sha(path),
            'sourceShader': str(shader_path.relative_to(S)), 'sourceShaderGuid': guid(shader_path),
            'sourceShaderName': re.search(r'Shader\s+"([^"]+)"', shader_path.read_text())[1],
            'exportedDeclaredProperties': declared,
            'sourceSavedProperties': settings,
            'textures': [{'property': prop, 'sourceGuid': ref['m_Texture'].get('guid'),
                'asset': tex_by_guid.get(ref['m_Texture'].get('guid'), {}).get('asset'),
                'scale': [float(ref['m_Scale'][axis]) for axis in 'xy'],
                'offset': [float(ref['m_Offset'][axis]) for axis in 'xy']}
                for prop, ref in settings['m_TexEnvs'].items()],
            'savedButNotExportedDeclared': sorted(set(settings['m_Floats']) - set(declared))})
    profiles = []
    for name in PREFABS:
        path = B / (name + '.prefab')
        objects = blocks(path)
        state_id, state = next((i, v) for i, (k, v) in objects.items()
            if k == 114 and v['m_Script'].get('guid') == HIGHLIGHT_SCRIPT)
        plane_go = state['m_RenderPlane']['fileID']
        mesh = next(v['m_Mesh'] for k, v in objects.values() if k == 33 and v['m_GameObject']['fileID'] == plane_go)
        renderer = next(v for k, v in objects.values() if k == 23 and v['m_GameObject']['fileID'] == plane_go)
        profiles.append({'prefab': name, 'source': str(path.relative_to(S)), 'sourceSha256': sha(path),
            'sourceComponent': state_id, 'planeTransformChain': graph(objects)(plane_go),
            'sourceMeshGuid': mesh['guid'], 'sourceMesh': str(sources[mesh['guid']].relative_to(S)),
            'templateMaterialGuid': renderer['m_Materials'][0]['guid'],
            'normalStaticMaskGuid': state['m_StaticSilouetteTexture'].get('guid'),
            'normalStaticMaskAsset': tex_by_guid.get(state['m_StaticSilouetteTexture'].get('guid'), {}).get('asset'),
            'greenStates': [{'state': int(s['m_StateType']), 'materialGuid': s['m_Material'].get('guid'),
                'material': sources[s['m_Material']['guid']].stem,
                'offset': [float(s['m_Offset'][axis]) for axis in 'xyz']}
                for s in state['m_HighlightStates'] if s['m_StateType'] in ('4', '5', '6', '7')],
            'sourceSettings': state})
    mesh_path = sources[profiles[0]['sourceMeshGuid']]
    mesh = next(v for k, v in blocks(mesh_path).values() if k == 43)
    vertices = mesh['m_VertexData']
    raw = bytes.fromhex(vertices['_typelessdata'])
    count = int(vertices['m_VertexCount'])
    stride = len(raw) // count
    def channel(index):
        desc = vertices['m_Channels'][index]
        width, fmt = int(desc['dimension']) & 15, {'0': 'f', '1': 'e', '2': 'B'}[desc['format']]
        return [list(struct.unpack_from('<' + fmt * width, raw, i * stride + int(desc['offset']))) for i in range(count)]
    index_format = 'H' if mesh['m_IndexFormat'] == '0' else 'I'
    indices = bytes.fromhex(mesh['m_IndexBuffer'])
    geometry = {'source': str(mesh_path.relative_to(S)), 'sourceGuid': guid(mesh_path), 'sourceSha256': sha(mesh_path),
        'vertexCount': count, 'positions': channel(0), 'colorsBytes': channel(3), 'uv0': channel(4), 'uv1': channel(5),
        'indices': list(struct.unpack('<' + index_format * (len(indices) // struct.calcsize(index_format)), indices)),
        'note': 'Original DXBC confirms UV0 silhouette mask, UV1 flare coordinate blending, and COLOR.r flare/alpha weight. UV1 is non-affine perimeter/radial mapping; never fit one affine world-to-UV1 mask projection.'}
    result = {'sourceRoot': str(S), 'textures': texture_records, 'materials': material_records, 'profiles': profiles, 'plane': geometry,
        'verifiedGpuInputSemantics': {'evidence': 'Docs/Recovery/Green-highlight-source',
            'maskChannel': 'UV0', 'flareChannel': 'UV1 blended by _TexCoordTwoWeight',
            'vertexWeight': 'COLOR.r: twelve inner/center vertices=1; twenty outer vertices=0',
            'sourceBlend': 'SrcAlpha OneMinusSrcAlpha',
            'colorPropertyTypes': '_Color/_HiColor/_Colorize are Vector, not Color',
            'moteParametersActive': False},
        'limits': ['No existing source asset, material, prefab, shader, scene or gameplay binding is modified.',
            'GenFX_HighlightGreen is the hand ready profile; HighlightGreenInPlay is normal in-play AND hero-power ready profile.',
            'In-play minion source provides no static silhouette: its normal/taunt mask must follow the evidenced original runtime capture/compositor.',
            'Exported shader body is a dummy; original DXBC confirms saved mote/scroll floats are inactive for this shader. Do not invent additional mote motion.',
            'No new noise, recolor, motion, blur radius or replacement mask is authored by this preparation.']}
    (D / 'Source').mkdir(parents=True, exist_ok=True)
    for t in texture_records:
        target = P / t['asset']
        if not target.exists():
            target.write_bytes((S / t['source']).read_bytes())
    temporary = D / 'SourceConfiguration.json.tmp'
    temporary.write_text(json.dumps(result, indent=2) + '\n')
    temporary.replace(D / 'SourceConfiguration.json')
    print('Prepared five exact original highlight PNGs, four material profiles/state maps and original 32-vertex dual-UV plane data; existing bindings untouched.')


if __name__ == '__main__':
    main()
