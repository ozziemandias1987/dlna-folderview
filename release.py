"""Generate one Jellyfin channel entry from the final ZIP. No network access."""
from pathlib import Path
import hashlib, json, re, sys, zipfile

info=json.loads(Path(__file__).with_name('release.json').read_text())
tag=info['tag']
asset='DLNA-FolderView-'+tag[1:]+'.zip'
repo='ozziemandias1987/jellyfin-plugin-dlna-folderview'
channel='beta' if '-beta.' in tag else 'stable'

def check(ref):
    m=re.fullmatch(r'v([0-9]+\.[0-9]+\.[0-9]+)(?:-beta\.([1-9][0-9]*))?',tag)
    if ref!=tag or not m or not re.fullmatch(r'[0-9]+(\.[0-9]+){3}',info['version']):
        raise ValueError('Tag mismatch')
    v=info['version'].split('.')
    if '.'.join(v[:3])!=m[1] or any(int(i)>65534 for i in v):
        raise ValueError('Invalid assembly version')
    if m[2] and m[2]!=v[3]:
        raise ValueError('Beta number must match revision')
    if not m[2] and v[3]!='65534':
        raise ValueError('Stable release requires revision 65534')
    if m[2] and int(v[3])>=65534:
        raise ValueError('Reserved revision')
    return channel

def manifest(path):
    check(tag)
    with zipfile.ZipFile(path) as z:
        meta=json.loads(z.read('meta.json'))
        for k,v in info.items():
            if k!='tag' and v!=meta[k]: raise ValueError(k)
        if z.testzip() is not None: raise ValueError('Damaged ZIP')
        for line in z.read('SHA256SUMS').decode().splitlines():
            sha,name=line.split()
            if hashlib.sha256(z.read(name)).hexdigest()!=sha: raise ValueError(name)
    prefix=f'https://github.com/{repo}/releases/download/{tag}/'
    plugin={k:meta[k] for k in ('guid','name','owner','category','description','overview')}
    plugin['imageUrl']=prefix+'folderview.png'
    release={k:meta[k] for k in ('version','targetAbi','changelog','timestamp')}
    release['sourceUrl']=prefix+asset
    # Jellyfin catalog field. Separate SHA-256 files are supplied with the release.
    release['checksum']=hashlib.md5(path.read_bytes(),usedforsecurity=False).hexdigest()
    plugin['versions']=[release]
    return [plugin]

if __name__=='__main__':
    check(tag)
    match sys.argv[1:]:
        case ['version']: print(info['version'])
        case ['check',ref]: print(check(ref))
        case ['manifest']:
            print(json.dumps(manifest(Path('artifacts')/asset),indent=2,ensure_ascii=False))
        case _: raise SystemExit('Use version, check TAG or manifest')
