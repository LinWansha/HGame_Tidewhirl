"""Check for missing metadata, duplicate GUIDs, broken asset references and bad image sizes."""
from pathlib import Path
import re
import struct
import json
from collections import Counter

root = Path(__file__).resolve().parents[1]
project = root / 'Client' / 'Tidewhirl'
assets = project / 'Assets'
for directory in ('Assets', 'Packages', 'ProjectSettings'):
    if (root/directory).exists():
        raise SystemExit(f'Unexpected {directory}/ at repository root. Unity project: {project}')
    if not (project/directory).is_dir():
        raise SystemExit(f'Missing Unity project directory: {project/directory}')
assert (project/'ProjectSettings/ProjectVersion.txt').is_file()
guids = set()
for path in assets.rglob('*'):
    if path.suffix != '.meta':
        assert Path(str(path)+'.meta').is_file(), path
        continue
    assert path.with_suffix('').exists(), path
    guid = re.search(r'^guid: ([0-9a-f]{32})$',path.read_text(),re.M)[1]
    assert guid not in guids, (guid,path)
    guids.add(guid)
scene = assets/'Scenes/Main.unity'
settings = (project/'ProjectSettings/EditorBuildSettings.asset').read_text()
assert f'path: {scene.relative_to(project).as_posix()}' in settings
assert re.search('guid: ([a-f0-9]+)',Path(str(scene)+'.meta').read_text())[1] in settings
resources = assets/'Resources'
sprites = {p.stem for p in (resources/'Art').glob('*.png')}
draw_table = (assets/'Scripts/View/Dimensions.cs').read_text()
names = set(re.findall(r'\{ "([^"]+)",',draw_table))
assert sprites == names|{'bay'}, (names-sprites,sprites-names)
for folder in ['Art','Audio']:
    paths = list((resources/folder).glob('*'))
    counts = Counter(p.name.lower() for p in paths)
    assert all(n==1 for n in counts.values()), counts
for path,props in [(assets/'Brand/AppIcon.png',(1024,1024,8,2)),
                   (root/'Store/Artwork/play-icon.png',(512,512,8,6)),
                   (root/'Store/Artwork/feature.png',(1024,500,8,2))]:
    header = path.read_bytes()[:26]
    assert header[:8]==b'\x89PNG\r\n\x1a\n' and struct.unpack('>IIBB', header[16:])==props,path
assert (root/'Store/Artwork/play-icon.png').stat().st_size<=1024*1024
assert 'com.unity.modules.audio' in json.loads((project/'Packages/manifest.json').read_text())['dependencies']
print(f'Passed. {len(guids)} asset GUIDs, {len(sprites)} game images and 3 store images.')
