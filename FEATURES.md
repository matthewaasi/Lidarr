# Features — 4.0.0.5292-ai.49

- Unmapped Files supports path search, server paging, separate retry controls and guarded deletion.

- Unmapped Files keeps one list request active at a time and combines file-update bursts into one refresh. Independent lazy database lookups can run concurrently.

- Artist retag previews and manual retagging support 1–8 workers under Settings → Metadata, with 2 by default.

- Optional recording-based automatic import when AI cannot identify the edition confidently or returns an invalid track mapping. The fingerprint, title, and duration must agree for every file.

- Downloads linked to a single album use the album recorded when Lidarr grabbed them, including when the download client reports a title that matches a different album.

- Running retag, rescan, artist refresh, unique-singles scan, import list sync and RSS sync tasks can be cancelled from the UI or API, stopping cleanly between files, folders, artists or list items so nothing is left half-done. Rescan cancellation now also takes effect during the import-decision phase, not just between top-level folders.

- Album-wide AI reconciliation resolves conflicting file-stage choices before fresh mapping against one release. Unmatched files retain independent no-match decisions.

- Downloads import into the album they were grabbed for, in both automatic and manual import, so a single-track grab lands on its single release instead of being re-matched from file tags to a larger album that happens to contain the track.

- Batched debug/trace file logging, indexed catalog matching, reused search-criteria regexes and periodic timing summaries, including stopped searches.

- Search-scoped matching and album-state caches, bounded workers, stable ordered progress, full interactive rejection details, and processing throughput/stage timings.
- Live Library Audit phase percentages and counters; running task cancellation and named search progress remain available.

- AI album/track identification through any OpenAI-compatible server, with Review and Automatic modes, strict result validation and configurable request settings.
- Native release-type search buttons on artist pages.
- Artist-page album status turns purple while a release for that album is downloading or importing, alongside the existing satisfied, unmonitored and unsatisfied colors.
- Persistent saved AI decisions for Manual Import previews, with explicit fresh mapping.
- Retry Matching is separate from Refresh; unavailable-provider warning spam is suppressed without deleting configuration.
- Complete-release protection and red errors versus yellow review warnings.
- Bounded, staged AI requests and adaptive context/output-limit subdivision.
- Settings-selectable Original, AI (OpenAI-compatible), and native-first/AI-fallback identification with native score and AI settings.
- Optional native Unique Singles cleanup, a separate Singles Review page, and monitoring restoration when coverage disappears.
- Queue AI disposition summary and a seconds-based scheduled refresh interval (1–86,400 seconds; default 60). Existing minute-based settings retain their duration.
- Manual track selection works when no release was identified.
- Read-only Library Audit, persistent audit review, optional fingerprint evidence, exact-file duplicate checks, and library/artist page performance improvements.

## Compatibility

- Linux amd64 image, based on upstream Lidarr v4.0.0.5292 and the pinned LinuxServer nightly runtime. Assembly version remains 4.0.0.5292 for plugin compatibility.
- Preserve /config, media mappings, ports, network and database configuration when replacing the container.
- This version includes migration 82 for Singles Review. Unique Singles starts off; disable the external plugin’s cleanup actions before enabling the native feature.
- Migration 83 adds Library Audit findings. Library Audit reports evidence without changing music or monitoring.
- Back up appdata and any external PostgreSQL databases before upgrading; rollback across migrations can require a database restore. Historical releases can lack later fixes and should not be used as a casual downgrade path.
- Test counts describe each original build’s recorded verification, not a fresh rerun during this repository reorganization. Linux container execution and third-party plugin behavior require runtime verification.
