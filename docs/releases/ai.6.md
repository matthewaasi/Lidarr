# Lidarr 3.2.1.5196-ai.6 — Staged AI Matching

Large AI matching requests are now split into bounded stages that are compared and combined into one decision, so context-limit and truncation failures can no longer produce partial matches.

## What changed

- **Bounded, staged AI requests** - large candidate sets, file batches and long track lists are split into bounded requests, then proposals are compared before a combined decision is applied.
- **No partial results from failed stages** - global identifiers are preserved and duplicate assignments across stages are rejected; a later-stage failure cannot apply a partial success.
- **Adaptive subdivision** - recognized context-limit errors trigger adaptive subdivision, and truncated output triggers smaller file batches.
- **Configurable defaults and logging** - configurable defaults of eight files and an 18,000-character request target, short-reason instructions, stage logging and bounded request/depth limits.
- **Confidence capped by stage evidence** - uncertain candidate branches stay in review and final confidence is capped by supporting stage evidence; character limits are not exact token guarantees.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.6-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.6`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.

## Notes

- Linux amd64 image, based on upstream Lidarr v3.2.1.5196 and the pinned LinuxServer nightly runtime. Assembly version remains 3.2.1.5196 for plugin compatibility.
- Preserve /config, media mappings, ports, network and database configuration when replacing the container.
- Rollback across migrations can require a database restore. Historical releases can lack later fixes and should not be used as a casual downgrade path.
- Read the included installation instructions before enabling automatic operations.
- Verification for this build: 86 backend and 19 frontend tests passed.
- Test counts describe each original build's recorded verification, not a fresh rerun during this repository reorganization. Linux container execution and third-party plugin behavior require runtime verification.
- Original build date: 2026-11-09T20:49:07.371Z. The Docker image and `lidarr-ai-3.2.1.5196-ai.6-build-source.tar.gz` are the original build artifacts; their bytes are checked against the original checksum records. GitHub's automatic source downloads contain the matching application snapshot plus the reorganized publication documentation. New publication commits/tags replace the former mixed repository history; original build metadata is retained for provenance. No application code was rebuilt or changed during this reorganization.