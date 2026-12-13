# Lidarr 4.0.0.5247-ai.35

## Identification review fixes

- Fingerprint candidate scoring now keeps a fractional match proportion, so releases sharing at least 60% of local recording IDs pass the candidate filter instead of only perfect matches.
- Multi-disc folder grouping no longer duplicates tracks when one folder name is a prefix of another (for example CD1 and CD10).
- AI context-overflow detection accepts HTTP 413 and the common "maximum context length", "token limit" and "too long" wordings, so request splitting works with more OpenAI-compatible servers.
- Invalid AI environment-variable values now fail with a message naming the variable, and empty values fall back to the documented defaults.
- AI timeouts and malformed AI responses report a readable review reason instead of a raw exception type.
- An oversized AI import decision cache logs a warning before fresh results replace it.
- Removed the unused IdentificationService test-case logging helper; the test-case model types are unchanged.
- Documentation version claims updated to the 4.0.0.5247 base (FEATURES.md, README.md).

## Verification

- Backend: TrackImport identification suite passes locally on net10.0 — 298 passed, 0 failed, 1 platform-skipped.
- Frontend: unchanged by this release.