# DLNA FolderView 0.4.0 beta.1

Independent modification of [Jellyfin DLNA v14](https://github.com/jellyfin/jellyfin-plugin-dlna/tree/21cd9fcee1b9bc017e766de4d10111a9deb71d5d) by the Jellyfin project and contributors. No affiliation or endorsement. Upstream copyright notices retained. GPL v3 (see LICENSE). The bundled Rssdp component carries inherited credits and the MIT permission notice for the original RSSDP code. See src/Rssdp/LICENSE in the source or LICENSE-Rssdp.txt in the plugin ZIP.

Modified by FolderView contributors on 2026-12-30 and 2026-12-31. Changes include ContentDirectory browsing, DIDL titles, access checks, plugin identity, configuration, server dependencies, packaging and tests. Keep the matching source archive, build scripts and notices available with each binary release. No warranty.

## Source and attribution

This modified plugin is distributed under the GNU General Public License version 3. See LICENSE. The original RSSDP notice does not relicense later contributions. The device profiles and translations derive from the upstream plugin. FolderView contributors replaced the device and person icons on 2026-12-31. Their SVG sources are in branding under the same GPLv3 terms. Jellyfin is referenced for compatibility. FolderView is independent of the Jellyfin project.

Obtain the matching source ZIP alongside the plugin ZIP from the same build artifact or release. From the extracted source directory, run `bash build-folderview.sh` with the prerequisites in docs/development.md. The server and NuGet dependencies are not included as separate binaries in the plugin ZIP.
