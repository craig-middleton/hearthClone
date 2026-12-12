"""Read original opening-card metadata, never execute original client code."""
from pathlib import Path
import hashlib
import json
import runpy

P = Path(__file__).resolve().parent.parent
BASE = runpy.run_path(str(P / 'Tools/PrepareOriginalMulliganTransition.py'))
D = P / 'Docs/Recovery/Opening-deal-source'


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main():
    D.mkdir(parents=True, exist_ok=True)
    queries = [
        ('DealStartingCards', '^MulliganManager/<DealStartingCards>.*$', '^MoveNext$', BASE['MANAGED']),
        ('Opening-constants-and-creation', '^MulliganManager$', r'^(\.cctor|HandleGameStart)$', BASE['MANAGED']),
        ('Card-initial-deck-pose', '^Card$', '^Process_OldActorIsNull_ZoneIsHand_IsBeginPhase$', BASE['MANAGED']),
        ('Deck-initial-pose', '^ZoneDeck$', '^SetCardToInDeckState$', BASE['MANAGED']),
        ('Tween-defaults-and-ease', '^iTween(?:/Defaults|/EaseType)?$', r'^(\.cctor|easeInSineOutExpo|easeInOutCubic)$', BASE['ITWEEN']),
    ]
    outputs = []
    for name, types, methods, assembly in queries:
        text = BASE['read'](types, methods, assembly)
        if name == 'Tween-defaults-and-ease':
            text = '\n'.join(line for line in text.splitlines()
                if not line.startswith(' FIELD ') or 'ease' in line.lower()) + '\n'
        target = D / (name + '.il.txt')
        target.write_text(text)
        outputs.append(dict(path=str(target.relative_to(P)), source=str(assembly),
            sourceSha256=sha(assembly), typeRegex=types, methodRegex=methods, sha256=sha(target)))
    (D / 'Source.json').write_text(json.dumps(dict(
        method='Own Mono.Cecil reader only; original assemblies read as metadata, never executed',
        outputs=outputs), indent=2) + '\n')
    print('Saved five source evidence queries with hashes; no original code executed.')


if __name__ == '__main__':
    main()
