"""Read original animation-action timing as metadata only; never execute client."""
from pathlib import Path
import json,hashlib
from PrepareOriginalMulliganTransition import read,MANAGED
P=Path(__file__).resolve().parent.parent
D=P/'Docs/Recovery/Mulligan-effect-timing-source'
if __name__=='__main__':
 D.mkdir(exist_ok=True)
 result=read('AnimationPlaythroughAction','OnEnter',MANAGED)
 if 'IL_007a' not in result or 'Finish()' not in result:raise RuntimeError('Unexpected source action; inspect before timing integration')
 (D/'AnimationPlaythrough.il.txt').write_text(result)
 (D/'Source.json').write_text(json.dumps({'assembly':str(MANAGED),'sha256':hashlib.sha256(MANAGED.read_bytes()).hexdigest(),'typeQuery':'AnimationPlaythroughAction','methodQuery':'OnEnter','meaning':'StartAnimation call at IL0074 followed immediately by Finish IL007a. Does not wait for clip; source State4 separate Wait .2 controls transition. Echo continues at original1.5speed.'},indent=2)+'\n')
