"""Read original Unity exports and stage reviewed candidates outside both inputs."""
import argparse
import json
from pathlib import Path
import re
import tempfile


def guid_of(meta):
    matches = re.findall(rb'^guid: ([0-9a-f]{32})\r?$', meta, re.MULTILINE)
    if len(matches) != 1:
        raise ValueError('Expected one Unity GUID in metadata')
    return matches[0].decode()


def index_assets(root):
    assets = {}
    for meta in root.rglob('*.meta'):
        try:
            guid = guid_of(meta.read_bytes())
        except ValueError as error:
            raise ValueError(f'{meta}: {error}') from error
        path = meta.with_suffix('')
        if guid in assets:
            raise ValueError(f'Duplicate GUID {guid}: {assets[guid]} and {path}')
        assets[guid] = path
    return assets


def unique(root, name):
    matches = list(root.rglob(name))
    if len(matches) != 1:
        raise ValueError(f'Expected exactly one {name} in {root}, found {len(matches)}')
    return matches[0]


def read(path):
    if path.is_symlink() or not path.is_file():
        raise ValueError(f'Missing or linked input: {path}')
    data = path.read_bytes()
    if not data or data.startswith(b'version https://git-lfs.github.com/spec/'):
        raise ValueError(f'Empty input or LFS pointer: {path}')
    return data


class SourcePlan:
    def __init__(self, project, folder, default_source=None):
        parser = argparse.ArgumentParser(description=__doc__)
        parser.add_argument('--source', type=Path, default=default_source, required=default_source is None)
        parser.add_argument('--output', type=Path, help='new external candidate directory (default: validate only)')
        args = parser.parse_args()
        self.project = project
        self.folder = project / 'Assets/_Project/Art' / folder
        self.source = args.source.resolve(strict=True)
        if not self.source.is_dir() or self.source.is_relative_to(project) or project.is_relative_to(self.source):
            parser.error('Use a separate original export directory')
        if self.folder.resolve() != self.folder:
            parser.error('Linked project output folder')
        self.output = None
        if args.output is not None:
            target = args.output
            if target.is_symlink() or target.exists() or not target.parent.is_dir():
                parser.error('Choose a new directory with an existing parent')
            self.output = target.resolve()
            if any(self.output.is_relative_to(root) for root in (project, self.source)):
                parser.error('Output must be outside the project and original export')
        self.index = index_assets(self.source)
        self.existing = {}
        self.installed = {}
        for guid, path in index_assets(project / 'Assets').items():
            if path.is_relative_to(self.folder / 'Source'):
                self.installed[guid] = path
            else:
                self.existing[guid] = path
        self.files = {}

    def add(self, path, data):
        relative = path.relative_to(self.folder)
        if path.resolve() != path or relative in self.files:
            raise ValueError(f'Linked or duplicate destination: {path}')
        self.files[relative] = data

    def dependencies(self, source, text):
        # Shader references have already been extracted. Never follow client code.
        for guid in sorted(set(re.findall(r'guid: (\w+)', text))):
            if guid in self.index:
                path = self.index[guid]
                if path.suffix in ('.cs', '.controller', '.shader'):
                    raise ValueError(f'Unsupported retained reference in {source}: {path}')
                yield path
            elif guid in self.existing:
                read(self.existing[guid])
            elif guid != '0000000000000000e000000000000000':
                raise ValueError(f'Unresolved dependency in {source}: {guid}')

    def asset(self, source, guid, target, data):
        if self.index.get(guid) != source or not source.resolve().is_relative_to(self.source):
            raise ValueError(f'Unexpected source identity: {source}')
        if guid in self.existing:
            if self.existing[guid] != target:
                raise ValueError(f'Invalid reused asset: {target}')
            read(target)
            return
        if self.installed.get(guid, target) != target:
            raise ValueError(f'GUID {guid} is already installed at {self.installed[guid]}')
        meta = Path(str(target) + '.meta')
        if target.exists() or meta.exists():
            if not target.is_file() or guid_of(read(meta)) != guid:
                raise ValueError(f'Existing asset/metadata conflict: {target}')
            # Installed materials have compatible shaders. Keep their importer settings too.
            if target.suffix == '.mat':
                data = read(target)
            metadata = read(meta)
        else:
            metadata = read(Path(str(source) + '.meta'))
        if guid_of(metadata) != guid:
            raise ValueError(f'Source metadata changed: {source}')
        self.add(target, data)
        self.add(meta, metadata)

    def document(self, name, value):
        self.add(self.folder / name, (json.dumps(value, indent=2, allow_nan=False) + '\n').encode())

    def finish(self):
        if self.output is None:
            print('Validation passed. No files written.')
            return
        # Only publish a complete directory. A failed write leaves no partial candidate.
        with tempfile.TemporaryDirectory(dir=self.output.parent) as temp:
            stage = Path(temp) / 'candidate'
            for path, data in self.files.items():
                dest = stage / path
                dest.parent.mkdir(parents=True, exist_ok=True)
                with dest.open('xb') as stream:
                    stream.write(data)
            if self.output.exists() or self.output.is_symlink():
                raise FileExistsError(self.output)
            stage.rename(self.output)
        print('Review candidate at', self.output)
