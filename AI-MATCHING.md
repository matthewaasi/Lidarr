# Lidarr AI Matcher — 3.2.1.5196-ai.7

Based on upstream `Lidarr/Lidarr` tag `v3.2.1.5196`, commit `6af1274a11957270a308fd0448ffe624a8e264d0`.
The container uses LinuxServer's `nightly-3.2.1.5196-ls224` runtime and s6 startup.

## Behavior

Lidarr still groups files, reads tags, retrieves candidate metadata, and optionally retrieves fingerprint candidates when no tag candidates exist. `IdentificationService` now sends the populated candidate releases and files to `IAiMatcher` (any OpenAI-compatible chat-completions server) instead of its traditional release-scoring algorithm.

Each album batch includes filenames, album context, tags, durations, track/disc numbers, available MusicBrainz IDs, fingerprint recording IDs, candidate track lists, and existing files. The AI model chooses one release and maps individual files to opaque candidate tokens. The LLM cannot introduce a release or track outside that supplied list. Traditional title-distance gates do not decide acceptance of these AI mappings.

The matcher validates complete file coverage, distinct file and track tokens, selected-release membership, finite confidence in 0..1, explanations, completion status, and existing-file eligibility before applying a batch. Invalid JSON, truncation, refusal, timeout, network/configuration errors, absent candidates, oversized requests and ambiguous release identity require manual review. There is no automatic traditional-matcher fallback.

`Review` mode keeps validated proposals visible in Manual Import but rejects automatic import. Explicitly selecting and importing in Manual Import is a human approval. The UI does not automatically select AI review proposals or true-error rows. `Automatic` mode permits validated mappings above the configured confidence threshold through the normal import safeguards. New downloads must identify every expected track in the selected release; missing or unresolved expected tracks block the entire release's automatic import. Other album safeguards, such as wanted-release and upgrade checks, still apply.

In Automatic mode, the optional verified-recording setting can recover when the AI cannot select a release or returns an invalid mapping. Lidarr verifies each file against its candidate tracks using the audio fingerprint, title, and duration within two seconds. If multiple editions qualify, they must agree on the album and recordings, with one monitored edition. The normal import checks still apply.

Existing candidate retrieval can still exclude an album or artist. AI does not search the entire MusicBrainz database itself. If no useful candidate appears, narrow or select the artist/album/release in Manual Import and request mapping again. A large batch is rejected for review rather than silently dropping candidates.

## Configuration

Configuration uses container environment variables. Restart/recreate the container to apply changes.

| Variable | Default in supplied container | Meaning |
| --- | --- | --- |
| `LIDARR_AI_BASE_URL` | unset (set to your server) | OpenAI-compatible API base, including `/v1` |
| `LIDARR_AI_MODEL` | `qwen/qwen3.8-27b` | Exact model ID from `/v1/models` |
| `LIDARR_AI_MODE` | `Review` | `Review` or `Automatic` |
| `LIDARR_AI_MIN_CONFIDENCE` | `0.95` | Model-estimated certainty threshold; not title similarity |
| `LIDARR_AI_TIMEOUT_SECONDS` | `180` | Total request/queue timeout, 1–1800 seconds |
| `LIDARR_AI_MAX_REQUEST_CHARACTERS` | `180000` | Whole-request size ceiling, 1000–1000000 |
| `LIDARR_AI_API_KEY` | unset | Optional bearer token for your API server |
| `LIDARR_AI_REASONING_EFFORT` | `none` | Request reasoning setting; `none` avoids lengthy internal reasoning on this Qwen setup |
| `LIDARR_AI_MAX_OUTPUT_TOKENS` | `4096` | Maximum completion length; incomplete responses require review |

Inference calls are serialized within a Lidarr process to avoid simultaneous model requests. Fresh identification uses current metadata and model output. Manual Import previews use saved decisions instead, as described below.

The reference setup was tested with a Qwen model on an 8192-token loaded context. An initial test with heavy reasoning timed out at 180 seconds; the same small matching task with `reasoning_effort=none` completed. Increase your server's loaded context or narrow the candidate batch for larger albums; the character ceiling is not a token/context guarantee.

Manual Import's review popover shows the explanation and candidate releases. The `/api/v1/manualimport` response includes an `aiMatch` object. A rotating JSON-lines audit at `/config/logs/ai-matching.jsonl` records the filenames, decision reasons, candidate IDs, and model. One 10 MiB backup is retained. Raw audio is not sent. Credentials and full prompts are not written to that audit.

## Build from source

On an x86-64 Docker host, from this source directory:

```sh
docker build --platform linux/amd64 -t lidarr-ai:3.2.1.5196-ai.7 .
```

