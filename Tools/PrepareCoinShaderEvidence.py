"""Decode original Coin GPU programs as data; never run client code."""
from pathlib import Path
import importlib.util
P=Path(__file__).resolve().parent.parent
spec=importlib.util.spec_from_file_location('coin_shader_evidence',P/'Tools/PrepareOriginalHighlightEvidence.py')
reader=importlib.util.module_from_spec(spec);spec.loader.exec_module(reader)
reader.TARGETS={'Custom/Card/UnlitTextureReflection','Hero/AddMultiply/AddMultiplyFXScrollingManual','Hero/Unlit/Unlit_Dissolve','Obsolete/Pegasus/SphereGlowFresnel','Hero/Particle/Particle Additive','Hero/Particle/Particle Additive + 1','Hero/Additive/Additive'}
reader.DEST=P/'Docs/Recovery/Coin-shader-source'
if __name__=='__main__':reader.main()
