# Developing FolderView

[English](../README.md) · [Polski](../README.pl.md) · [Integration tests](../LAB-PL.md) · [Release guide](../RELEASE-PL.md)

## View contract

The root shows accessible library names. Use one physical path per library for a predictable tree. Multiple locations in a single library merge at that level. Below it, FolderView uses Jellyfin's indexed children and checks direct physical parent paths. Folder and file names below the library root come from paths. The optional extension filter applies only to video files. Hidden entries, NAS housekeeping directories, virtual categories and placeholders are filtered. Both ordinary Video objects and Movie/Episode objects are supported. Browse order is folders first, then full basename (ordinal case insensitive, ordinal tie break, then ID), before pagination. Clients may override ordering. Use zero-padded prefixes for numeric order.

Audio and photo browsing are separate opt-in features. FolderView does not scan disks, browse arbitrary shares or implement DLNA Search. Unindexed files, collapsed folders, grouped versions and virtual seasons cannot reliably reproduce disk layout. Jellyfin Web is unaffected. Paths use native .NET semantics. Linux is the initial target.

## Implementation and build

PhysicalFolderView handles the tree and checks reachable ancestors for explicit object IDs. FolderViewRules handles names, paths and order. ControlHandler serves Browse. DidlBuilder writes titles and resources. Device matching, playback and server transcoding remain upstream mechanisms. The plugin cannot force QSV or Direct Play. The server and client negotiate playback.

Build in an isolated Linux checkout with .NET 10 SDK, NuGet access, Bash, Python 3.10+ and coreutils. Run `bash build-folderview.sh` for locked plugin restore, Release build, rule tests and manual ZIP under artifacts/. Run `node --input-type=module --check < src/Jellyfin.Plugin.Dlna/Configuration/config.js` for JS syntax. CI builds artifacts without publishing. The main branch preserves upstream history through v14.

## Compatibility

Plugin GUID 72aab0ae-7dbf-444b-8af0-822a0e074e52. Assembly version 0.4.0.1. Upstream DLL filenames, config paths, page names, HTTP routes and SSDP services are shared. Do not co-install. See RELEASE-PL.md for the two planned release channels. Only use on a trusted LAN. Treat DLNA as unauthenticated access to the selected account's media.

## 0.4.0 beta.1

The settings panel uses English or Polish based on the document language with a local browser override. The example is a simulated DLNA title. Some TVs display the file extension anyway. The new filters affect which indexed items are listed. They do not replace account permissions. The plugin GUID and XML filename remain unchanged. Back up the entire previous plugin and configuration before switching.

To run UI tests install Python Playwright, install its Chromium headless shell or set CHROMIUM_PATH to an installed Chromium binary, then run `python3 tests/ui.py`. Tests use a mock Jellyfin API. For integration testing use the Polish guide. The banner is included as artwork. Display in Jellyfin's catalog requires a hosted repository entry.

## Release checklist

Keep the repository private until licensing, attribution, screenshots and release assets have been reviewed. Verify the source tag, locked build, hashes, unrestricted and restricted test accounts, a clean installation, upgrade and rollback. For an update channel, host the plugin ZIP alongside its complete matching source and notices, and publish the banner over HTTPS. Check the manifest against a test installation before sharing the URL. Do not copy deployment-specific profiles, logs, database files or API credentials into the repository.


## Media regression tests

Run `dotnet run --project tests/FolderView.Browse -c Release` on Linux. The test links the production view and configuration against an in-memory library. It checks browsing and direct ID resolution. The doubles do not emulate Jellyfin scanning, permissions outside this view, DIDL resources or hardware playback.

The build workflow runs `tests/ui.py` with Playwright and Chrome against a mock API. Before deployment, verify real DLNA Browse results and playback separately. Disabling photos leaves videos in mixed albums visible.
