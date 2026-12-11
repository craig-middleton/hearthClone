"""Extract original shader program evidence only; never execute source client."""
from pathlib import Path
import importlib.util
P=Path(__file__).resolve().parent.parent
spec=importlib.util.spec_from_file_location('effect_shader_evidence',P/'Tools/PrepareOriginalHighlightEvidence.py')
reader=importlib.util.module_from_spec(spec);spec.loader.exec_module(reader)
reader.TARGETS={'Hero/Particle/Particle Additive + 1','Hero/Particle/Particles_Transparent','Hero/Additive/Additive','Hero/AddMultiply/AddMultiplyFXScrolling'}
reader.DEST=P/'Docs/Recovery/Mulligan-effect-shader-source'
if __name__=='__main__':reader.main()
