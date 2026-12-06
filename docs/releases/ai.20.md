# Lidarr 3.2.1.5196-ai.20 — Separate Automatic and Manual Identification

Settings → Identification now separates automatic matching from Manual Import, so manual workflows can run without LM Studio while automatic downloads keep AI fallback. Existing installs default to Same as automatic.

## What changed

- **Separate identification settings** - automatic matching and Manual Import are now configured independently in Settings → Identification; existing installs default to Same as automatic.
- **Opt out of AI for Manual Import** - choose Original Lidarr for Manual Import to keep LM Studio out of both preview and Map Tracks while retaining AI fallback for automatic downloads.
- **Manual Import is request-safe** - opening Manual Import never sends a fresh LM Studio request; AI-capable preview methods may show saved decisions.
- **Map Tracks and Retry Matching follow their own methods** - Map Tracks uses the manual method and can call LM Studio when that method allows it; Retry Matching uses the automatic method.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.20-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.20`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.