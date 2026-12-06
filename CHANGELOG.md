# Changelog

Cumulative release history of this fork. Releases ai.1–ai.29 track upstream Lidarr v3.2.1.5196; ai.30 integrates upstream v4.0.0.5247. Each entry lists the changes introduced in that version and links to its full release notes.

## 4.0.0.5247-ai.33 — Fix Blank Activity Queue Page

- The Activity → Queue page re-fetches album details whenever the displayed items need them, so a queue refresh resolving after the page was left can no longer render the page blank and require a browser refresh.

See [release notes](docs/releases/4.0-ai.33.md) for installation and details.

## 4.0.0.5247-ai.32 — Export Library Audit Findings as CSV

- Added an **Export CSV** button next to the Library Audit status and type filters; it downloads every finding matching the current filters.
- Findings that involve multiple files include one row per file with a shared finding ID.

See [release notes](docs/releases/4.0-ai.32.md) for installation and details.

## 4.0.0.5247-ai.31 — Search Unsatisfied Releases by Type

- Artist pages now have a **Search Unsatisfied** button next to the magnifying glass in each release-type section; it searches monitored releases in that section for missing tracks or quality below cutoff.
- The artist toolbar still offers a search across all release types.

See [release notes](docs/releases/4.0-ai.31.md) for installation and details.

## 4.0.0.5247-ai.30 — Lidarr 4.0 Migration Candidate

- Integrated upstream Lidarr 4.0.0.5247 into the ai.29 fork; the Linux amd64 Docker image uses .NET 10 and the upstream Chromaprint package for audio fingerprints.
- PostgreSQL installations require version 15 or later. Test the image with a copy of appdata and database before migrating the live container, and keep the ai.29 image plus a pre-upgrade copy of both for rollback.

See [release notes](docs/releases/4.0-ai.30.md) for installation and details.

## 3.2.1.5196-ai.29 — Search Unsatisfied on the Artist Page

- Added **Search Unsatisfied** next to **Search Monitored** on the artist page; it searches monitored releases of every type — albums, EPs and singles — when tracks are missing or files fall below the quality cutoff.
- Releases already in the download queue are skipped.

See [release notes](docs/releases/ai.29.md) for installation and details.

## 3.2.1.5196-ai.28 — Single-Track Duration Mismatch Detection

- **Library → Audit** now flags any single-track file whose measured duration differs from its assigned catalog track by more than 10 seconds in either direction; findings show how much shorter or longer the file is.
- Both durations must be known. Run a new audit to discover the additional findings.

See [release notes](docs/releases/ai.28.md) for installation and details.

## 3.2.1.5196-ai.27 — Native Organize & Rename Layout for Bulk Reviews

- Bulk **Preview Rename** now uses Lidarr's **Organize & Rename** layout with the naming pattern, separate old and new path lines, and file checkboxes.
- Review changes grouped by artist and uncheck any files to skip before clicking **Organize**.

See [release notes](docs/releases/ai.27.md) for installation and details.

## 3.2.1.5196-ai.26 — Aligned Library Maintenance Status Columns

- Aligned the **Rename Files** and **Retag** column headers with their rows in the Library table.
- Both columns use compact, theme-aware status text and icons; click a status to open the artist's preview, or hover for details.

See [release notes](docs/releases/ai.26.md) for installation and details.

## 3.2.1.5196-ai.25 — Library Rename and Retag Previews

- Added **Preview Rename** and **Preview Retag** to the Library toolbar; select artists or use the current Library filter to target the preview.
- Open an artist in the preview to inspect suggested path or tag changes and any skipped files; Apply queues the reviewed changes and checks them again before writing to disk.
- Added **Rename Files** and **Retag** columns to the Library table view showing the latest saved check; existing artists start as **Not checked** and the Library does not scan music on page load.
- Migration 84 adds the artist file status table; back up appdata and any external PostgreSQL database before upgrading.

See [release notes](docs/releases/ai.25.md) for installation and details.

