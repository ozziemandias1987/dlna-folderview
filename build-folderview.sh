#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
project=src/Jellyfin.Plugin.Dlna/Jellyfin.Plugin.Dlna.csproj
export DOTNET_CLI_TELEMETRY_OPTOUT=1
dotnet restore "$project" --locked-mode -m:1 -nr:false
dotnet build "$project" -c Release --no-restore -m:1 -nr:false -p:Version="$(python3 release.py version)"
dotnet run --project tests/FolderView.Rules/FolderView.Rules.csproj -c Release
dotnet run --project tests/FolderView.Browse/FolderView.Browse.csproj -c Release
mkdir -p dist
for dll in Jellyfin.Plugin.Dlna.dll Jellyfin.Plugin.Dlna.Model.dll Jellyfin.Plugin.Dlna.Playback.dll Rssdp.dll; do
    cp "src/Jellyfin.Plugin.Dlna/bin/Release/net10.0/$dll" dist/
done
(cd dist && sha256sum *.dll > SHA256SUMS)
python3 package.py
