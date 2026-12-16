"""Compile the shared game and package an offline HTML build. Requires Python 3.9+ and .NET 8 SDK."""
from pathlib import Path
import argparse
import base64
import gzip
import html
import json
import os
import subprocess

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
RES = ROOT / 'Client' / 'Tidewhirl' / 'Assets' / 'Resources'
PUBLISH = HERE / 'bin/Release/net8.0/publish/wwwroot/_framework'


def encode(data, compress=False):
    if compress:
        data = gzip.compress(data, compresslevel=8, mtime=0)
    return base64.b64encode(data).decode('ascii')


def notices():
    assets = json.loads((HERE / 'obj/project.assets.json').read_bytes())
    packs = assets['project']['frameworks']['net8.0']['downloadDependencies']
    runtime = next(p for p in packs if p['name'].lower().endswith('.mono.browser-wasm'))
    version = runtime['version'][1:].split(',')[0]
    dirs = (Path(folder) / runtime['name'].lower() / version for folder in assets['packageFolders'])
    package = next(path for path in dirs if path.is_dir())
    files = [package / 'LICENSE.TXT', package / 'THIRD-PARTY-NOTICES.TXT']
    files.extend((ROOT / 'ArtSource/Fonts').glob('OFL*.txt'))
    return html.escape('\n\n'.join(p.read_text('utf-8-sig') for p in files))


def runtime_files():
    config = json.loads((PUBLISH / 'blazor.boot.json').read_bytes())
    config['cacheBootResources'] = False
    files = {'blazor.boot.json': encode(json.dumps(config).encode(), True)}
    names = ['dotnet.js']
    for kind in ('jsModuleNative', 'jsModuleRuntime', 'wasmNative', 'assembly'):
        names.extend(config['resources'][kind])
    for name in names:
        data = (PUBLISH / name).read_bytes()
        if name.endswith('.js'):
            # Relative URLs cannot resolve against the temporary blob: module origin.
            # All runtime reads are still handled by withResourceLoader in the page.
            data = data.replace(b'import.meta.url', b'document.baseURI')
        files[name] = encode(data, True)
    return files


def resources(folder, suffix):
    entries = sorted((RES / folder).glob('*.' + suffix))
    if not entries:
        raise RuntimeError('No ' + folder + ' assets. Generate game resources first.')
    return {p.stem: encode(p.read_bytes()) for p in entries}


def main():
    args = argparse.ArgumentParser(description=__doc__)
    args.add_argument('output', nargs='?', type=Path, default=ROOT / 'Builds/Web/Tidewhirl.html')
    path = args.parse_args().output.resolve()
    subprocess.run([os.environ.get('DOTNET', 'dotnet'), 'publish', 'Web.csproj',
                    '-c', 'Release', '--nologo'], cwd=HERE, check=True)
    bundle = {'runtime': runtime_files(), 'art': resources('Art', 'png'),
              'audio': resources('Audio', 'wav')}
    page = (HERE / 'index.template.html').read_text('utf-8')
    page = page.replace('/*BUNDLE*/', json.dumps(bundle).replace('</', r'<\/'))
    font = ROOT / 'ArtSource/Fonts/fredoka.ttf'
    page = page.replace('/*FONT*/', encode(font.read_bytes()) if font.exists() else '')
    page = page.replace('<!--NOTICES-->', notices())
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(page, encoding='utf-8')
    print(f"{path} · {path.stat().st_size:,} bytes · {len(bundle['art'])} PNG · {len(bundle['audio'])} WAV")


if __name__ == '__main__':
    main()
