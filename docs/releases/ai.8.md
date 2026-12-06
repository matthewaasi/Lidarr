# Lidarr 3.2.1.5196-ai.8 — Queue AI Disposition and Refresh Settings

The queue now shows an AI Summary disposition column, and the scheduled refresh interval is configurable from 1 to 1440 minutes in Settings → Download Clients.

## What changed

- **Queue AI Summary column** - shows Approved, Not a match, Issues found or Not assessed.
- **Approved is an AI disposition only** - Review mode still requires manual import.
- **Configurable Queue Refresh Interval** - Settings → Download Clients → Queue Refresh Interval, configurable from 1–1440 minutes with a one-minute default.
- **Polling updated on save, no migration** - scheduled polling is updated when the interval is saved, without automatically retrying held AI decisions; no new database migration.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.8-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.8`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.

## Notes

- Linux amd64 image, based on upstream Lidarr v3.2.1.5196 and the pinned LinuxServer nightly runtime. Assembly version remains 3.2.1.5196 for plugin compatibility.
- Preserve /config, media mappings, ports, network and database configuration when replacing the container.
- This version includes migration 82 for Singles Review. Unique Singles starts off; disable the external plugin's cleanup actions before enabling the native feature.
- Rollback across migrations can require a database restore. Historical releases can lack later fixes and should not be used as a casual downgrade path.
- Read the included installation instructions before enabling automatic operations.
- Verification for this build: 13 focused backend tests passed; changed-file lint and the production frontend build passed. Backend analyzers were disabled for this build because of existing StyleCop issues.
- Test counts describe each original build's recorded verification, not a fresh rerun during this repository reorganization. Linux container execution and third-party plugin behavior require runtime verification.
- Original build date: 2026-11-09T23:30:16.103Z. The Docker image and `lidarr-ai-3.2.1.5196-ai.8-build-source.tar.gz` are the original build artifacts; their bytes are checked against the original checksum records. GitHub's automatic source downloads contain the matching application snapshot plus the reorganized publication documentation. New publication commits/tags replace the former mixed repository history; original build metadata is retained for provenance. No application code was rebuilt or changed during this reorganization.