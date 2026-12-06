# Lidarr 3.2.1.5196-ai.1 — AI-Assisted Music Identification

This fork adds album-aware music identification via LM Studio, matching albums and tracks using filenames, tags, durations, MusicBrainz identifiers, fingerprint candidates and release track lists, with Review and Automatic modes.

## What changed

- **Album-aware LM Studio matching** - identification now considers filenames, tags, durations, MusicBrainz identifiers, fingerprint candidates and release track lists when matching albums and tracks.
- **Strict, fail-closed response handling** - structured JSON responses, supplied-ID validation and confidence checks, with fail-closed handling of invalid responses, refusals, timeouts and network errors.
- **Review and Automatic modes with auditing** - manual approval support, configurable model/server/request settings, and rotating AI decision audit logs.
- **Linux amd64 Docker build and Unraid assets** - added the Linux amd64 Docker build and Unraid installation assets while retaining the LinuxServer runtime and existing plugin interfaces.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.1-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.1`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.

**Warning:** rollback across migrations can require a database restore.

## Notes

- Linux amd64 image, based on upstream Lidarr v3.2.1.5196 and the pinned LinuxServer nightly runtime. Assembly version remains 3.2.1.5196 for plugin compatibility.
- Preserve /config, media mappings, ports, network and database configuration when replacing the container.
- Historical releases can lack later fixes and should not be used as a casual downgrade path. Read the included installation instructions before enabling automatic operations.
- Known historical limitation: the strict missing-track safeguard and red/yellow AI error classification were added in ai.5.
- Known historical limitation: staged AI requests were added in ai.6; large prompts in this version can exceed the model context.
- Test counts describe each original build's recorded verification, not a fresh rerun during this repository reorganization. Linux container execution and third-party plugin behavior require runtime verification.
- Verification: 35 backend tests passed; an initial live Qwen matcher check passed.
- Provenance: original build date 2026-11-09T18:03:21.567Z. The Docker image and `lidarr-ai-3.2.1.5196-ai.1-build-source.tar.gz` are the original build artifacts; their bytes are checked against the original checksum records. GitHub's automatic source downloads contain the matching application snapshot plus the reorganized publication documentation. New publication commits/tags replace the former mixed repository history; original build metadata is retained for provenance. No application code was rebuilt or changed during this reorganization.