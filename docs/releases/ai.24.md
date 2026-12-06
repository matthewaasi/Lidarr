# Lidarr 3.2.1.5196-ai.24 — Restore fpcalc Execute Permission

The bundled `fpcalc` tool has its execute permission restored so Lidarr can calculate audio fingerprints again; this build also carries the Unmapped Files retry changes from ai.23.

## What changed

- **fpcalc execute permission restored** - Lidarr can again run the bundled `fpcalc` tool to calculate audio fingerprints.
- **Includes ai.23 changes** - contains the Unmapped Files retry changes from ai.23.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.24-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.24`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.