"""Read original shader bundles and decode DXBC tokens; never execute shaders.

The old exported .shader files are placeholders, but original bundles retain
compressed shader program blobs. This narrow evidence tool preserves those bytes
and decodes the SM4 instruction subset actually encountered, with strict lengths.
Token layout: Microsoft's MIT-licensed DirectX-Headers
https://github.com/microsoft/DirectX-Headers/blob/main/include/directx/D3D12TokenizedProgramFormat.hpp
No game assets, shader imports, scene or existing presentation code are modified.
"""
from pathlib import Path
import ctypes
import hashlib
import importlib.util
import json
import re
import struct
import sys

sys.dont_write_bytecode = True
PROJECT = Path(__file__).resolve().parent.parent
RECOVERY = PROJECT.parent.parent / 'recovery'
BUNDLES = Path.home() / '.local/share/Steam/steamapps/compatdata/2505554610/pfx/drive_c/Program Files (x86)/Hearthstone/Data/Win'
DEST = PROJECT / 'Docs/Recovery/Green-highlight-source'
TARGETS = {'Custom/Selection/Highlight', 'Custom/Selection/HighlightMultiSample',
           'Custom/Selection/HighlightMultiSampleBlend', 'Custom/Selection/HighlightMaskBlend',
           'Custom/FullScreen/Blend', 'Custom/FullScreen/Blur', 'Custom/UnlitColor',
           'Custom/Unlit/Color/Grey', 'Custom/Unlit/Color/LightGrey',
           'Custom/Unlit/Color/DarkGrey', 'Custom/Unlit/Color/BlackOverlay', 'Custom/Unlit/Color/White'}
OPS = '''add and break breakc call callc case continue continuec cut default deriv_rtx deriv_rty discard div dp2 dp3 dp4 else emit emitthencut endif endloop endswitch eq exp frc ftoi ftou ge iadd if ieq ige ilt imad imax imin imul ine ineg ishl ishr itof label ld ld_ms log loop lt mad min max customdata mov movc mul ne nop not or resinfo ret retc round_ne round_ni round_pi round_z rsq sample sample_c sample_c_lz sample_l sample_d sample_b sqrt switch sincos udiv ult uge umul umad umax umin ushr utof xor dcl_resource dcl_constant_buffer dcl_sampler dcl_index_range dcl_gs_output_primitive_topology dcl_gs_input_primitive dcl_max_output_vertex_count dcl_input dcl_input_sgv dcl_input_siv dcl_input_ps dcl_input_ps_sgv dcl_input_ps_siv dcl_output dcl_output_sgv dcl_output_siv dcl_temps dcl_indexable_temp dcl_global_flags'''.split()
REGISTERS = {0: 'r', 1: 'v', 2: 'o', 3: 'x', 6: 's', 7: 't', 8: 'cb', 9: 'icb',
             10: 'label', 11: 'primitive', 12: 'depth', 13: 'null', 15: 'coverage'}
ARGUMENTS = {'add': 3, 'and': 3, 'div': 3, 'dp2': 3, 'dp3': 3, 'dp4': 3,
             'eq': 3, 'exp': 2, 'frc': 2, 'ftoi': 2, 'ftou': 2, 'ge': 3,
             'iadd': 3, 'itof': 2, 'ld': 3, 'log': 2, 'lt': 3, 'mad': 4,
             'min': 3, 'max': 3, 'mov': 2, 'movc': 4, 'mul': 3, 'ne': 3,
             'ret': 0, 'round_ne': 2, 'round_ni': 2, 'round_pi': 2, 'round_z': 2,
             'rsq': 2, 'sample': 4, 'sample_l': 5, 'sample_b': 5, 'sample_d': 6,
             'sample_c': 5, 'sample_c_lz': 5, 'discard': 1, 'sqrt': 2, 'utof': 2,
             'ushr': 3, 'ishl': 3, 'or': 3, 'xor': 3}


def sha(data):
    return hashlib.sha256(data).hexdigest()


