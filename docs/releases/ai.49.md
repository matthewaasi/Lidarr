## Unmapped Files

- See every file without a linked track, including files that still have an album ID. Search by path, sort and browse 100 to 1,000 files per page.
- Refresh failures show an error and a retry button. The last successful page stays visible.
- Retry Selected works on the selected files. Clear the search to use Retry All across the entire library. Cancellation is checked during file validation, matching and before import.
- Bulk deletion asks for confirmation. The server checks for newly linked files before deleting. If a conflict occurs partway through, earlier deletions are not rolled back.

## Other fixes

- Corrected track state after single-file deletion and updated the Unraid examples.
- Expanded release tests for populated libraries, PostgreSQL migration SQL, queue restoration and release searches.

## Upgrade

Use `ghcr.io/matthewaasi/lidarr:4.0.0.5292-ai.49` or load the attached Linux amd64 image. Back up appdata and any external database first. Keep existing paths and settings. No new schema migration from ai.48.
