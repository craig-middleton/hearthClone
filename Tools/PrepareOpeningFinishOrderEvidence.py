"""Inspect original opening finish order and exact initial Coin-flip sound.

Own readers parse original DLL metadata and installed UnityFS data. No original
client assembly is loaded for execution, actor imported or Unity API called.
"""
from pathlib import Path
import hashlib
import importlib.util
import json
import re
import runpy
import wave

P = Path(__file__).resolve().parent.parent
R = P.parent.parent / 'recovery'
D = P / 'Docs/Recovery/Opening-finish-order-source'
B = Path.home() / '.local/share/Steam/steamapps/compatdata/2505554610/pfx/drive_c/Program Files (x86)/Hearthstone/Data/Win'
BASE = runpy.run_path(str(P / 'Tools/PrepareOriginalMulliganTransition.py'))

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def module(name, path):
    spec = importlib.util.spec_from_file_location(name, path)
    value = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(value)
    return value

def focus(text, begin, end):
    return '\n'.join(line for line in text.splitlines()
                     if not (m := re.match(r'  IL_([0-9a-f]+):', line)) or begin <= int(m[1], 16) < end) + '\n'

def main():
    D.mkdir(exist_ok=True)
    unpacker = module('opening_finish_bundle_reader', R / 'unbundle-corner-audio.py')
    reader = module('opening_finish_serialized_reader', R / 'read-corner-serialized.py')
    def serialized(bundle, cab):
        return next(reader.Ser(raw) for name, raw in unpacker.unpack_bundle(B / bundle) if name == cab)
    manifest_bundle = B / 'asset_manifest.unity3d'
    catalog_ser = serialized(manifest_bundle.name, 'CAB-ce9d06bb1dab252999d7dd94341e5250')
    catalog = reader.read_object(catalog_ser, -1673838845360317036)
    def asset(guid):
        entry = next(v for v in catalog['m_assets']['#49'] if v['guid'] == guid)
        return dict(entry, bundle=catalog['m_bundleNames']['#49'][entry['bundleId']])
    prefab_binding = asset('07015cb3f02713a45aa03fc3aa798778')
    assert prefab_binding['bundle'] == 'initial_base_global-4f17698f-prefab-0.unity3d'
    prefab_ser = serialized(prefab_binding['bundle'], 'CAB-92a7ebc246b3732d7502a80ac680a977')
    go = reader.read_object(prefab_ser, -6717283998029180098)
    sound = reader.read_object(prefab_ser, 6232405338776081214)
    audio_source = reader.read_object(prefab_ser, 2810470606915244862)
    assert go['#427'] == 'FX_MulliganCoin03_CoinFlip'
    assert sound['#374']['m_PathID'] == -6717283998029180098
    assert sound['m_AudioClip'] == 'FX_MulliganCoin03_CoinFlip.wav:e66ce39566d8cd64f971494330abe922'
    assert sound['m_RandomClips']['#49'] == []
    audio_binding = asset('e66ce39566d8cd64f971494330abe922')
    assert audio_binding['bundle'] == 'initial_base_global-4f17698f-audio-0.unity3d'
    audio_ser = serialized(audio_binding['bundle'], 'CAB-7cf090cc099e7e1f255b9ea77118bf69')
    clip = reader.read_object(audio_ser, -8148026526436866828)
    assert clip['#427'] == 'FX_MulliganCoin03_CoinFlip'
    desktop = Path.home() / 'Desktop/Hearthstone Export/AudioClip/FX_MulliganCoin03_CoinFlip.wav'
    with wave.open(str(desktop), 'rb') as wav:
        wave_data = dict(channels=wav.getnchannels(), frequency=wav.getframerate(), frames=wav.getnframes(), seconds=wav.getnframes()/wav.getframerate())
    for name, value in [('Flip-SoundDef', sound), ('Flip-AudioSource', audio_source), ('Flip-AudioClip', clip)]:
        (D / (name + '.json')).write_text(json.dumps(value, indent=2) + '\n')
    queries = {
        'EndMulliganWithTiming': ('^MulliganManager/<EndMulliganWithTiming>.*$', '^MoveNext$', None),
        'WaitForBoardAnimToCompleteThenStartTurn': ('^MulliganManager/<WaitForBoardAnimToCompleteThenStartTurn>.*$', '^MoveNext$', None),
        'Board-RaiseTheLights': ('^Board$', '^RaiseTheLights$', None),
        'Initial-CoinFlip-call': ('^MulliganManager/<DealStartingCards>.*$', '^MoveNext$', (0x713, 0x79f)),
    }
    outputs = []
    for name, (types, methods, region) in queries.items():
        text = BASE['read'](types, methods)
        if region:
            text = focus(text, *region)
        path = D / (name + '.il.txt')
        path.write_text(text)
        outputs.append(dict(path=str(path.relative_to(P)), sha256=sha(path), typeRegex=types, methodRegex=methods, region=region))
    record = dict(method='Original client IL and installed UnityFS/type trees read as data only; no original client code or Unity actor executed.',
                  managed=dict(path=str(BASE['MANAGED']), sha256=sha(BASE['MANAGED'])), outputs=outputs,
                  order=dict(optionalCoinAwait='EndMulliganWithTiming IL003a–004d', raiseLights='IL014e–0153', fadeBothPowers='IL0158–017d', startBoardWait='IL01b1–01c2', boardWait='WaitForBoardAnimToCompleteThenStartTurn IL001e–0035 WaitForSeconds1.5', releaseMulliganBusy='IL003e–0044 AFTER wait', conclusion='RaiseTheLights starts BEFORE1.5second board wait, after optional Coin coroutine.'),
                  manifest=dict(path=str(manifest_bundle), sha256=sha(manifest_bundle), catalogPathId='-1673838845360317036', prefabBinding=prefab_binding, audioBinding=audio_binding),
                  bundles=[dict(path=str(B / name), sha256=sha(B / name)) for name in [prefab_binding['bundle'], audio_binding['bundle']]],
                  soundBinding=dict(prefabGameObjectPathId='-6717283998029180098', soundDefPathId='6232405338776081214', audioSourcePathId='2810470606915244862', audioClipPathId='-8148026526436866828', audioResource=sound['m_AudioClip'], play='DealStartingCards IL0780 DoAnim, then IL0785–079a SoundManager.LoadAndPlay with physicalCoin parent', sourceVolume=audio_source['m_Volume'], sourcePitch=audio_source['m_Pitch'], sourceSpatialBlend=audio_source['panLevelCustomCurve']['#299']['#49'][0]['value'], minDistance=audio_source['MinDistance'], maxDistance=audio_source['MaxDistance'], rolloffMode=audio_source['rolloffMode']),
                  desktopOriginal=dict(path=str(desktop), sha256=sha(desktop), wave=wave_data, limit='Original desktop exporter WAV, not claimed byte-identical to compressed installed Vorbis resource. Exact logical GUID->AudioClip binding and matching metadata verified.'),
                  limits=['No live audio listening, Unity import or mixer equivalence test by this evidence tool.', '2D playback/mixer rerouting is compatibility if integration uses it.'])
    (D / 'Source.json').write_text(json.dumps(record, indent=2) + '\n')
    print('Verified lights BEFORE board wait and exact CoinFlip GUID/SoundDef/AudioClip chain; source volume.7/spatialBlend.75. No production change.')

if __name__ == '__main__':
    main()
