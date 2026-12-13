# Lidarr 4.0.0.5292-ai.39

## Manual import trusts the grabbed album

- Opening Manual Import on a tracked download now suggests the album the download was grabbed for instead of re-deriving a suggestion from the file's own tags. Previously ai.38 applied that trust only to automatic import, so a single-track grab (for example, a standalone single) could still be offered as part of a larger album that merely contains the same track when Manual Import was opened from the download folder.
- When a tracked download maps to exactly one album, that album and artist become the identification overrides for the Manual Import preview, for both folder and single-file paths. Multi-album grabs, album-less grabs and untracked folders keep the existing tag-based matching, and the matchers can still flag the file for review if it does not genuinely belong to the grabbed album.

## Implementation

- `ManualImportService.GetMediaFiles` and `ManualImportService.ProcessFolder` pass grabbed-album overrides, built by a shared `BuildDownloadOverrides` helper from `TrackedDownload.RemoteAlbum`, into `IMakeImportDecision.GetImportDecisions`.
- `ManualImportService.UpdateItems` is unchanged: an explicit album, release or track selection in the dialog still takes precedence.

## Verification

- New `ManualImportGrabbedAlbumFixture` unit tests cover the tracked-folder preview, the tracked-file preview and the multi-album fallback to tag matching; existing manual-import, downloaded-albums and completed-download fixtures continue to pass. The Docker image build, smoke test and SQLite upgrade test from ai.38 run in CI.