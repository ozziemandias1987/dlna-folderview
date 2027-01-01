"""Assemble the manual-install payload. Do not copy any server dependencies."""
import json, hashlib, zipfile
from pathlib import Path
base = Path(__file__).resolve().parent
dst = base / 'dist'
from release import info, asset
from datetime import datetime, timezone
meta={k:v for k,v in info.items() if k!='tag'}
meta.update(status='Active',autoUpdate=False,category='General',
    overview='Indexed media folders over DLNA',assemblies=[],
    description='Browse indexed video, audio and photos by folder and filename. Audio and photos are opt-in.',
    timestamp=datetime.now(timezone.utc).strftime('%Y-%m-%dT%H:%M:%SZ'))
files=['Jellyfin.Plugin.Dlna.dll','Jellyfin.Plugin.Dlna.Model.dll','Jellyfin.Plugin.Dlna.Playback.dll','Rssdp.dll']
for src in ('DlnaPlugin.cs','Configuration/config.js'):
    if meta['guid'] not in (base/'src/Jellyfin.Plugin.Dlna'/src).read_text():
        raise ValueError('Plugin identity mismatch')
meta.setdefault('imagePath', 'folderview.png')
(dst/'meta.json').write_text(json.dumps(meta,indent=2)+'\n')
files+=['meta.json']
(dst/'SHA256SUMS').write_text(''.join(hashlib.sha256((dst/n).read_bytes()).hexdigest()+'  '+n+'\n' for n in files))
out=base/'artifacts'
out.mkdir(exist_ok=True)
with zipfile.ZipFile(out/asset,'w',zipfile.ZIP_DEFLATED) as z:
    for n in files+['SHA256SUMS']:
        z.write(dst/n,n)
    z.write(base/'LICENSE','LICENSE')
    z.write(base/'src/Rssdp/LICENSE','LICENSE-Rssdp.txt')
    z.write(base/'NOTICE.md','NOTICE.md')
    z.write(base/'branding/catalog.png','folderview.png')

# Check the archived card, including the path used by manual installations.
with zipfile.ZipFile(out/asset) as z:
    card = json.loads(z.read('meta.json')).get('imagePath')
    if card != 'folderview.png' or z.namelist().count(card) != 1:
        raise ValueError('Missing or ambiguous plugin image')
    png = z.read(card)
    if png != (base/'branding/catalog.png').read_bytes() or png[:8] != b'\x89PNG\r\n\x1a\n':
        raise ValueError('Unexpected plugin image')
    if (int.from_bytes(png[16:20], 'big'), int.from_bytes(png[20:24], 'big')) != (960, 540):
        raise ValueError('Expected a 960x540 plugin image')
    print('PASS: plugin image and imagePath')