## 3.2.1.5196-ai.24 — Restore fpcalc Execute Permission

- Restored execute permission on the bundled `fpcalc` tool so Lidarr can calculate audio fingerprints.
- Includes the Unmapped Files retry changes from ai.23.

See [release notes](docs/releases/ai.24.md) for installation and details.

## 3.2.1.5196-ai.23 — Retry Automatic Import Progress and Skip Logging

- **Retry Automatic Import** task progress reports how many files imported.
- Debug logs record why individual files were skipped or rejected.

See [release notes](docs/releases/ai.23.md) for installation and details.

## 3.2.1.5196-ai.22 — Selected-File Automatic Import Retry

- Retry Automatic Import processes only checked rows when files are selected. With no selection, it retries all unmapped files.

See [release notes](docs/releases/ai.22.md) for installation and details.

## 3.2.1.5196-ai.21 — Retry Automatic Import from Unmapped Files

- Add Retry Automatic Import to the Unmapped Files toolbar to rerun matching against artists already in the library.

See [release notes](docs/releases/ai.21.md) for installation and details.

## 3.2.1.5196-ai.20 — Separate Automatic and Manual Identification

- Add separate Automatic identification method and Manual identification method settings.
- Manual Import defaults to Same as automatic. Its preview never sends a fresh request to LM Studio.
- Map Tracks uses the manual method. Retry Matching uses the automatic method.

See [release notes](docs/releases/ai.20.md) for installation and details.

## 3.2.1.5196-ai.19 — Album-Wide AI Reconciliation

- File batches that select different editions or leave release identity uncertain trigger one album-wide AI selection using all original files and candidates.
- Remap all files against the complete selected release; discard earlier conflicting mappings and validate the final mapping globally.
- A no-match-only batch no longer erases the release identified by other batches. Individually uncertain files remain review items after independent album selection.
- Preserve Review mode, confidence thresholds, valid candidate/track IDs, request limits and atomic failure handling. Uncertain editions, context/output limits and invalid mappings still require review.
- Existing import reviews need a fresh Retry Matching attempt after upgrading. No schema migration is introduced; ai.18 search-performance changes remain included.

See [release notes](docs/releases/ai.19.md) for installation and details.

## 3.2.1.5196-ai.18 — Batched Logging and Indexed Matching

- Batch debug/trace file writes through bounded asynchronous queues while retaining cleansing, rotation and graceful flushing. Info logging stays synchronous.
- Read and index the artist catalog once per search; index exact album lookup by artist. Preserve matching thresholds, candidate coverage, ambiguity and year rules.
- Cache normalized artist aliases and reuse criteria regexes within each search. Find unique fuzzy matches without sorting the entire artist catalog.
- Emit periodic and stopped-search throughput/stage summaries, rather than logging timings only on completion.
- Compare production parsing on 5,168 privately captured titles and original/indexed artist scoring on 2,419 captured strings plus fixture examples. The library catalog in the replay is synthetic; production accuracy and 500 releases/sec remain deployment validation targets.

See [release notes](docs/releases/ai.18.md) for installation and details, plus [performance details](docs/SEARCH-PERFORMANCE.md).

## 3.2.1.5196-ai.17 — Faster Release Evaluation

- Cache exact/fuzzy artist and album matches, candidate albums, album files, missing tracks and history within each search, including unsuccessful matches.
- Evaluate bounded windows with configurable workers (`LIDARR_RELEASE_WORKERS`, 1–16; default CPU count capped at four), returning decisions in input order and retaining cooperative cancellation.
- Materialize shared lazy entities once across workers. Keep caches isolated between searches and bypass them outside release evaluation.
- Automatic searches evaluate cheap quality/requested-album/title gates first within their original priority group and stop after a permanent rejection. Interactive searches preserve all rejection reasons and their order. Temporary-only rejections remain distinct from permanent rejections.
- Log elapsed processing time, throughput, worker count, cache hits/misses and cumulative stage timings.
- No database migration. Production 500 releases/sec remains a deployment benchmark target, not a measured claim.

