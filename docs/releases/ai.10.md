# Lidarr 3.2.1.5196-ai.10 — Native-First Identification with AI Fallback

A new identification engine tries Lidarr's native matching first and only calls LM Studio when identification fails, so successful releases — including new-download completeness — no longer require any AI request.

## What changed

- **Selectable native-first/AI-fallback engine** - added a Lidarr-first, LM Studio-fallback engine option; existing engine selections are preserved until changed in Settings.
- **Native matching runs first** - native matching and allowed fingerprinting run first; successful identification and new-download completeness require no AI request.
- **AI fallback on failure** - a failed identification's whole release is sent to LM Studio under its existing confidence and Review/Automatic settings.
- **Guarded fallback scope** - quality, duplicate and path/import failures never trigger AI fallback, and an AI error never restores a weak native result.
- **Manual preview stays native** - Manual preview tries native matching and reuses saved AI results without calling the model; explicit mapping and Retry Matching perform fresh hybrid identification.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.10-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.10`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.

## Notes

- No new migration in this release. This version includes migration 82 for Singles Review; Unique Singles starts off, and the external plugin's cleanup actions should be disabled before enabling the native feature.
- Read the included installation instructions before enabling automatic operations.
- Linux amd64 image, based on upstream Lidarr v3.2.1.5196 and the pinned LinuxServer nightly runtime; the assembly version remains 3.2.1.5196 for plugin compatibility. Preserve /config, media mappings, ports, network and database configuration when replacing the container.
- Back up appdata and any external PostgreSQL databases before upgrading; rollback across migrations can require a database restore. Historical releases can lack later fixes and should not be used as a casual downgrade path.
- Verification: 87 backend and 33 frontend tests passed. Production frontend and Linux publishing passed; backend analyzers were disabled for this build. Test counts describe each original build's recorded verification, not a fresh rerun during this repository reorganization; Linux container execution and third-party plugin behavior require runtime verification.
- Provenance: original build date 2026-11-10T14:55:35.137Z. The Docker image and `lidarr-ai-3.2.1.5196-ai.10-build-source.tar.gz` are the original build artifacts, checked byte-for-byte against the original checksum records. GitHub's automatic source downloads contain the matching application snapshot plus the reorganized publication documentation; new publication commits/tags replace the former mixed repository history, with original build metadata retained for provenance. No application code was rebuilt or changed during this reorganization.