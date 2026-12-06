# Lidarr 3.2.1.5196-ai.21 — Retry Automatic Import from Unmapped Files

Unmapped Files now offers Retry Automatic Import, rerunning automatic matching against artists already in your library.

## What changed

- **Retry Automatic Import** - open **Unmapped Files** and select **Retry Automatic Import** to rerun automatic matching against artists already in your library.
- **Add missing option** - use **Add missing** when you also want Lidarr to discover artists.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.21-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.21`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.