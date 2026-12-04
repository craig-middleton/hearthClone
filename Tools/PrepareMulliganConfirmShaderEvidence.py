"""Read original installed Confirm shaders as DXBC metadata, never execute them."""
from pathlib import Path
import importlib.util
P=Path(__file__).resolve().parent.parent
spec=importlib.util.spec_from_file_location('confirm_shader_evidence',P/'Tools/PrepareOriginalHighlightEvidence.py')
reader=importlib.util.module_from_spec(spec);spec.loader.exec_module(reader)
reader.TARGETS={'Hero/Unlit/Unlit_Texture','Hero/Unlit/Unlit_Texture_Desaturate','Hero/Additive/Additive'}
reader.DEST=P/'Docs/Recovery/Mulligan-confirm-shader-source'
if __name__=='__main__':reader.main()
