![DLNA FolderView](branding/banner.png)

[Polski](README.pl.md) · [Install and roll back](#manual-installation) · [Build and test](docs/development.md)
[Device reports](docs/devices.md) · [Changelog](CHANGELOG.md) · [Contributing](CONTRIBUTING.md)


# DLNA FolderView

Browse videos on your TV using the folders and filenames you already maintain on your NAS or local drive. Open the Jellyfin source in the TV's DLNA browser. No Jellyfin app is required.

**0.4.0 beta.1** · Jellyfin Server 12.4.0 · Linux · Manual installation

## What appears on the TV

Suppose your Movies library points to a single folder. Open **Movies** to see a list like this one.

| Entry | What opens |
| --- | --- |
| 📁 Family | Your home videos |
| 📁 Trilogy | Files in your chosen order, such as `001.Arrival.mkv`, `002.Return.mkv` |
| 🎬 Coast.2025.mp4 | The video |
| 🎬 Night.Train.2024.mkv | The video |

Folders come first, even when a video comes earlier alphabetically. No extra menus for genres or collections. Use prefixes like `001`, `002`, `010` for custom sequences. The icons above are illustrative. Your TV controls the final display and may re-sort entries.

- **Hierarchy** — The first level lists accessible Jellyfin libraries. Use one location per library to avoid merging roots. FolderView follows indexed folders, movies, episodes and ordinary videos. It cannot recover missing files or folders collapsed by the scanner.
- **Titles** — Filenames keep their extensions by default. You can hide the last extension in the DLNA title. Some TVs still show it.
- **Playback** — Jellyfin handles thumbnails, device profiles, Direct Play and transcoding. Quick Sync depends on your server settings and the playback request. FolderView leaves Jellyfin Web unchanged.

Experimental audio and photos are off by default. Enable each separately after restricting the DLNA account to the intended libraries. Use indexed tracks and photos. Artwork is not a standalone photo. Video extension settings only affect videos. DLNA Search is unsupported.

## Manual installation

> **Use a trusted LAN.** DLNA clients can browse without signing in. Create an enabled, non-admin user with access only to the libraries you want to share.

1. [Build the ZIP](docs/development.md) or download the **folderview-manual** artifact from a successful **Build and verify** run for this version. Open the artifact to find the plugin ZIP.
2. Stop Jellyfin. Back up the entire existing DLNA plugin, `plugins/configurations/Jellyfin.Plugin.Dlna.xml` and `plugins/configurations/dlna/` if present.
3. Move every old plugin folder containing `Jellyfin.Plugin.Dlna.dll` **outside** the plugins tree. Leave the live configuration in place. The original plugin and this fork share routes and assembly names. Run only one.
4. Extract the plugin ZIP into `plugins/DLNA FolderView_0.4.0.1/`. The four DLLs and `meta.json` belong directly inside. Match the ownership of the other plugins. Run `sha256sum -c SHA256SUMS` there before startup. Stop if verification fails.
5. Start Jellyfin. Open **DLNA FolderView → Settings**, choose the account under **Default User** and save. Reopen the source on the TV. Check folders, sound and playback.

**Empty list?** Check the library scan and user permissions. A device profile's UserId overrides the default account. Missing, disabled or admin accounts produce an empty listing.

**Rollback** — Stop Jellyfin, move FolderView outside the plugins tree, restore the previous plugin and configuration from backup, then restart Jellyfin. Verify the previous version in the log.

## Compatibility and support

The earlier 0.2.0 build played movies and episodes on a Samsung UE65RU7102K with a custom profile. That profile is specific to the test setup. The 0.4.0 beta.1 settings page adds experimental audio and photo controls. The preview simulates a title, so check the result on your device.

When reporting a problem, include the TV model, server and plugin versions, a fictional folder example and the actual result. Remove personal data and credentials.

Independent fork of [Jellyfin DLNA v14](https://github.com/jellyfin/jellyfin-plugin-dlna/tree/v14). [GPLv3](LICENSE) · [Attribution](NOTICE.md) · [Rssdp notices](src/Rssdp/LICENSE)
