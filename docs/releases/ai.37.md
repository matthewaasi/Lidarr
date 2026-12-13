# Lidarr 4.0.0.5292-ai.37

## Purple album status for in-progress downloads

- The album status label on artist pages now shows purple when a release for that album is in progress in the download queue — downloading, waiting to import, importing, or import blocked — alongside the existing green (all tracks satisfied), yellow (unmonitored) and red (not satisfied) states. Pending releases that have not yet reached the download client also count as in progress.
- The status updates live: artist pages already keep their queue data in sync over SignalR, so the label switches as soon as a grab is registered and again when the download completes or fails.
- Failed and terminal states (download failed, import failed, imported, ignored) do not show purple; the label falls back to the satisfied/unmonitored/not-satisfied colors.

## Implementation

- `AlbumRowConnector` derives a per-album `isDownloading` flag from `queue.details.items` (active states: downloading, importBlocked, importPending, importing, plus items with no tracked state yet).
- `AlbumRow` returns `kinds.PURPLE` from `getTrackCountKind` while `isDownloading` is set.
- `Label.css` gains the previously missing `.purple` kind style, using the existing `--purple` theme variable defined in both light and dark themes.

## Verification

- eslint and stylelint pass on the changed files; the full webpack frontend build compiles successfully.
- The change is frontend-only; the Docker image build, smoke test, SQLite upgrade test from ai.36, and backend test filters run in CI as part of the release workflow.