See [release notes](docs/releases/ai.17.md) for installation and details.

## 3.2.1.5196-ai.16 — Live Audit-Page Progress

- Show phase percentages, completed/total file counts, stage numbers, activity and last update time on Library → Audit.
- Reconnect to active scans after reopening the page; retain last received progress and retry on polling errors.
- Keep loading/saving indeterminate and distinguish stopped scans from successful completion.
- Preserve scan behavior and cancellation safety; exclude runtime progress from duplicate-command detection.
- Throttle progress logs while updating in-memory file counts on every completed attempt.
- Older running scans cannot gain counters retroactively; start a new audit after upgrading.

See [release notes](docs/releases/ai.16.md) for installation and details.

## 3.2.1.5196-ai.15 — Running Task Cancellation and Named Search Progress

- List outstanding indexers in interactive search, followed by Processing release X/Y and final ranking.
- Add cooperative cancellation for running album/artist, missing/cutoff searches and Library Audit tasks.
- Keep requested cancellations visible until the handler acknowledges stopping; disable unsupported or finalizing tasks.
- Preserve previous audit findings on cancellation and check cancellation between hashing chunks.
- Persist queued cancellation, retain running rows until completion and ignore stale cancellation responses after terminal status.
- Preserve matching rules, provider evaluation order, deduplication, final ranking and already queued downloads.

See [release notes](docs/releases/ai.15.md) for installation and details.

## 3.2.1.5196-ai.14 — Progressive Interactive Search and Cancellation

- Display fully checked release batches with progress and provisional ranking while interactive evaluation continues.
- Preserve matching rules, GUID deduplication and final ranking; no result caps or relaxed thresholds.
- Paginate review in groups of 100 while retaining access to all results.
- Cancel further server evaluation when the results window closes; in-flight provider calls may finish and queued downloads continue.
- Handle truncated/error streams explicitly and ignore late responses after cancellation.
- Preserve the original release API and automatic-search behavior.

See [release notes](docs/releases/ai.14.md) for installation and details.

## 3.2.1.5196-ai.13 — Audit Deletion and File Previews

- Delete individual, selected or all audit findings; deleting all findings never removes the library or music files.
- Optional exact-file selection with a server-validated preview of paths, unique file count and total size.
- Additional acknowledgement before deleting every remaining audited copy in a duplicate group, including findings outside the current view.
- Reject stale evidence and previews; retain findings and stop on partial file-deletion failures.
- File removal uses existing Lidarr deletion and recycle-bin behavior; artist/album entries and monitoring remain unchanged.

See [release notes](docs/releases/ai.13.md) for installation and details.

## 3.2.1.5196-ai.12 — Queue Refresh Interval in Seconds

- Settings → Download Clients → Queue now accepts a whole number of seconds from 1–86,400; default 60 seconds.
- Existing minute-based values are converted on read unless a seconds setting has been saved (5 minutes becomes 300 seconds).
- Saving updates the live schedule. A one-second scheduler tick supports sub-minute intervals; execution depends on task completion and queue availability.
- Other scheduled task intervals retain minute units. System → Tasks reports the queue's actual next execution and fractional-minute API interval.
- The download-client configuration API uses `queueRefreshIntervalSeconds`. No database schema migration is required.

**Recorded verification:** 70 tests passed (20 core, 10 API, 40 frontend). Production UI and Linux publishing passed. Corrected the initial local archive’s duplicate fpcalc entry and verified unique paths in all image layers. Docker loading and Linux container startup require deployment-host verification.

See [release notes](docs/releases/ai.12.md) for installation and details.

## 3.2.1.5196-ai.11 — Library Audit and Faster Library Pages

