"""Assemble the manual-install payload. Do not copy any server dependencies."""
import json, hashlib, zipfile
from pathlib import Path
base = Path(__file__).resolve().parent
dst = base / 'dist'
meta = dict(name='DLNA FolderView', guid='72aab0ae-7dbf-444b-8af0-822a0e074e52',
            version='0.3.0.0', targetAbi='12.4.0.0', status='Active', autoUpdate=False,
            owner='FolderView contributors', category='General', overview='Indexed video folders over DLNA',
            description='Independent FolderView 0.3.0 beta based on DLNA v14', assemblies=[])
meta.update(timestamp='2026-12-30T00:00:00Z', changelog='English and Polish settings, title preview and save validation.')
files=['Jellyfin.Plugin.Dlna.dll','Jellyfin.Plugin.Dlna.Model.dll','Jellyfin.Plugin.Dlna.Playback.dll','Rssdp.dll']
for src in ('DlnaPlugin.cs','Configuration/config.js'):
    if meta['guid'] not in (base/'src/Jellyfin.Plugin.Dlna'/src).read_text():
        raise ValueError('Plugin identity mismatch')
(dst/'meta.json').write_text(json.dumps(meta,indent=2)+'\n')
files+=['meta.json']
(dst/'SHA256SUMS').write_text(''.join(hashlib.sha256((dst/n).read_bytes()).hexdigest()+'  '+n+'\n' for n in files))
out=base/'artifacts'
out.mkdir(exist_ok=True)
with zipfile.ZipFile(out/'DLNA-FolderView-0.3.0-beta.zip','w',zipfile.ZIP_DEFLATED) as z:
    for n in files+['SHA256SUMS']:
        z.write(dst/n,n)
    z.write(base/'LICENSE','LICENSE')
    z.write(base/'src/Rssdp/LICENSE','LICENSE-Rssdp.txt')
    z.write(base/'NOTICE.md','NOTICE.md')
    z.write(base/'branding/banner.png','folderview.png')
