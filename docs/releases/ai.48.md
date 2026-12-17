# Lidarr 4.0.0.5292-ai.48

## Unmapped Files

- Fixed a shared lock that could make one slow database lookup hold up unrelated file lookups.
- The page runs one list request at a time. It combines bursts of track-file updates into one refresh and cancels pending requests when you leave the page.

## Package

Linux amd64 Docker image based on Lidarr 4.0.0.5292. The release workflow runs the new regression tests, smoke-tests the Unmapped Files endpoint, and tests an SQLite upgrade from ai.47.
