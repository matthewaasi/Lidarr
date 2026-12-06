# Lidarr 3.2.1.5196-ai.28 — Single-Track Duration Mismatch Detection

Under **Library → Audit**, the **Track duration and version audit** now flags single-track files whose measured duration differs from their assigned catalog track, with findings showing how much shorter or longer the file is.

## What changed

- **Single-track duration mismatch detection** - the **Track duration and version audit** now flags any single-track file whose measured duration differs from its assigned catalog track by more than 10 seconds in either direction; findings show how much shorter or longer the file is.
- **Existing checks retained** - version labels, possible alternate mixes, and optional AcoustID evidence are still available.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.28-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.28`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.

## Notes

- Both the file's measured duration and the assigned catalog track's duration must be known for the mismatch check to apply.
- Run a new audit to discover the additional findings.