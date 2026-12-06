# Lidarr 3.2.1.5196-ai.23 — Retry Automatic Import Progress and Skip Logging

Retry Automatic Import now reports progress and logs why individual files were skipped, making retry runs easier to follow and troubleshoot.

## What changed

- **Progress reporting** - **Retry Automatic Import** processes the checked rows, or all currently unmapped files when no rows are checked; task progress reports how many files imported.
- **Skip/reject logging** - debug logs record why individual files were skipped or rejected.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.23-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.23`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.