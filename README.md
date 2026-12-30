![DLNA FolderView](branding/banner.png)

# DLNA FolderView · 0.3.0 beta

An independent fork of Jellyfin DLNA v14 for Jellyfin Server 12.4.0. Browse indexed videos by physical folder and filename on a DLNA television. Keep the existing playback pipeline, thumbnails and device profiles. This is a manual-install test build. Install only one DLNA implementation per server. See [Polish lab guide](LAB-PL.md), [credits](NOTICE.md) and [GPLv3](LICENSE).

## View contract

The root shows accessible library names. Use one physical path per library for a predictable tree. Multiple locations in a single library merge at that level. Below it, FolderView uses Jellyfin's indexed children and checks direct physical parent paths. Folder names and video titles come from paths. Files keep extensions by default. Hidden entries, NAS housekeeping directories, virtual categories and placeholders are filtered. Both ordinary Video objects and Movie/Episode objects are supported. Browse order is folders first, then full basename (ordinal case insensitive, ordinal tie break, then ID), before pagination. Clients may override ordering. Use zero-padded prefixes for numeric order.

No disk scanner, arbitrary shares, standalone music/photo browsing or DLNA Search. Unindexed files, collapsed folders, grouped versions and virtual seasons cannot reliably reproduce disk layout. Jellyfin Web is unaffected. Paths use native .NET semantics. Linux is the initial target.

## Implementation and build

PhysicalFolderView handles the tree and checks reachable ancestors for explicit object IDs. FolderViewRules handles names, paths and order. ControlHandler serves Browse; DidlBuilder writes titles and resources. Device matching, playback and server transcoding remain upstream mechanisms. The plugin cannot force QSV or Direct Play. The server and client negotiate playback.

Build in an isolated Linux checkout with .NET 10 SDK, NuGet access, Bash, Python 3 and coreutils. Run `bash build-folderview.sh` for locked plugin restore, Release build, rule tests and manual ZIP under artifacts/. Run `node --input-type=module --check < src/Jellyfin.Plugin.Dlna/Configuration/config.js` for JS syntax. CI builds artifacts without publishing. To retain history, apply the included patch to a clean checkout of the exact upstream commit in NOTICE.md using git apply --index. Review the workflow replacements before pushing to a new repository.

## Compatibility

Plugin GUID 72aab0ae-7dbf-444b-8af0-822a0e074e52. Assembly version 0.3.0.0. Upstream DLL filenames, config paths, page names, HTTP routes and SSDP services are shared. Do not co-install. No update feed is provided. Only use on a trusted LAN. Treat DLNA as unauthenticated access to the selected account's media.

## 0.3.0 beta

The settings panel uses English or Polish based on the document language with a local browser override. The example is a simulated DLNA title. Some TVs display the file extension anyway. No playback, device profile or hierarchy changes since 0.2.0. The plugin GUID and XML filename remain unchanged. Back up the entire previous plugin and configuration before switching.

To run UI tests install Python Playwright, install its Chromium headless shell or set CHROMIUM_PATH to an installed Chromium binary, then run `python3 tests/ui.py`. Tests use a mock Jellyfin API. For integration testing use the Polish guide. The banner is included as artwork. Display in Jellyfin's catalog requires a hosted repository entry.

## Release checklist

Keep the repository private until licensing, attribution, screenshots and release assets have been reviewed. Verify the source tag, locked build, hashes, unrestricted and restricted test accounts, a clean installation, upgrade and rollback. For an update channel, host the plugin ZIP alongside its complete matching source and notices, and publish the banner over HTTPS. Check the manifest against a test installation before sharing the URL. Do not copy deployment-specific profiles, logs, database files or API credentials into the repository.
