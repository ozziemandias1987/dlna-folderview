#!/usr/bin/env bash
set -euo pipefail
tag=${1:?tag}
channel=$(python3 release.py check "$tag")
ref="refs/heads/catalog-$channel"
remote=$(git ls-remote --refs origin "$ref")
parents=()
if [[ -n $remote ]]; then
    git fetch --no-tags origin "$ref"
    old=$(git rev-parse FETCH_HEAD)
    git show "$old:manifest.json" >artifacts/previous.json
    python3 - <<'PY'
import json
def version(name):
    value=json.load(open('artifacts/'+name+'.json'))[0]['versions'][0]['version']
    return tuple(map(int,value.split('.')))
if version('manifest')<=version('previous'):
    raise SystemExit('Refusing to overwrite an equal or newer version')
PY
    parents=(-p "$old")
fi
if [[ ${2:-} == --check ]]; then exit 0; fi
if [[ ${2:-} != --publish ]]; then exit 2; fi
blob=$(git hash-object -w artifacts/manifest.json)
tree=$(printf '100644 blob %s\tmanifest.json\n' "$blob" | git mktree)
commit=$(git -c user.name='FolderView CI' -c user.email='41898282+github-actions[bot]@users.noreply.github.com' commit-tree "$tree" "${parents[@]}" -m "Update $channel to $tag")
git push origin "$commit:$ref"
