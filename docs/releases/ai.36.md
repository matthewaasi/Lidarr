# Lidarr 4.0.0.5292-ai.36

## Upstream 4.0.0.5292 merge

- Merged upstream Lidarr develop at v4.0.0.5292 plus the following develop commits into the ai.35 line, bringing the new Statistics page, .NET 10.0.16, and dependency updates (NUnit 4.6.1, coverlet.collector 10.1.1, Selenium.Support 4.55).
- All fork features carry over unchanged: AI identification (Review/Automatic modes), Singles Review, Library Audit, Unique Singles cleanup, Identification/Unique-Singles settings pages, queue AI disposition summary with seconds-based refresh, release-type search buttons, saved AI decisions, and retry matching.
- Merge resolutions: fork-only changes kept, upstream-only changes taken, and the five files edited on both sides resolved as unions — AppRoutes.js and PageSidebar.js keep the fork's routes and sidebar items plus upstream's Statistics additions; en.json keeps both the fork's AI keys and upstream's Statistics keys; ProviderRepository.cs keeps the fork's unavailable-provider warning suppression; test.sh takes upstream's mono-free form.
- Docker runtime pin moved to ghcr.io/linuxserver/lidarr:nightly-4.0.0.5294-ls234, the closest published LinuxServer nightly to the 4.0.0.5292 base (no 5292-specific tag exists).

## Verification

- Backend: dotnet build of src/Lidarr.sln (Release, net10.0) — build succeeded, 0 warnings, 0 errors.
- en.json revalidated as parseable JSON (1419 keys); all fork and upstream localization keys present.
- Frontend: route/sidebar edits are additive unions; the full webpack build runs as part of the CI docker build and smoke test.