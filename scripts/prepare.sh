#!/usr/bin/env bash
set -euo pipefail
tag=${1:?tag}
python3 release.py check "$tag"
python3 release.py manifest >artifacts/manifest.json
git archive --prefix=FolderView/ -o "artifacts/source-$tag.zip" HEAD
cp branding/catalog.png artifacts/folderview.png
(cd artifacts; sha256sum "DLNA-FolderView-${tag#v}.zip" "source-$tag.zip" folderview.png manifest.json > SHA256SUMS)
