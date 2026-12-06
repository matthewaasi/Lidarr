# Lidarr 3.2.1.5196-ai.4 — Dedicated AI Retry and Quieter Provider Warnings

A dedicated Retry AI button now handles matching retries separately from list refresh, and unavailable-provider warnings are suppressed to one actionable message per entry/settings type per process.

## What changed

- **Dedicated Retry AI button** - Retry AI sits beside Queue Refresh with independent command progress and duplicate-submission guards.
- **Refresh restored to list duties** - Refresh again does only polling and list updates, without requesting identification or starting an import-processing worker.
- **Manual Import stays saved-result-only** - Manual Import remains saved-result-only on opening; explicit mapping still performs identification.
- **Quieter provider warnings** - reduced unavailable-provider warnings, including DeemixSettings, to one actionable message per entry/settings type per process while retaining configuration and credentials.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.4-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.4`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.

**Warning:** rollback across migrations can require a database restore.

## Notes

- Linux amd64 image, based on upstream Lidarr v3.2.1.5196 and the pinned LinuxServer nightly runtime. Assembly version remains 3.2.1.5196 for plugin compatibility.
- Preserve /config, media mappings, ports, network and database configuration when replacing the container.
- Historical releases can lack later fixes and should not be used as a casual downgrade path. Read the included installation instructions before enabling automatic operations.
- Known historical limitation: the strict missing-track safeguard and red/yellow AI error classification were added in ai.5.
- Known historical limitation: staged AI requests were added in ai.6; large prompts in this version can exceed the model context.
- Test counts describe each original build's recorded verification, not a fresh rerun during this repository reorganization. Linux container execution and third-party plugin behavior require runtime verification.
- Verification: 57 backend and 15 frontend tests passed.
- Provenance: original build date 2026-11-09T19:28:58.670Z. The Docker image and `lidarr-ai-3.2.1.5196-ai.4-build-source.tar.gz` are the original build artifacts; their bytes are checked against the original checksum records. GitHub's automatic source downloads contain the matching application snapshot plus the reorganized publication documentation. New publication commits/tags replace the former mixed repository history; original build metadata is retained for provenance. No application code was rebuilt or changed during this reorganization.