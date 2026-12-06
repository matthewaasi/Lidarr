# Lidarr 3.2.1.5196-ai.11 — Library Audit and Faster Library Pages

A new read-only Library → Audit page reviews version-label and duration mismatches, optional fingerprint evidence, and exact duplicate files without ever changing music. Library and artist pages also get indexed lookups, lightweight artist summaries, and cached sorting for faster browsing.

## What changed

- **New Library → Audit page** - read-only review of version-label and duration mismatches, optional fingerprint evidence, and exact duplicate files; the audit does not delete, retag, remap, change monitoring or download music.
- **Exact duplicate checks** - group by file size and compare complete SHA-256 file hashes; optional deep checks use fpcalc/AcoustID rather than uploading music files.
- **Persistent audit workflow** - persistent findings, paginated filters, evidence-aware ignore/restore actions, and partial-scan handling.
- **Migration 83** - added main-database migration 83 for persistent audit findings.
- **Faster library pages** - indexed album/statistics lookups, lightweight artist summaries for the web UI (full API responses preserved by default), and album statistics scoped to the requested artist; memoized library selectors, cached navigation sorting, and displayed artist albums before track-file loading finishes are preserved.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.11-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.11`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.

## Notes

- Library Audit reports evidence without changing music or monitoring. This version includes migration 82 for Singles Review; Unique Singles starts off, and the external plugin's cleanup actions should be disabled before enabling the native feature.
- Read the included installation instructions before enabling automatic operations.
- Linux amd64 image, based on upstream Lidarr v3.2.1.5196 and the pinned LinuxServer nightly runtime; the assembly version remains 3.2.1.5196 for plugin compatibility. Preserve /config, media mappings, ports, network and database configuration when replacing the container.
- Back up appdata and any external PostgreSQL databases before upgrading; rollback across migrations can require a database restore. Historical releases can lack later fixes and should not be used as a casual downgrade path.
- Local benchmarks for the library-page changes are not a measured production speedup.
- Verification: 129 tests passed — 84 core, 6 API and 39 frontend. Analyzers, clean production frontend build, isolated startup/migration/API checks and Docker archive validation passed. Test counts describe each original build's recorded verification, not a fresh rerun during this repository reorganization; Linux container execution and third-party plugin behavior require runtime verification.
- Provenance: original build date 2026-11-10T19:36:54.269823Z. The Docker image and `lidarr-ai-3.2.1.5196-ai.11-build-source.tar.gz` are the original build artifacts, checked byte-for-byte against the original checksum records. GitHub's automatic source downloads contain the matching application snapshot plus the reorganized publication documentation; new publication commits/tags replace the former mixed repository history, with original build metadata retained for provenance. No application code was rebuilt or changed during this reorganization.