The multi-stage Dockerfile builds the UI with Node 22/Yarn 1.22.22 and publishes the application plus the dynamically loaded `Lidarr.Mono` platform library with .NET SDK 8.0.421 for `linux-musl-x64`.

Plugin APIs and plugin storage are retained. Tidal and UniqueSingles remain separate installations under the copied `/config` directory. Their end-to-end behavior must be verified on the running Unraid instance; preservation of interfaces and files alone is not a runtime compatibility guarantee. Existing Docker mods or extra runtime dependencies must also be carried over from the original container configuration.

The public legacy `MapReleaseTracks` helper is retained for binary/source compatibility, but the built-in identification pipeline no longer calls it. Explicit human track selections in Manual Import remain supported.

This is a local fork under the upstream GPL-3.0 license. No GitHub fork or public registry image has been published.

## Native release-type search (ai.2)

The artist page has a search button on every existing release-type header, including collapsed sections. It queues Lidarr's standard `AlbumSearch` command for the monitored releases listed in that artist's section. Completed releases remain eligible so normal quality-upgrade rules can apply. Unmonitored releases and releases belonging to other artists or sections are excluded.

The button displays a spinner and is disabled while its request is being submitted or an overlapping album/artist search is queued or running. A failed submission shows a retryable error beside the section. Running/completed/failed search progress uses Lidarr's normal command notifications. The native authentication and API URL handling are used, with no TamperMonkey extension or separately stored API key.

Live and Compilation are secondary metadata classifications and remain within the existing primary-type groups; this feature does not introduce overlapping new groups. It also works for Broadcast, Other, and any other existing group rather than hardcoding a list of headings. Disable the old TamperMonkey script when using this build to avoid its additional injected buttons.

Focused UI tests can be run after installing the frontend dependencies:

```sh
node --test frontend/test/releaseTypeSearch.test.cjs
```

## Queue actions and saved Manual Import previews (ai.4)

**Refresh** on Activity → Queue now sends `RefreshMonitoredDownloads` with `queueOnly=true`: it polls download clients and updates the list without checking imports or queueing an import-processing worker. Normal background handling still processes newly completed downloads independently.

The separate **Retry AI** button beside Refresh sends `RetryAiMatches`. It refreshes the tracked downloads, rearms eligible completed import failures (including Review holds and prior AI failures), and runs the normal matching/import pipeline for completed downloads awaiting import. It covers the queue across filters, not just selected rows. Imported, ignored, failed-download, and currently importing items are not rearmed. Background/scheduled polling does not force retries of held imports. Completed Download Handling must be enabled. In Automatic mode a successful retry can proceed to import under the usual safeguards; Review mode still holds the result for approval. The button's spinner follows the dedicated command through processing; duplicate clicks and duplicate active commands are guarded.

Opening **Manual Import** for a folder or download only reads the latest saved per-file results. It never falls back to inference if a result is missing. **Map Tracks** remains an explicit fresh identification operation. Existing POST-based mapping edits retain their fresh-identification behavior; opening/browsing the dialog is the operation changed here.

Results and original rejection reasons are saved atomically to `/config/ai-import-decisions.json`, retaining up to 5000 recent file entries. A size/mtime change or missing/cross-release metadata invalidates a saved proposal. Preview never uses saved mappings for automatic importing. If no valid saved result exists, use Retry AI or Map Tracks. The review popover identifies saved results. This cache persists across restarts and does not store API credentials or raw audio. Entries from builds before ai.3 are not reconstructed from audit logs; use Retry AI once to create saved results for held downloads if needed.

## Unavailable provider warnings (ai.4)

`DownloadClientRepository` reads a persisted download-client row whose `ConfigContract` names the provider settings class. The warning about `DeemixSettings` means that class is unavailable in the loaded assemblies (for example, an old Deemix configuration whose plugin is no longer installed or failed to load). The provider was already being skipped; this is independent of the AI matcher.

The repository now logs one actionable warning per unavailable entry/settings type per process instead of on every poll. It includes the name and ID and preserves the database row, enable state, settings, and credentials. A returning provider clears the suppression for that same entry. Other provider errors are not suppressed. This avoids deleting a potentially recoverable plugin configuration. Restoring the matching provider/plugin, or removing a verified obsolete database entry while Lidarr is stopped and backed up, resolves the underlying configuration issue completely. The supplied diagnostic SQL only lists the Deemix entry and does not expose its settings or modify it.

## Completeness and queue severity (ai.5)

The AI exception in the old completeness specification was too broad. ai.5 restores completeness enforcement for new downloads before that exception. One matched file for a two-track release is rejected with a missing count and track titles, even if the AI is confident and Automatic mode is enabled. Existing correctly matched library files included in the selected candidate can contribute to completeness, so upgrades can still use tracks already present. Library scans are not treated as new full-release downloads. No previously imported file is removed or repaired automatically.

