"""Project the supplied tavern quads into the existing screen-space splash.

Run in stopped Edit before InstallNativeTavern. The English title uses the
256-unit UI camera. The emissive planes use the door mesh as their coordinate
system so the current centred 16:9 crop stays intact, including on resize.
"""
import json
import re
import shutil
import struct
from pathlib import Path

import yaml

PROJECT = Path(__file__).resolve().parents[1]
SOURCE = PROJECT.parent.parent / 'recovery/Box-complete-source/ExportedProject/Assets/AssetBundles'
PREFABS = SOURCE / 'essential_base_global-prefab-0.unity3d'
MESHES = SOURCE / 'essential_base_global-mesh-0.unity3d'
TEXTURES = SOURCE / 'essential_base_global-texture-1.unity3d'
MENU = PROJECT / 'Assets/_Project/Art/NativeMenu'


def objects(path):
    parts = re.split(r'^--- !u!\d+ &(\d+)\n', path.read_text(), flags=re.M)
    return {int(i): yaml.safe_load(body) for i, body in zip(parts[1::2], parts[2::2])}


def transform(prefab, name):
    nodes = objects(PREFABS / (prefab + '.prefab'))
    matches = [t for node in nodes.values() if (t := node.get('Transform'))
               and nodes[t['m_GameObject']['fileID']]['GameObject']['m_Name'] == name]
    result, = matches
    return result


def xyz(v):
    return tuple(float(v[k]) for k in 'xyz')


def cross(a, b):
    return tuple(a[i-2]*b[i-1] - a[i-1]*b[i-2] for i in range(3))


def apply(t, p):
    v = tuple(x*s for x, s in zip(p, xyz(t['m_LocalScale'])))
    q = t['m_LocalRotation']
    u = cross(xyz(q), v)
    r = cross(xyz(q), u)
    return tuple(x + 2*(float(q['w'])*a+b) + d
                 for x, a, b, d in zip(v, u, r, xyz(t['m_LocalPosition'])))


def quad(path, *parents):
    vd = objects(path)[4300000]['Mesh']['m_VertexData']
    assert vd['m_VertexCount'] == 4
    data = bytes.fromhex(vd['_typelessdata'])
    uv = vd['m_Channels'][4]
    assert uv['stream'] == 0 and uv['format'] in (0, 1)
    points = []
    for i in range(4):
        offset = i * (len(data)//4)
        p = struct.unpack_from('<3f', data, offset)
        for t in parents:
            p = apply(t, p)
        u, v = struct.unpack_from(('<2f', '<2e')[uv['format']], data, offset+uv['offset'])
        points.append((p[0], p[2], u, v))
    return points


def vec(values):
    return {k: round(v, 8) for k, v in zip('xyzw', values)}


def layer(points, cx, cy, height, direction):
    points = [(a*direction,b*direction,s,t) for a,b,s,t in points]
    x, y, u, v = zip(*points)
    # All five source meshes are planar with upright, rectangular UVs.
    for a, b, s, t in points:
        assert abs((a-min(x))/(max(x)-min(x)) - (s-min(u))/(max(u)-min(u))) < 1e-5
        assert abs((b-min(y))/(max(y)-min(y)) - (t-min(v))/(max(v)-min(v))) < 1e-5
    frame = ((sum(x)/4-cx*direction)/height, (sum(y)/4-cy*direction)/height,
             (max(x)-min(x))/height, (max(y)-min(y))/height)
    return dict(frame=vec(frame),
                uv=vec((min(u), min(v), max(u)-min(u), max(v)-min(v))))


def main():
    title = quad(PREFABS/'UI_Logo_enUS_mesh.asset', transform('LogoImage', 'UI_Logo_enUS_mesh'),
                 transform('LogoAnimation', 'LogoContainer'))
    # PegUI world centre z=256, orthographic size=128.
    layers = {'title': layer(title, 0, 256, 256, 1)}
    door = quad(MESHES/'SplashScreen_wide_mesh.asset')
    x, z, _, _ = zip(*door)
    for key, mesh, child, parent in [
            ('blue', 'Glow1', 'Glow1', 'Glows'),
            ('cyan', 'Glow2_0', 'Glow2', 'Glows'),
            ('upper', 'polySurface1', 'polySurface1', 'SplashScreenV2Glow'),
            ('lower', 'polySurface2_0', 'polySurface2', 'SplashScreenV2Glow')]:
        points = quad(MESHES/(mesh+'.asset'), transform('SplashScreen', child),
                      transform('SplashScreen', parent))
        layers[key] = layer(points, sum(x)/4, sum(z)/4, max(z)-min(z), -1)
    (PROJECT/'Docs/Recovery/TavernLayers.json').write_text(json.dumps(layers, indent=2)+'\n')
    for src, dest in [('Logo', 'Title'), ('LogoGlow', 'Spirals'), ('LoadingScreenGlow', 'Light')]:
        shutil.copyfile(TEXTURES/(src+'.png'), MENU/('Tavern'+dest+'.png'))


if __name__ == '__main__':
    main()
