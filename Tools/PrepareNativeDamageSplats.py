"""Recover damage-splat render data only; never import original client scripts.

Only original mesh, texture and font bytes are copied. Script data and source
materials remain JSON evidence, consumed by the narrow editor-side baker.
"""
from pathlib import Path
import hashlib
import json
import re
import shutil
import yaml

PROJECT = Path(__file__).resolve().parent.parent
SOURCE = PROJECT.parent.parent / 'recovery/Box-complete-source/ExportedProject/Assets'
DEST = PROJECT / 'Assets/_Project/Art/NativeDamageSplats'


def guid(path):
    return re.search(r'^guid: (\w+)', Path(str(path) + '.meta').read_text(), re.M)[1]


def index(root):
    result = {}
    for meta in root.rglob('*.meta'):
        match = re.search(r'^guid: (\w+)', meta.read_text(), re.M)
        if match:
            result[match[1]] = meta.with_suffix('')
    return result


def blocks(path):
    # BaseLoader is essential: mesh hex data must remain a string.
    return {str(i): (int(kind), next(iter(yaml.load(body, Loader=yaml.BaseLoader).values())))
            for kind, i, body in re.findall(r'--- !u!(\d+) &(-?\d+)\n(.*?)(?=--- !u!|\Z)', path.read_text(), re.S)}


def main():
    source, existing = index(SOURCE), index(PROJECT / 'Assets')
    copied, paths = [], {}
    (DEST / 'Source').mkdir(parents=True, exist_ok=True)

    def asset(path):
        key = guid(path)
        if key in paths:
            return paths[key]
        if path.suffix not in {'.asset', '.png', '.ttf'}:
            raise ValueError('Not an approved render dependency: ' + str(path))
        if path.suffix == '.asset' and any(c != 43 for c, _ in blocks(path).values()):
            raise ValueError('Only original Mesh assets are permitted')
        target = existing.get(key, DEST / 'Source' / path.name)
        reused = key in existing
        digest = hashlib.sha256(path.read_bytes()).hexdigest()
        if not reused:
            if target.exists() and hashlib.sha256(target.read_bytes()).hexdigest() != digest:
                raise ValueError('Refusing to overwrite a different asset: ' + str(target))
            if not target.exists():
                shutil.copyfile(path, target)
                shutil.copyfile(str(path) + '.meta', str(target) + '.meta')
        paths[key] = str(target.relative_to(PROJECT))
        copied.append(dict(source=str(path.relative_to(SOURCE)), asset=paths[key], guid=key,
                           sourceSha256=digest, reused=reused, treatment='original render asset bytes'))
        return paths[key]

    definitions = []
    for name in ['Card_Play_Ally_DamageSplat', 'Card_Play_Hero_DamageSplat']:
        prefab = SOURCE / 'AssetBundles/essential_base_global-prefab-0.unity3d' / (name + '.prefab')
        objects = blocks(prefab)
        gos = {i: value for i, (kind, value) in objects.items() if kind == 1}
        transforms = {value['m_GameObject']['fileID']: value for _, (kind, value) in objects.items() if kind == 4}
        by_transform = {i: value for i, (kind, value) in objects.items() if kind == 4}
        root_go = next(i for i, value in gos.items() if value['m_Name'] == name)
        scripts = [value for kind, value in objects.values() if kind == 114]
        spell = next(value for value in scripts if 'm_StandardSplat' in value)
        text = objects[spell['m_DamageTextMesh']['fileID']][1]

        def chain(go):
            result = []
            transform = transforms[go]
            while transform['m_GameObject']['fileID'] != root_go:
                result.append({key: transform[key] for key in ['m_LocalPosition', 'm_LocalRotation', 'm_LocalScale']})
                transform = by_transform[transform['m_Father']['fileID']]
            return list(reversed(result))

        variants = []
        for field in ['m_StandardSplat', 'm_HealthSplat', 'm_ArmorSplat', 'm_CorpseSplat', 'm_PoisonSplat', 'm_HealSplat', 'm_BloodCritSplat']:
            go = spell[field]['fileID']
            if go == '0':
                continue
            mesh = next(value for kind, value in objects.values() if kind == 33 and value['m_GameObject']['fileID'] == go)
            renderer = next(value for kind, value in objects.values() if kind == 23 and value['m_GameObject']['fileID'] == go)
            mat_path = source[renderer['m_Materials'][0]['guid']]
            mat = next(value for kind, value in blocks(mat_path).values() if kind == 21)
            paint = mat['m_SavedProperties']['m_TexEnvs']['_MainTex']
            shader = source[mat['m_Shader']['guid']]
            shader_name = re.search(r'Shader\s+"([^"]+)"', shader.read_text())[1]
            variants.append(dict(role=field, name=gos[go]['m_Name'], transforms=chain(go),
                                 mesh=asset(source[mesh['m_Mesh']['guid']]),
                                 texture=asset(source[paint['m_Texture']['guid']]),
                                 sourceMaterial=str(mat_path.relative_to(SOURCE)),
                                 sourceMaterialSha256=hashlib.sha256(mat_path.read_bytes()).hexdigest(),
                                 sourceShader=shader_name, sourceShaderMissingBody='DummyShaderTextExporter' in shader.read_text(),
                                 sourceMaterialProperties=mat['m_SavedProperties']))
        definitions.append(dict(name=name, sourcePrefab=str(prefab.relative_to(SOURCE)),
                                sourceSha256=hashlib.sha256(prefab.read_bytes()).hexdigest(),
                                sourceRootTransform=transforms[root_go], spell=spell,
                                textSettings=text, textTransforms=chain(text['m_GameObject']['fileID']),
                                font=asset(source[text['m_Font']['guid']]), variants=variants,
                                sourceComponents=[dict(sourceScript=str(source[value['m_Script']['guid']].relative_to(SOURCE)),
                                                       sourceSettings=value) for value in scripts]))
    result = dict(sourceRoot=str(SOURCE), assets=copied, definitions=definitions,
                  limitations=['Original gameplay scripts/prefabs/animation events are not imported.',
                               'Original Hero/Unlit/Unlit_TransparentColor shader body is absent.',
                               'Armor/health/corpse splats describe alternate card costs, not ordinary armor absorption.',
                               'No ordinary-hit splat audio is evidenced; alternate-cost audio remains source evidence only.'])
    (DEST / 'SourceConfiguration.json').write_text(json.dumps(result, indent=2) + '\n')
    print('Prepared original damage-splat render dependencies:', len(copied), '; definitions:', len(definitions))


if __name__ == '__main__':
    main()
