# Lidarr 3.2.1.5196-ai.2 — Native Release-Type Search

Artist pages now have built-in search buttons for release types, so the userscript is no longer needed to trigger searches per section.

## What changed

- **Native release-type search buttons** - search buttons were added to artist-page release-type headers, including collapsed sections.
- **Scoped searches** - searches are scoped to monitored releases belonging to the current artist and section, including completed releases eligible for upgrades.
- **Robust search controls** - command-aware spinners, overlapping-search detection, duplicate-click guards and retryable errors; the userscript is no longer needed.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.2-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.2`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.

**Warning:** rollback across migrations can require a database restore.

## Notes

- Linux amd64 image, based on upstream Lidarr v3.2.1.5196 and the pinned LinuxServer nightly runtime. Assembly version remains 3.2.1.5196 for plugin compatibility.
- Preserve /config, media mappings, ports, network and database configuration when replacing the container.
- Historical releases can lack later fixes and should not be used as a casual downgrade path. Read the included installation instructions before enabling automatic operations.
- Known historical limitation: the strict missing-track safeguard and red/yellow AI error classification were added in ai.5.
- Known historical limitation: staged AI requests were added in ai.6; large prompts in this version can exceed the model context.
- Test counts describe each original build's recorded verification, not a fresh rerun during this repository reorganization. Linux container execution and third-party plugin behavior require runtime verification.
- Verification: 11 focused frontend tests passed. Backend behavior and its 35-test baseline were retained from ai.1.
- Provenance: original build date 2026-11-09T18:28:50.239Z. The Docker image and `lidarr-ai-3.2.1.5196-ai.2-build-source.tar.gz` are the original build artifacts; their bytes are checked against the original checksum records. GitHub's automatic source downloads contain the matching application snapshot plus the reorganized publication documentation. New publication commits/tags replace the former mixed repository history; original build metadata is retained for provenance. No application code was rebuilt or changed during this reorganization.