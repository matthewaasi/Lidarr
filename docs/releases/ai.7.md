# Lidarr 3.2.1.5196-ai.7 — Matching Settings and Native Unique Singles

The identification engine is now selectable in Settings, and optional native Unique Singles cleanup ships off by default with a dedicated Singles Review page and automatic re-monitoring when coverage disappears.

## What changed

- **Settings → Identification** - choose Original Lidarr or LM Studio engines, with configurable native album/track scores (80%/60% defaults) and saved LM Studio settings.
- **Native matching works without LM Studio** - native matching and fingerprint retry run without LM Studio requests; changing engines alone does not retry held downloads. The explicit queue action is renamed to Retry Matching.
- **Optional native Unique Singles cleanup** - off by default, based on the gergc fork with MIT attribution; every single track must have downloaded monitored album/EP coverage.
- **Matching safeguards** - recording-ID and optional title/duration matching, exclusive-track protection, version-conflict review, file ownership checks and normal recycle-bin deletion.
- **Activity → Singles Review** - per-track evidence, confirmation, approve/keep/recheck actions, stale-evidence protection and persistent monitoring ownership.
- **Automatic re-monitoring and migration 82** - coverage disappearing triggers automatic re-monitoring while preserving alternative coverage and manual choices; main-database migration 82 is added.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.7-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.7`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.

**Warning:** this release includes main-database migration 82 (Singles Review); rollback across migrations can require a database restore.

## Notes

- Linux amd64 image, based on upstream Lidarr v3.2.1.5196 and the pinned LinuxServer nightly runtime. Assembly version remains 3.2.1.5196 for plugin compatibility.
- Preserve /config, media mappings, ports, network and database configuration when replacing the container.
- Unique Singles starts off; disable the external plugin's cleanup actions before enabling the native feature.
- Historical releases can lack later fixes and should not be used as a casual downgrade path.
- Read the included installation instructions before enabling automatic operations.
- Verification for this build: 121 backend and 26 frontend tests passed; isolated API/startup checks and PostgreSQL SQL-generation checks passed.
- Test counts describe each original build's recorded verification, not a fresh rerun during this repository reorganization. Linux container execution and third-party plugin behavior require runtime verification.
- Original build date: 2026-11-09T22:41:52.572Z. The Docker image and `lidarr-ai-3.2.1.5196-ai.7-build-source.tar.gz` are the original build artifacts; their bytes are checked against the original checksum records. GitHub's automatic source downloads contain the matching application snapshot plus the reorganized publication documentation. New publication commits/tags replace the former mixed repository history; original build metadata is retained for provenance. No application code was rebuilt or changed during this reorganization.