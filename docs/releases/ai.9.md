# Lidarr 3.2.1.5196-ai.9 — Manual Track-Picker Recovery

Manual track selection now works even when matching has not assigned a release, fixing the "No tracks were found for the selected album" error. The picker falls back to the album's monitored release and carries the selected track's release ID through to import.

## What changed

- **Manual picker error fixed** - "No tracks were found for the selected album" no longer appears when matching has not assigned a release; manual track selection works when no release was identified.
- **Monitored-release fallback** - missing or zero release IDs now use the album's monitored release for track selection, and selecting a track carries its release ID into the final import payload.
- **Existing behavior preserved** - exact track lists for valid identified releases are unchanged, and actual album track metadata is still required.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.9-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.9`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.

## Notes

- No new database migration in this release. This version includes migration 82 for Singles Review; Unique Singles starts off, and the external plugin's cleanup actions should be disabled before enabling the native feature.
- Read the included installation instructions before enabling automatic operations.
- Linux amd64 image, based on upstream Lidarr v3.2.1.5196 and the pinned LinuxServer nightly runtime; the assembly version remains 3.2.1.5196 for plugin compatibility. Preserve /config, media mappings, ports, network and database configuration when replacing the container.
- Back up appdata and any external PostgreSQL databases before upgrading; rollback across migrations can require a database restore. Historical releases can lack later fixes and should not be used as a casual downgrade path.
- Verification: 32 frontend tests passed, including six manual-import regressions; changed-file lint and the production build passed. Backend analyzers remained disabled for this build. Test counts describe each original build's recorded verification, not a fresh rerun during this repository reorganization; Linux container execution and third-party plugin behavior require runtime verification.
- Provenance: original build date 2026-11-10T14:02:50.125Z. The Docker image and `lidarr-ai-3.2.1.5196-ai.9-build-source.tar.gz` are the original build artifacts, checked byte-for-byte against the original checksum records. GitHub's automatic source downloads contain the matching application snapshot plus the reorganized publication documentation; new publication commits/tags replace the former mixed repository history, with original build metadata retained for provenance. No application code was rebuilt or changed during this reorganization.