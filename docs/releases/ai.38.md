# Lidarr 4.0.0.5292-ai.38

## Automatic imports use the grabbed album

- Completed downloads now import into the album the download was grabbed for. Previously the import pipeline discarded the grab's album context and re-derived a candidate from the file's own tags, so a single-track grab could be matched to a different album that merely contains the same track (for example, a "Duality" single being folded into the full "Horizons" album and recorded as an incomplete import).
- When a grab maps to exactly one album, that album's releases become the identification candidates; multi-album and album-less grabs keep the existing tag-based matching. The same context is passed when scanning a download folder for a known download.

## Implementation

- `IDownloadedTracksImportService.ProcessPath` accepts an optional `Album` that `DownloadedTracksImportService` forwards into `IdentificationOverrides` for both folder and single-file imports.
- `CompletedDownloadService.Import` and `DownloadedAlbumsCommandService` pass the grabbed album, from `TrackedDownload.RemoteAlbum`, whenever the download maps to exactly one album.

## Verification

- Unit tests cover the grabbed-album override in `DownloadedTracksImportServiceFixture`, `CompletedDownloadServiceTests.ImportFixture` and `DownloadedAlbumsCommandServiceFixture`; the Docker image build, smoke test and SQLite upgrade test from ai.37 run in CI.