def module(name, filename):
    spec = importlib.util.spec_from_file_location(name, RECOVERY / filename)
    value = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(value)
    return value


def operand(words, index):
    first = index
    token = words[index]; index += 1
    components, mode, kind = token & 3, (token >> 2) & 3, (token >> 12) & 255
    extended = token >> 31
    modifier = 0
    while extended:
        extra = words[index]; index += 1
        if extra & 63 == 1:
            modifier = (extra >> 6) & 255
        extended = extra >> 31
    indexes = []
    for dim in range((token >> 20) & 3):
        representation = (token >> (22 + 3 * dim)) & 7
        if representation == 0:
            indexes.append(str(words[index])); index += 1
        else:
            raise ValueError('Unsupported relative/64bit operand index at ' + str(first))
    if kind == 4:
        count = 1 if components == 1 else 4
        values = [struct.unpack('<f', struct.pack('<I', x))[0] for x in words[index:index + count]]
        text = 'l(' + ', '.join(format(x, '.9g') for x in values) + ')'
        index += count
    else:
        text = REGISTERS.get(kind, 'registerType' + str(kind))
        if indexes:
            text += indexes[0] + ''.join('[' + value + ']' for value in indexes[1:])
        if components == 2:
            if mode == 0:
                mask = ''.join('xyzw'[x] for x in range(4) if token & (1 << (4 + x)))
                text += '.' + mask
            elif mode == 1:
                text += '.' + ''.join('xyzw'[(token >> (4 + 2 * x)) & 3] for x in range(4))
            elif mode == 2:
                text += '.' + 'xyzw'[(token >> 4) & 3]
            else:
                raise ValueError('Unsupported component selection mode')
    if modifier in (2, 3): text = 'abs(' + text + ')'
    if modifier in (1, 3): text = '-' + text
    if modifier > 3: raise ValueError('Unsupported source modifier ' + str(modifier))
    return text, index


