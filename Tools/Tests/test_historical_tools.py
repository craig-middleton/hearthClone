"""Run with python3 -B -m unittest discover -s Tools/Tests."""
from pathlib import Path
import json
import shutil
import subprocess
import sys
import tempfile
import unittest
from unittest.mock import patch

TOOLS = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(TOOLS))
import editor_api
import native_source


class ToolSafety(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        self.project = self.root / 'project'
        self.source = self.root / 'source'
        self.output = self.root / 'candidate'
        self.source.mkdir()
        (self.project / 'Tools').mkdir(parents=True)
        for script in ['PrepareNativeMenu.py', 'PrepareNativeCollection.py', 'native_source.py']:
            shutil.copyfile(TOOLS / script, self.project / 'Tools' / script)
        self.art = self.project / 'Assets/_Project/Art/NativeCollection'
        self.art.mkdir(parents=True)
        (self.art / 'SourceManifest.json').write_text('keep this')
        self.number = 0

    def asset(self, name, body):
        self.number += 1
        path = self.source / name
        path.parent.mkdir(exist_ok=True, parents=True)
        path.write_text(body)
        Path(str(path) + '.meta').write_text(f'guid: {self.number:032x}\n')
        return path

    def collection(self):
        for name in ('CollectionPage', 'PagingArrow', 'DeckCardBarNew'):
            self.asset(name + '.prefab', '--- !u!1 &1\nGameObject: {m_Name: Test}\n')
        self.asset('PageTurnLeft.anim', 'AnimationClip: {}')
        self.asset('PageTurnRight.anim', 'AnimationClip: {}')
        return self.asset('CollectionManager.prefab', '''--- !u!1 &1
GameObject: {m_Name: Root}
--- !u!4 &2
Transform: {m_GameObject: {fileID: 1}, m_Father: {fileID: 0}}
--- !u!1 &3
GameObject: {m_Name: Scroll}
--- !u!4 &4
Transform: {m_GameObject: {fileID: 3}, m_Father: {fileID: 2}}
--- !u!114 &5
MonoBehaviour: {m_ScrollBounds: {fileID: 6}}
--- !u!65 &6
BoxCollider:
  m_GameObject: {fileID: 3}
  m_Center: {x: 0, y: 0, z: 0}
  m_Size: {x: 1, y: 1, z: 1}
''')

    def invoke(self, kind='Collection', output=True, failure=None):
        def snapshot():
            return {p: p.read_bytes() for base in (self.project, self.source)
                    for p in base.rglob('*') if p.is_file()}
        before = snapshot()
        args = [sys.executable, self.project / f'Tools/PrepareNative{kind}.py', '--source', self.source]
        if output:
            args += ['--output', self.output]
        result = subprocess.run(args, capture_output=True, text=True, timeout=15)
        self.assertEqual(snapshot(), before)
        if failure:
            self.assertNotEqual(result.returncode, 0)
            self.assertIn(failure, result.stderr)
        else:
            self.assertEqual(result.returncode, 0, result.stderr)

    def test_validation_and_staging(self):
        self.collection()
        self.invoke(output=False)
        self.assertFalse(self.output.exists())
        self.invoke()
        self.assertEqual(json.loads((self.output / 'SourceConfiguration.json').read_text())['scrollBounds']['path'], 'Scroll')
        self.assertNotIn('MonoBehaviour', (self.output / 'Source/CollectionManager.prefab').read_text())
        self.invoke(failure='new directory')

    def test_missing_dependency_and_late_configuration_failure(self):
        manager = self.collection()
        clip = self.source / 'PageTurnLeft.anim'
        clip.write_text('guid: ' + 'a' * 32)
        self.invoke(failure='Unresolved dependency')
        clip.write_text('AnimationClip: {}')
        manager.write_text(manager.read_text().replace('m_ScrollBounds: {fileID: 6}', 'm_ScrollBounds: {fileID: 999}'))
        self.invoke(failure='999')
        self.assertFalse(self.output.exists())

    def test_menu_missing_dependency(self):
        # Resolve the ordinary seeds, then leave a retained external reference missing.
        seeds = json.loads((TOOLS.parent / 'Assets/_Project/Art/NativeMenu/SourceManifest.json').read_text())['seeds']
        for seed in seeds:
            if seed.endswith('.anim'):
                self.asset(seed, 'AnimationClip: {}')
            elif seed.endswith('.prefab'):
                self.asset(seed, '''--- !u!1 &1
GameObject: {m_Name: Root, link: {fileID: 1, guid: aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa}}
--- !u!114 &2
MonoBehaviour: {m_StateInfoList: {}}
''')
        self.invoke('Menu', failure='Unresolved dependency')
        self.assertFalse(self.output.exists())

    def test_ambiguous_source(self):
        self.collection()
        self.asset('another/PagingArrow.prefab', 'duplicate seed')
        self.invoke(failure='Expected exactly one')
        (self.source / 'another/PagingArrow.prefab.meta').write_bytes((self.source / 'PagingArrow.prefab.meta').read_bytes())
        self.invoke(failure='Duplicate GUID')
        self.assertFalse(self.output.exists())

    def test_destinations(self):
        self.collection()
        alias = self.root / 'link'
        alias.symlink_to(self.art, target_is_directory=True)
        for base in (self.source, self.project, alias):
            self.output = base / 'unwanted'
            self.invoke(failure='outside')
            self.assertFalse(self.output.exists())

    def test_failed_publish(self):
        with patch.object(sys, 'argv', ['prepare', '--source', str(self.source), '--output', str(self.output)]):
            plan = native_source.SourcePlan(self.project, 'NativeCollection')
        plan.document('SourceManifest.json', {})
        plan.document('SourceConfiguration.json', {})
        before = set(self.root.iterdir())
        with patch.object(Path, 'rename', side_effect=OSError('publication failed')):
            with self.assertRaisesRegex(OSError, 'publication failed'):
                plan.finish()
        self.assertEqual(before, set(self.root.iterdir()))

    def test_retired_scripts_never_reach_editor(self):
        archived = list((TOOLS / 'Historical').glob('*.cs.txt'))
        self.assertEqual(len(archived), 10)
        with patch.object(editor_api, 'request') as request:
            for path in archived:
                self.assertTrue(path.read_text().startswith('#error'))
                for name in (str(path), 'Tools/' + path.stem):
                    self.assertFalse(editor_api.command('script run', file=name)['success'])
            request.assert_not_called()


if __name__ == '__main__':
    unittest.main()
