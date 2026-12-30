"""Assemble the manual-install payload. Do not copy any server dependencies."""
import json, hashlib, zipfile
from pathlib import Path
base = Path(__file__).resolve().parent
dst = base / 'dist'
from release import info, asset
from datetime import datetime, timezone
meta={k:v for k,v in info.items() if k!='tag'}
meta.update(status='Active',autoUpdate=False,category='General',
    overview='Indexed video folders over DLNA',assemblies=[],
    description='Independent DLNA browser for indexed folders and video filenames.',
    timestamp=datetime.now(timezone.utc).strftime('%Y-%m-%dT%H:%M:%SZ'))
files=['Jellyfin.Plugin.Dlna.dll','Jellyfin.Plugin.Dlna.Model.dll','Jellyfin.Plugin.Dlna.Playback.dll','Rssdp.dll']
for src in ('DlnaPlugin.cs','Configuration/config.js'):
    if meta['guid'] not in (base/'src/Jellyfin.Plugin.Dlna'/src).read_text():
        raise ValueError('Plugin identity mismatch')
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
    z.write(base/'branding/banner.png','folderview.png')
