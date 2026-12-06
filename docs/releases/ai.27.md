# Lidarr 3.2.1.5196-ai.27 — Native Organize & Rename Layout for Bulk Reviews

Bulk **Preview Rename** now uses Lidarr's native **Organize & Rename** layout, so changes can be reviewed grouped by artist with per-file control before committing.

## What changed

- **Native Organize & Rename layout for bulk reviews** - bulk **Preview Rename** now shows the naming pattern, separate old and new path lines, and file checkboxes.
- **Selective bulk execution** - changes are grouped by artist, and any files can be unchecked to skip them before clicking **Organize**.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.27-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.27`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.