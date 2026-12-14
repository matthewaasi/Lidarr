# Lidarr 4.0.0.5292-ai.40

## Cancellable long-running tasks

- Retagging an artist or selected files can now be cancelled while it is running, from the command indicator in the UI or via `DELETE /api/v1/command/{id}`. Previously the retag commands ran with cancellation disabled, so a library-wide retag could only be interrupted by restarting the container — which risked leaving the one file being written at kill time half-tagged.
- Rescan folders, artist refresh (single and bulk), the Unique Singles scan, import list sync and RSS sync are now cancellable as well. Each stops at a safe boundary — between folders, artists, list items or download decisions — so cancelling never abandons work half-done. RSS sync needed no new checks because its decision processing already honored the command token once the command opted in.

## Implementation

- `RetagArtistCommand`, `RetagFilesCommand`, `RescanFoldersCommand`, `RefreshArtistCommand`, `BulkRefreshArtistCommand`, `ScanUniqueSinglesCommand`, `ImportListSyncCommand` and `RssSyncCommand` override `SupportsCancellation`, which makes `canCancel` true while running and lets the queue manager request cancellation.
- `AudioTagService`, `DiskScanService`, `RefreshArtistService`, `UniqueSinglesService` and `ImportListSyncService` check the token only between work items; `IDiskScanService.Scan` gained an optional cancellation parameter defaulted for existing callers.

## Verification

- A new `AudioTagServiceFixture` test cancels a retag after the first file and asserts the next file is never touched; the fixture's 63 tests pass. The full core test suite passes apart from pre-existing database/pagination/config fixture failures unrelated to this change. The Docker image build, smoke test, SQLite upgrade test from ai.39 and the CI test filters (including `AudioTagServiceFixture`) run in the release workflow.