# Lidarr 3.2.1.5196-ai.22 — Selected-File Automatic Import Retry

Retry Automatic Import in Unmapped Files can now be limited to specific checked files instead of all unmapped files.

## What changed

- **Selected-file retry** - in **Unmapped Files**, check one or more rows and click **Retry Automatic Import** to retry those files.
- **Retry all unchanged** - leave all rows unchecked to retry all unmapped files.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.22-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.22`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.