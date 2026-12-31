#!/usr/bin/env bash
# Optional maintenance command. The plugin builds from the committed RGB assets.
set -euo pipefail
cd "$(dirname "$0")"
tmp=$(mktemp -d)
trap 'rm -rf "$tmp"' EXIT
for spec in logo:48 logo:120 logo:240 people:48 people:480; do
    key=${spec%:*}
    size=${spec#*:}
    dest="../src/Jellyfin.Plugin.Dlna/Images/$key$size"
    inkscape "$key.svg" -w "$((4*size))" -o "$tmp/raw.png"
    convert "$tmp/raw.png" -resize "${size}x${size}" -strip -depth 8 "PNG24:$dest.png"
    convert "$dest.png" -strip -sampling-factor 4:4:4 -quality 94 "$dest.jpg"
done
