# Contributing to FolderView

[Device reports](docs/devices.md) · [Build and test](docs/development.md) · [Testy integracyjne po polsku](LAB-PL.md)

English and Polish reports are welcome. Zgłoszenia po polsku są mile widziane.

## Report a device

Use the [device template](.github/ISSUE_TEMPLATE/device.md) for both successes and failures. Include a minimal example with fictional filenames. Distinguish what the TV displays from what the server returns. Mark unknown playback modes as unknown.

Remove account IDs, tokens, private URLs and real paths. Avoid uploading full logs, device profiles or databases. Keep sensitive security details out of public issues.

## Propose a change

1. Start a branch from main. Keep the change focused and explain the user-visible effect.
2. For browsing changes, test names, ordering, pagination and access to a previously visible object after permission removal.
3. Run the relevant [checks](docs/development.md) in an isolated checkout. For UI changes, test both languages. List checks you could not run.
4. Include expected and actual results in the pull request. Preserve upstream notices and update the changelog for user-facing changes.

A test on a specific TV is useful even if you do not write code.
