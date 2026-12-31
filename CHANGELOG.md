# FolderView changelog

[Device reports](docs/devices.md) · [Upstream credits](NOTICE.md)

## Experimental · 0.4.0 beta.1 (0.4.0.1)

- Add separate switches for indexed tracks and photos. Both default to off.
- Preserve file extensions for audio and photos.
- Keep videos visible in mixed albums when photo browsing is off. Restrict library access through the DLNA account.
- Add 31 browsing checks and run desktop and mobile settings tests in CI.
- Record [Samsung playback and server checks](docs/devices.md) with a custom device profile.

## Unreleased · 0.3.0 beta.2 (0.3.0.2)

- Include a dedicated 16:9 card and its imagePath in manual packages. Validate both during packaging.
- Match account and discovery controls to the settings header.

## 0.3.0 beta.1 (0.3.0.1) · Local test build

- Added English and Polish settings, a simulated title preview and save validation.
- Prepared separate beta and stable catalog workflows.
- Added bilingual installation instructions, rollback steps and a device report template.

## 0.2.0 beta (0.2.0.0) · Local test build

- Introduced the independent FolderView plugin identity and optional extension hiding.
- Restricted browsing to a valid, enabled, non-admin account. Device profile selection takes precedence.
- Retained shared DLNA routes and configuration paths. Remove the older plugin before installing this one.

## 0.1.0 · Local prototype

- Adapted Jellyfin DLNA v14 to browse indexed video folders with filenames and folder-first ordering.
- Preserved the upstream playback pipeline and device profiles.
- Used the original plugin identity. This build is outside the independent update channels.