- Added Library → Audit for read-only review of version-label and duration mismatches, optional fingerprint evidence, and exact duplicate files.
- Exact duplicate checks group by file size and compare complete SHA-256 file hashes; optional deep checks use fpcalc/AcoustID rather than uploading music files.
- Added persistent findings, paginated filters, evidence-aware ignore/restore actions and partial-scan handling; the audit does not delete, retag, remap, change monitoring or download music.
- Added main-database migration 83 for persistent audit findings.
- Indexed album/statistics lookups, added lightweight artist summaries for the web UI, preserved full API responses by default, and scoped album statistics to the requested artist.
- Preserved memoized library selectors, cached navigation sorting, and displayed artist albums before track-file loading finishes. Local benchmarks are not a measured production speedup.

**Recorded verification:** 129 tests passed: 84 core, 6 API and 39 frontend. Analyzers, clean production frontend build, isolated startup/migration/API checks and Docker archive validation passed.

See [release notes](docs/releases/ai.11.md) for installation and details.

## 3.2.1.5196-ai.10 — Native-First Identification with AI Fallback

- Added the selectable Lidarr first, LM Studio fallback engine while preserving existing engine selections until changed in Settings.
- Runs native matching and allowed fingerprinting first; successful identification and new-download completeness require no AI request.
- Sends a failed identification’s whole release to LM Studio under its existing confidence and Review/Automatic settings.
- Keeps quality, duplicate and path/import failures from triggering AI fallback; an AI error never restores a weak native result.
- Manual preview tries native matching and reuses saved AI results without calling the model. Explicit mapping and Retry Matching perform fresh hybrid identification; no new migration.

**Recorded verification:** 87 backend and 33 frontend tests passed. Production frontend and Linux publishing passed; backend analyzers were disabled for this build.

See [release notes](docs/releases/ai.10.md) for installation and details.

## 3.2.1.5196-ai.9 — Manual Track-Picker Recovery

- Fixed “No tracks were found for the selected album” when matching has not assigned a release.
- Missing or zero release IDs now use the album’s monitored release for track selection; selecting a track carries its release ID into the final import payload.
- Preserved exact track lists for valid identified releases and retained the requirement for actual album track metadata; no new database migration.

**Recorded verification:** 32 frontend tests passed, including six manual-import regressions; changed-file lint and the production build passed. Backend analyzers remained disabled for this build.

See [release notes](docs/releases/ai.9.md) for installation and details.

## 3.2.1.5196-ai.8 — Queue AI Disposition and Refresh Settings

- Added the Queue AI Summary column: Approved, Not a match, Issues found or Not assessed.
- Kept Approved as an AI disposition only: Review mode still requires manual import.
- Added Settings → Download Clients → Queue Refresh Interval, configurable from 1–1440 minutes with a one-minute default.
- Updated scheduled polling when the interval is saved, without automatically retrying held AI decisions; no new database migration.

**Recorded verification:** 13 focused backend tests passed; changed-file lint and the production frontend build passed. Backend analyzers were disabled for this build because of existing StyleCop issues.

See [release notes](docs/releases/ai.8.md) for installation and details.

## 3.2.1.5196-ai.7 — Matching Settings and Native Unique Singles

- Added Settings → Identification with Original Lidarr or LM Studio engines, configurable native album/track scores (80%/60% defaults), and saved LM Studio settings.
- Restored native matching and fingerprint retry without LM Studio requests; changing engines alone does not retry held downloads. Renamed the explicit queue action to Retry Matching.
- Added optional native Unique Singles cleanup, off by default, based on the gergc fork with MIT attribution. Every single track must have downloaded monitored album/EP coverage.
- Added recording-ID and optional title/duration matching, exclusive-track protection, version-conflict review, file ownership checks and normal recycle-bin deletion.
- Added Activity → Singles Review with per-track evidence, confirmation, approve/keep/recheck actions, stale-evidence protection and persistent monitoring ownership.
- Added automatic re-monitoring when coverage disappears while preserving alternative coverage and manual choices; added main-database migration 82.

**Recorded verification:** 121 backend and 26 frontend tests passed; isolated API/startup checks and PostgreSQL SQL-generation checks passed.

See [release notes](docs/releases/ai.7.md) for installation and details.

