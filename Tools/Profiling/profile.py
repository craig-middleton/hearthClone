"""Build a disposable instrumented Linux player from tracked game files only."""
import argparse
import os
from pathlib import Path
import re
import subprocess

here = Path(__file__).resolve().parent
root = here.parents[1]
scopes = {
    'FrontEndController': ['RenderLibrary', 'Render'],
    'NativeCollectionPresentation': ['UpdateContent'],
    'NativeCollectionWorldContent': ['Rebuild'],
    'EffectTester': ['RefreshAll', 'RefreshHandDisplay', 'RefreshBoardDisplay'],
    'AreaSpellAnimator': ['CreateStage'],
    'BattleEffects': ['Ghost'],
}


def prepare(project):
    project.mkdir()
    with subprocess.Popen(['git', 'archive', 'HEAD', 'Assets', 'Packages', 'ProjectSettings'],
                          stdout=subprocess.PIPE, cwd=root) as archive:
        subprocess.run(['tar', '-x', '-C', project], stdin=archive.stdout, check=True)
        if archive.wait():
            raise RuntimeError('git archive failed')
    settings = project / 'ProjectSettings/ProjectSettings.asset'
    text, count = re.subn(r'^  productName: .*$', '  productName: HearthCloneProfileScratch',
                          settings.read_text(), flags=re.M)
    if count != 1:
        raise RuntimeError('Cannot isolate product name')
    settings.write_text(text)
    ui = project / 'Assets/_Project/Scripts/UI'
    for component, methods in scopes.items():
        source = ui / (component + '.cs')
        text = source.read_text()
        for method in methods:
            # Only direct, non-iterator methods. Fail if the original signature has moved.
            pattern = r'\b(?:void|GameObject)\s+' + method + r'\([^)]*\)\s*\{'
            text, count = re.subn(pattern, lambda m: m[0] +
                '\n            using var profileScope = new PhaseOneProfile.Scope("' + method + '");', text)
            if count != 1:
                raise RuntimeError(f'Check probe for {component}.{method}')
        source.write_text(text)
    (ui / 'PhaseOneProfile.cs').write_text((here / 'PhaseOneProfile.cs').read_text())
    editor = project / 'Assets/_Project/Editor'
    (editor / 'ProfileBuild.cs').write_text((here / 'ProfileBuild.cs').read_text())


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('unity', type=Path)
    parser.add_argument('output', type=Path, help='new folder outside the checkout')
    parser.add_argument('--runs', type=int, default=2)
    args = parser.parse_args()
    out = args.output.resolve()
    if out == root or root in out.parents or args.runs < 1:
        parser.error('Choose a new external output folder and at least one run')
    out.mkdir(parents=True)
    project = out / 'project'
    prepare(project)
    revision = subprocess.check_output(['git', 'rev-parse', 'HEAD'], cwd=root, text=True).strip()
    (out / 'revision.txt').write_text(revision + '\n')
    env = dict(os.environ, XDG_CONFIG_HOME=str(out / 'config'))
    subprocess.run([args.unity.resolve(), '-batchmode', '-projectPath', project,
                    '-executeMethod', 'ProfileBuild.Run', '-logFile', out / 'build.log'],
                   check=True, env=env, cwd=out)
    for number in range(1, args.runs + 1):
        run = out / f'run{number}'
        run.mkdir()
        env.update(XDG_CONFIG_HOME=str(run / 'config'), HC_PROFILE_DIR=str(run))
        subprocess.run([out / 'build/Profile.x86_64', '-screen-fullscreen', '0',
                        '-screen-width', '1280', '-screen-height', '720', '-logFile', run / 'player.log'],
                       cwd=run, env=env, check=True, timeout=360)
        if 'PROFILE PASS' not in (run / 'player.log').read_text():
            raise RuntimeError('Missing profile success marker')


if __name__ == '__main__':
    main()