If enough files exist but some expected identities are uncertain, the release is held for review rather than calling uncertainty a definitive non-match. Explicit `no_match`, inference/configuration failures, request-size failures, and definite missing-track shortfalls are true errors. They set the queue status to Error (red). Review mode alone, low confidence, and ambiguous identity remain Warning (yellow). Failed import operations are also marked red. Manual Import remains available for both colors; error rows are not automatically selected.

AI results now carry a status and IsError flag through saved previews. Use Retry AI after upgrading to reclassify old held results. Model request/response schema, current model default, and endpoint are unchanged. Changing a compatible model only requires making it available on your OpenAI-compatible server and updating LIDARR_AI_MODEL to the exact server model ID in the Docker configuration.

## Staged AI matching (ai.6)

AI matching now divides large requests into stages rather than sending every file and candidate track list in one prompt. Defaults are at most 8 files and a target serialized request size of 18,000 characters. This is a conservative size heuristic, not an exact model token count. LIDARR_AI_STAGE_FILES (1-32) and LIDARR_AI_STAGE_CHARACTERS (1,000-1,000,000) can override these defaults; LIDARR_AI_MAX_REQUEST_CHARACTERS remains an upper limit per request. No new configuration is required.

Large candidate sets are evaluated in groups. Competing proposals are then compared using original file evidence, release identity and the proposed tracks instead of repeating every full release list. File batches and unusually large track lists are also split as needed. Global file/release/track IDs remain stable across all stages. No candidate is silently omitted before evaluation. Unresolved candidate branches cause manual review rather than a guessed winner. Comparison confidence cannot exceed the supporting proposal confidence.

A context-related HTTP 400 with a recognizable context-exceeded message triggers subdivision. Other HTTP errors remain failures. Truncated output triggers smaller file batches where possible. Refusals and invalid IDs are never accepted. A single indivisible request that cannot fit is held with an actionable error; the code does not increase the model context automatically. One identification is bounded to 128 HTTP requests and 24 subdivision levels. Each request retains the configured timeout. More stages can take longer overall.

Every response is independently validated against that stage. A final global check rejects duplicate track assignments across file stages. Only after all stages succeed is one combined answer applied to the release. Partial successes cannot import when a later stage fails. Review mode, confidence thresholds, complete-release enforcement, saved Manual Import previews and red/yellow severity remain in place. Existing AI decisions are not automatically recalculated: use Retry AI after upgrading.

Stage number, file count, candidate count and request character count are logged without full prompts or credentials. Reasons are requested as one short sentence to discourage runaway output. There is no new Queue progress bar in this build.

## Settings and native Unique Singles (ai.7)

Settings > Identification selects Original Lidarr or AI (OpenAI-compatible) matching. Default remains AI for existing fork installations. Original restores native weighted metadata matching, candidate comparison, and fingerprint retry behavior without making AI requests. Minimum album score defaults to 80%; minimum track score defaults to the stock 60%. Both are configurable from 1-100. These are metadata similarity scores, not calibrated probabilities. Missing-track protection remains active in both modes.

AI server URL, model identifier, Review/Automatic mode, and minimum confidence can now be saved in Settings. Any OpenAI-compatible endpoint (OpenAI, LM Studio, Ollama, vLLM, etc.) works. Existing Docker environment values supply initial defaults until those settings are saved; saved values take precedence. API-key, timeout and staging environment options are unchanged. Original-mode Manual Import performs native identification rather than reusing saved AI proposals. AI-mode Manual Import still reads saved proposals; explicit Map Tracks runs fresh identification. Switching engines alone does not rearm held imports or import them. The former Retry AI button is now labeled Retry Matching and explicitly retries eligible held downloads using the selected engine. A retry in Original mode can import according to normal native rules; AI failures still never silently fall back to Original.

Settings > Unique Singles has an independent enable switch, off by default. Disable the external UniqueSingles plugin's active Connect/Metadata actions before enabling the native feature to avoid two cleanup systems. Native matching follows the three-tier concept of gergc/lidarr-plugin-uniquesingles, reference commit 7aa0ef600322c0a2c975e2d91b86182b4897b3d9 (MIT license retained in LICENSES/UniqueSingles.txt). It does not call the AI server.

Every track on a single's selected release must be covered by a physically present file on a monitored album/EP of the same artist. Matching recording IDs qualify automatically unless version/duration evidence conflicts. By default, normalized title plus duration within 3000 ms also qualifies, following the plugin's behavior. Turn that option off to require recording-ID matches for automatic cleanup. Title-only matches, conflicting versions/durations, and title+duration matches in ID-only mode enter Singles Review. These are metadata matches, not proof of bit-identical audio.

