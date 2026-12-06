# Lidarr 3.2.1.5196-ai.3 — Saved AI Previews and Explicit Retry

Manual Import now opens with saved AI proposals instead of firing a new inference request, and Queue Refresh explicitly retries completed held downloads in this release only.

## What changed

- **Saved AI previews on open** - opening Manual Import now reads saved AI proposals without making an inference request; explicit Map Tracks still requests fresh identification.
- **Persistent preview caching** - atomic persistent preview caching with file size/mtime and metadata validation; automatic imports do not reuse preview decisions.
- **Queue Refresh retries held downloads (this release only)** - Queue Refresh explicitly retries completed held downloads; this temporary control behavior is replaced by a dedicated button in ai.4.
- **Safer retry scoping** - scheduled polling no longer forces retries of held identifications, and imported, ignored, failed-download and active-import items are excluded.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.3-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.3`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.

**Warning:** rollback across migrations can require a database restore.

## Notes

- Linux amd64 image, based on upstream Lidarr v3.2.1.5196 and the pinned LinuxServer nightly runtime. Assembly version remains 3.2.1.5196 for plugin compatibility.
- Preserve /config, media mappings, ports, network and database configuration when replacing the container.
- Historical releases can lack later fixes and should not be used as a casual downgrade path. Read the included installation instructions before enabling automatic operations.
- Known historical limitation: the strict missing-track safeguard and red/yellow AI error classification were added in ai.5.
- Known historical limitation: staged AI requests were added in ai.6; large prompts in this version can exceed the model context.
- Queue Refresh retries matching in ai.3. Later releases separate that operation from list refresh.
- Test counts describe each original build's recorded verification, not a fresh rerun during this repository reorganization. Linux container execution and third-party plugin behavior require runtime verification.
- Verification: 52 backend and 12 frontend tests passed.
- Provenance: original build date 2026-11-09T19:15:27.353Z. The Docker image and `lidarr-ai-3.2.1.5196-ai.3-build-source.tar.gz` are the original build artifacts; their bytes are checked against the original checksum records. GitHub's automatic source downloads contain the matching application snapshot plus the reorganized publication documentation. New publication commits/tags replace the former mixed repository history; original build metadata is retained for provenance. No application code was rebuilt or changed during this reorganization.