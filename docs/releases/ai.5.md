# Lidarr 3.2.1.5196-ai.5 — Complete-Release Protection and Queue Severity

New downloads missing expected tracks can no longer be imported automatically, and queue severity is now color-coded: definitive errors show red while review proposals and uncertainty stay yellow.

## What changed

- **Automatic import of incomplete downloads blocked** - new downloads missing expected tracks can no longer be imported automatically, including a one-file download identified as a two-track single; errors now show the missing counts and titles.
- **Matched library tracks count toward completeness** - matched existing library tracks can contribute to completeness while library-rescan behavior is preserved.
- **Red errors versus yellow review warnings** - definitive AI non-matches, inference failures and definite missing-track errors are marked red; review proposals and uncertainty remain yellow.
- **Manual Import kept safe for error rows** - Manual Import is preserved for error rows, automatic preselection of error proposals is prevented, and an extra true non-match can no longer be hidden by a complete album count.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.5-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.5`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.

## Notes

- Linux amd64 image, based on upstream Lidarr v3.2.1.5196 and the pinned LinuxServer nightly runtime. Assembly version remains 3.2.1.5196 for plugin compatibility.
- Preserve /config, media mappings, ports, network and database configuration when replacing the container.
- Rollback across migrations can require a database restore. Historical releases can lack later fixes and should not be used as a casual downgrade path.
- Known historical limitation: staged AI requests were added in ai.6; large prompts in this version can exceed the model context.
- Read the included installation instructions before enabling automatic operations.
- Verification for this build: 75 backend and 19 frontend tests passed.
- Test counts describe each original build's recorded verification, not a fresh rerun during this repository reorganization. Linux container execution and third-party plugin behavior require runtime verification.
- Original build date: 2026-11-09T19:44:49.992Z. The Docker image and `lidarr-ai-3.2.1.5196-ai.5-build-source.tar.gz` are the original build artifacts; their bytes are checked against the original checksum records. GitHub's automatic source downloads contain the matching application snapshot plus the reorganized publication documentation. New publication commits/tags replace the former mixed repository history; original build metadata is retained for provenance. No application code was rebuilt or changed during this reorganization.