Exclusive B-sides keep the whole single. Live, Remix, DJ-mix and Demo albums are excluded as sources. Singles without downloaded files require all exact recording-ID matches before automatic unmonitoring. Unmapped single files, incomplete track metadata, shared physical paths and incomplete coverage block deletion. Missing artist folders skip processing rather than treating an offline library as lost coverage.

Activity > Singles Review is a separate paginated page with per-track titles, durations, recording IDs, counterpart albums, reasons and links. Approve cleanup requires an explicit confirmation. The server re-evaluates the full release and checks a fingerprint of the reviewed metadata/files before accepting approval; stale evidence is refreshed and rejected with HTTP 409. Keep preserves the current monitoring state and suppresses future cleanup until explicitly rechecked. Recheck refreshes evidence and does not delete. Pending decisions are never promoted into automatic cleanup merely because a later scan finds stronger evidence.

Cleanup persists ownership, unmonitors the single, and deletes only its own mapped files through Lidarr's recycle-bin/deletion service. It rechecks covering files before each deletion. A failure remains visible and is not automatically retried. Review records and automatic monitoring ownership persist in the main database's new SinglesDecisions table (migration 82), including PostgreSQL. Copying appdata alone does not back up PostgreSQL.

After imports, album deletion, or file deletion, an artist-scoped check is queued. A daily task and Scan now cover missed changes and externally missing files. When album/EP coverage disappears, only singles this feature still owns are re-monitored; an alternative downloaded album/EP can retain coverage. Subsequent manual monitoring edits and Keep decisions relinquish ownership. Restoring monitoring permits normal download handling; it neither restores deleted files nor immediately launches a forced search. While disabled, no scans, automatic cleanup or monitoring restoration run. Existing decisions remain readable. No past plugin cleanup is retroactively claimed because its monitoring ownership is unknown.


### Deleting library audit findings

The Library Audit page supports deleting one finding, selecting multiple findings on the current page, or deleting all findings. Select page selects only the visible page; changing pages or filters clears that selection. Delete all findings clears every saved audit finding, including ignored and resolved findings, regardless of the current filters or page.

Deleting findings requires confirmation and removes only audit records unless specific files are explicitly selected. With no file checkboxes selected, it does not delete music files, artists, albums, track assignments, tags or monitoring settings. Subsequent scans can rediscover findings. To keep unchanged evidence out of Needs review across scans, use Ignore finding instead. Deletion controls are disabled while the page is tracking an active audit scan.

The API exposes `DELETE /api/v1/libraryaudit/{id}`, `DELETE /api/v1/libraryaudit/bulk` with a JSON array of finding IDs, and `DELETE /api/v1/libraryaudit/all`. The all endpoint is explicitly separate from library and file deletion.

Individual and selected finding confirmations also offer a per-file checklist. No file is selected by default, and Delete all findings never offers file deletion. Choose the exact copies to remove, then confirm deletion of findings and selected files. Only those file IDs are sent for deletion, with current finding evidence keys. The server verifies that all selected files belong to those findings and that their paths, sizes and modification times still match the audit evidence before starting deletion. Resolved findings cannot authorize file removal. Missing, moved or changed files require a rescan.

File removal uses Lidarr's existing media-file deletion service and recycle-bin settings. It removes selected file records but retains artist and album entries. Monitoring is unchanged, so missing tracks may be downloaded again. A batch cannot roll back deleted files: on a failure, remaining deletions stop, findings are retained, and the page reports that some files may already be deleted. Refresh and rescan before retrying.

Before removing files, `POST /api/v1/libraryaudit/deletefiles/preview` accepts `{ "findings": [{ "id": 1, "evidenceKey": "..." }], "fileIds": [123] }`. It validates the selection and returns exact paths and sizes, unique file count via `files.length`, `totalBytes`, duplicate groups losing every remaining audited copy, and a `previewKey`. The page shows a preview before the final delete action. Total file size is not a promise of immediately freed disk space: recycled files may continue using space.

`POST /api/v1/libraryaudit/deletefiles` accepts the same selection plus `previewKey` and `confirmAllCopies`. The server rebuilds the preview before deletion and rejects stale or missing preview keys. Deleting every remaining audited copy in a duplicate group additionally requires `confirmAllCopies: true`; the page exposes this through a separate acknowledgement checkbox. Duplicate protection includes pending and ignored findings outside the selected page and filters. Changing file selection or encountering an error clears the preview and acknowledgement. There is no all-library file deletion endpoint.