def disassemble(chunk):
    words = list(struct.unpack('<' + 'I' * (len(chunk) // 4), chunk))
    assert len(chunk) % 4 == 0 and words[1] == len(words)
    stage = {0: 'ps', 1: 'vs', 2: 'gs', 5: 'cs'}.get(words[0] >> 16, 'stage' + str(words[0] >> 16))
    lines = [stage + '_' + str((words[0] >> 4) & 15) + '_' + str(words[0] & 15)]
    index = 2
    while index < len(words):
        token = words[index]; opcode = token & 2047
        name = OPS[opcode] if opcode < len(OPS) else 'opcode' + str(opcode)
        size = (token >> 24) & 127
        if name == 'customdata': size = words[index + 1]
        assert size > 0 and index + size <= len(words), (index, size, len(words))
        end = index + size; cursor = index + 1
        extended = token >> 31
        while extended:
            extended = words[cursor] >> 31; cursor += 1
        suffix = '_sat' if token & (1 << 13) and not name.startswith('dcl_') else ''
        args = []
        if name in ARGUMENTS:
            for _ in range(ARGUMENTS[name]):
                text, cursor = operand(words, cursor); args.append(text)
            assert cursor == end, (name, cursor, end)
        elif name in ['dcl_temps', 'dcl_indexable_temp']:
            args = [str(value) for value in words[cursor:end]]; cursor = end
        elif name in ['dcl_global_flags', 'dcl_gs_output_primitive_topology', 'dcl_gs_input_primitive']:
            args = ['controls=' + hex((token >> 11) & 8191)]; cursor = end
        elif name.startswith('dcl_'):
            text, cursor = operand(words, cursor); args.append(text)
            args += ['extra=' + hex(value) for value in words[cursor:end]]; cursor = end
        else:
            raise ValueError('Unsupported encountered opcode: ' + name + ' at dword ' + str(index))
        lines.append(f'{index:04d}: {name}{suffix} ' + ', '.join(args))
        index = end
    return stage, '\n'.join(line.rstrip() for line in lines) + '\n'


def chunks(code):
    assert code[:4] == b'DXBC'
    size, count = struct.unpack_from('<II', code, 24)
    assert size == len(code)
    for offset in struct.unpack_from('<' + 'I' * count, code, 32):
        name, length = struct.unpack_from('<4sI', code, offset)
        assert offset + 8 + length <= size
        yield name.decode(), code[offset + 8:offset + 8 + length]


def main():
    unpacker = module('highlight_bundle_reader', 'unbundle-corner-audio.py')
    reader = module('highlight_serialized_reader', 'read-corner-serialized.py')
    DEST.mkdir(parents=True, exist_ok=True)
    manifest = []
    for bundle_name in ['essential_base_global-material-0.unity3d', 'essential_base_global-shader-0.unity3d',
                        'essential_base_global-prefab-0.unity3d', 'essential_base_global_shared-shader-0.unity3d']:
        bundle = BUNDLES / bundle_name
        for cab, raw in unpacker.unpack_bundle(bundle):
            if cab.endswith(('.resS', '.resource')): continue
            serialized = reader.Ser(raw)
            for pid, obj in serialized.objects.items():
                if serialized.types[obj['tid']]['cid'] != 48: continue
                value = reader.read_object(serialized, pid)
                name = value['m_ParsedForm']['#427']
                if name not in TARGETS: continue
                folder = DEST / name.replace('/', '_')
                folder.mkdir(exist_ok=True)
                compressed = bytes(value['compressedBlob']['#49'])
                offsets = value['offsets']['#49']
                compressed_lengths = value['compressedLengths']['#49']
                decompressed_lengths = value['decompressedLengths']['#49']
                programs = []
                for platform_index, platform in enumerate(value['platforms']['#49']):
                    for segment_index, offset in enumerate(offsets[platform_index]['#49']):
                        csize = compressed_lengths[platform_index]['#49'][segment_index]
                        usize = decompressed_lengths[platform_index]['#49'][segment_index]
                        part = compressed[offset:offset + csize]
                        output = ctypes.create_string_buffer(usize)
                        assert unpacker.lib.LZ4_decompress_safe(part, output, len(part), usize) == usize
                        data = output.raw
                        (folder / f'platform{platform}_segment{segment_index}.bin').write_bytes(data)
                        for number, match in enumerate(re.finditer(b'DXBC', data)):
                            start = match.start(); size = struct.unpack_from('<I', data, start + 24)[0]
                            code = data[start:start + size]
                            assert len(code) == size
                            prefix = f'platform{platform}_segment{segment_index}_program{number}'
                            (folder / (prefix + '.dxbc')).write_bytes(code)
                            for tag, chunk in chunks(code):
                                if tag not in ['SHDR', 'SHEX']: continue
                                stage, text = disassemble(chunk)
                                (folder / (prefix + '_' + stage + '.txt')).write_text(text)
                                programs.append(dict(platform=platform, segment=segment_index, dxbcOffset=start,
                                                     bytes=size, sha256=sha(code), stage=stage,
                                                     asset=str((folder / (prefix + '.dxbc')).relative_to(PROJECT)),
                                                     disassembly=str((folder / (prefix + '_' + stage + '.txt')).relative_to(PROJECT))))
                parsed = dict(value)
                del parsed['compressedBlob']
                (folder / 'SerializedShader.json').write_text(json.dumps(parsed, indent=2) + '\n')
                manifest.append(dict(name=name, bundle=bundle_name, bundleSha256=sha(bundle.read_bytes()),
                                     cab=cab, pathId=str(pid), sourceObjectSha256=sha(raw[obj['offset']:obj['offset'] + obj['size']]),
                                     compressedBlobSha256=sha(compressed), programs=programs))
                print(name, ':', len(programs), 'safely decoded programs')
    (DEST / 'Manifest.json').write_text(json.dumps(dict(method='Read serialized original shader program blobs; LZ4 decode and DXBC token inspection only; no original shader/client execution.',
                                                       sourceBundleRoot=str(BUNDLES), shaders=manifest), indent=2) + '\n')


if __name__ == '__main__':
    main()
