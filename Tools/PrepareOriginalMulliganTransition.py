"""Read original managed IL as data; never load/invoke client code or Unity actors.

Uses the existing Mono.Cecil inspector from recovery/card-animation-audit, executing
only that inspection program. Preserve exact source hashes and focused method IL.
"""
from pathlib import Path
import hashlib
import json
import re
import subprocess

PROJECT = Path(__file__).resolve().parent.parent
RECOVERY = PROJECT.parent.parent / 'recovery'
MONO = Path.home() / 'Unity/Hub/Editor/6000.6.9f1/Editor/Data/MonoBleedingEdge/bin/mono'
READER = RECOVERY / 'card-animation-audit/InspectManagedMetadata.exe'
MANAGED = Path.home() / '.local/share/Steam/steamapps/compatdata/2505554610/pfx/drive_c/Program Files (x86)/Hearthstone/Hearthstone_Data/Managed/Assembly-CSharp.dll'
ITWEEN = MANAGED.parent / 'Blizzard.T5.iTween.dll'
DEST = PROJECT / 'Docs/Recovery/Mulligan-transition-source'


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def read(types, methods, assembly=MANAGED):
    return subprocess.run([str(MONO), str(READER), str(assembly), 'il', types, methods],
                          check=True, capture_output=True, text=True).stdout


def main():
    DEST.mkdir(parents=True, exist_ok=True)
    queries = {
        'Mulligan-end': ('^MulliganManager$', '^EndMulligan$'),
        'Mulligan-start-turn': ('^MulliganManager/<WaitForBoardAnimToCompleteThenStartTurn>.*$', '^MoveNext$'),
        'Hand-layout': ('^ZoneHand$', '^(UpdateLayout|FocusCard|GetCardScale|GetCardRotation|GetVisualCardCount|CalcCardCountAndScrunch|GetCardSlot)$'),
        'Mulligan-timing': ('^MulliganManager/<(EndMulliganWithTiming|HandleCoinCard)>.*$', '^MoveNext$'),
        'iTween-clock': ('^iTween$', '^(RetrieveArgs|UpdatePercentage)$', ITWEEN),
        'iTween-defaults': ('^iTween/Defaults$', '^\\.cctor$', ITWEEN),
        'Card-transition': ('^Card$', '^(GetTransition.*|SetTransition.*|\\.ctor)$'),
        'Card-sort': ('^Zone$', '^CardSortComparison$'),
        'Transition-enum': ('^ZoneTransitionStyle$', '.*'),
    }
    outputs = []
    for name, query in queries.items():
        types, methods = query[:2]
        assembly = query[2] if len(query) > 2 else MANAGED
        target = DEST / (name + '.il.txt')
        lines = read(types, methods, assembly).splitlines()
        if name == 'Hand-layout':
            filtered = []
            current = ''
            omitted = False
            for line in lines:
                if line.startswith(' METHOD '):
                    current = line
                match = re.match(r'  IL_([0-9a-fA-F]+):', line)
                keep = True
                if match:
                    offset = int(match[1], 16)
                    if 'ZoneHand::FocusCard(' in current:
                        keep = 0x1d1 <= offset < 0x30a or 0x5b2 <= offset < 0x794
                    elif 'ZoneHand::UpdateLayout(' in current:
                        keep = offset >= 0x1d5
                if keep:
                    filtered.append(line)
                    omitted = False
                elif not omitted:
                    filtered.append('  // unrelated branch instructions omitted; original method offsets retained')
                    omitted = True
            lines = filtered
        target.write_text(''.join(line.rstrip() + '\n' for line in lines))
        outputs.append({'asset': str(target.relative_to(PROJECT)), 'sha256': sha(target),
                        'typeRegex': types, 'methodRegex': methods})
    result = {
        'method': 'Mono.Cecil metadata/IL inspection only. Client DLL is read, never loaded/executed.',
        'managedPath': str(MANAGED), 'managedSha256': sha(MANAGED),
        'iTweenPath': str(ITWEEN), 'iTweenSha256': sha(ITWEEN),
        'readerSource': str(READER.with_suffix('.cs')), 'readerSourceSha256': sha(READER.with_suffix('.cs')),
        'outputs': outputs,
        'confirmedOrdinaryDesktopKeptCardTransition': {
            'origin': 'current source mulligan card world pose',
            'target': 'ZoneHand.GetCardPosition/GetCardRotation/GetCardScale at sorted zone position',
            'positionSeconds': .5, 'rotationScaleSeconds': .25,
            'easeEnum': 16, 'easeName': 'easeOutExpo',
            'positionMode': 'MoveTo position; direct interpolation, no path/arc',
            'order': 'all eligible cards started by one FocusCard loop; no index-based stagger',
            'delay': 'Card.GetTransitionDelay, then reset0; constructor default0',
            'clock': 'scaled Time.deltaTime; useRealTime defaultfalse, no ignoretimescale arg',
            'sourceWaitTiming': '1.5s wait starts after optional Coin coroutine, not necessarily at layout start',
            'initialEulerZDegrees': 352.5,
            'friendlyTargetScale': [.62, .125, .62],
            'opponentMoveSeconds': 1.5,
            'sourceBoardBusyWaitSeconds': 1.5,
        },
        'boundaries': [
            'Normal transition style0 and stationary desktop friendly hand; focused/mobile/card-specific styles differ.',
            'Existing project hand fan remains a retargeting adapter, not original world hand geometry.',
            'Replacement return-to-deck/redeal and Coin summon have separate source paths and are not this kept-card exit.',
            'Source board SplitSurface and1.5s wait are distinct from the kept-card .5s movement.',
        ],
    }
    target = DEST / 'Source.json'
    target.write_text(json.dumps(result, indent=2) + '\n')
    print('Read original metadata; preserved', len(outputs), 'focused IL outputs and exact source SHA256.')


if __name__ == '__main__':
    main()