## 3.2.1.5196-ai.6 — Staged AI Matching

- Split large candidate sets, file batches and long track lists into bounded requests, then compared proposals before applying a combined decision.
- Preserved global identifiers and rejected duplicate assignments across stages; later-stage failure cannot apply a partial success.
- Added adaptive subdivision for recognized context-limit errors and smaller file batches for truncated output.
- Added configurable defaults of eight files and an 18,000-character request target, short-reason instructions, stage logging and bounded request/depth limits.
- Kept uncertain candidate branches in review and capped final confidence by supporting stage evidence; character limits are not exact token guarantees.

**Recorded verification:** 86 backend and 19 frontend tests passed.

See [release notes](docs/releases/ai.6.md) for installation and details.

## 3.2.1.5196-ai.5 — Complete-Release Protection and Queue Severity

- Blocked automatic import of new downloads missing expected tracks, including a one-file download identified as a two-track single; errors show missing counts and titles.
- Allowed matched existing library tracks to contribute to completeness while preserving library-rescan behavior.
- Marked definitive AI non-matches, inference failures and definite missing-track errors red; review proposals and uncertainty remain yellow.
- Preserved Manual Import for error rows, prevented automatic preselection of error proposals, and kept an extra true non-match from being hidden by a complete album count.

**Recorded verification:** 75 backend and 19 frontend tests passed.

See [release notes](docs/releases/ai.5.md) for installation and details.

## 3.2.1.5196-ai.4 — Dedicated AI Retry and Quieter Provider Warnings

- Added Retry AI beside Queue Refresh with independent command progress and duplicate-submission guards.
- Restored Refresh to polling and list updates without requesting identification or starting an import-processing worker.
- Kept Manual Import saved-result-only on opening; explicit mapping still performs identification.
- Reduced unavailable-provider warnings, including DeemixSettings, to one actionable message per entry/settings type per process while retaining configuration and credentials.

**Recorded verification:** 57 backend and 15 frontend tests passed.

See [release notes](docs/releases/ai.4.md) for installation and details.

## 3.2.1.5196-ai.3 — Saved AI Previews and Explicit Retry

- Opening Manual Import now reads saved AI proposals without making an inference request; explicit Map Tracks still requests fresh identification.
- Added atomic persistent preview caching with file size/mtime and metadata validation; automatic imports do not reuse preview decisions.
- In this release only, Queue Refresh explicitly retries completed held downloads. This temporary control behavior is replaced by a dedicated button in ai.4.
- Kept scheduled polling from forcing retries of held identifications and excluded imported, ignored, failed-download and active-import items.

**Recorded verification:** 52 backend and 12 frontend tests passed.

See [release notes](docs/releases/ai.3.md) for installation and details.

## 3.2.1.5196-ai.2 — Native Release-Type Search

- Added native search buttons to artist-page release-type headers, including collapsed sections.
- Scopes searches to monitored releases belonging to the current artist and section, including completed releases eligible for upgrades.
- Added command-aware spinners, overlapping-search detection, duplicate-click guards and retryable errors; the userscript is no longer needed.

**Recorded verification:** 11 focused frontend tests passed. Backend behavior and its 35-test baseline were retained from ai.1.

See [release notes](docs/releases/ai.2.md) for installation and details.

## 3.2.1.5196-ai.1 — AI-Assisted Music Identification

- Added album-aware LM Studio matching using filenames, tags, durations, MusicBrainz identifiers, fingerprint candidates and release track lists.
- Added structured JSON responses, supplied-ID validation, confidence checks and fail-closed handling of invalid responses, refusals, timeouts and network errors.
- Added Review and Automatic modes, manual approval support, configurable model/server/request settings and rotating AI decision audit logs.
- Added the Linux amd64 Docker build and Unraid installation assets while retaining the LinuxServer runtime and existing plugin interfaces.

**Recorded verification:** 35 backend tests passed; an initial live Qwen matcher check passed.

See [release notes](docs/releases/ai.1.md) for installation and details.