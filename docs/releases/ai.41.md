# Lidarr 4.0.0.5292-ai.41

## Rescan cancellation works through the decision phase

- ai.40 made library-wide commands cancellable, but a Rescan cancellation was only honored between top-level folders. A cancel requested while the scan was in its import-decision phase left the command running to completion with the cancel request silently ignored — the command could spin for a long time on large libraries while showing "Cancelling…".
- The cancellation token now rides along on `ImportDecisionMakerConfig` and is checked between files, between identified releases and between album decision groups, and once more before approved tracks are imported. Cancelling a rescan now stops it within one file, release or album instead of after the whole decision pass, and the command is reported as cancelled rather than completed.
- Other import paths (automatic import, manual import, downloaded-albums scan) are unaffected: they leave the token at its default, so nothing changes for them.

## Implementation

- `ImportDecisionMakerConfig` gained a `CancellationToken` property. `ImportDecisionMaker.GetLocalTracks` takes an optional token and checks it per file; `GetImportDecisions` checks it per album group; `IdentificationService.Identify` checks it per release. `DiskScanService.Scan` passes its token into the config, checks it before importing, and threads it through the decision call.

## Verification

- New `ImportDecisionMakerFixture.should_stop_when_cancellation_is_requested` test asserts a pre-cancelled token stops `GetImportDecisions` before identification runs; the decision-maker, identification, scan and audio-tag fixtures pass (105 tests), and the full core suite passes apart from pre-existing database/pagination/config fixture failures unrelated to this change. The Docker image build, smoke test, SQLite upgrade test from ai.40 and the CI test filters run in the release workflow.