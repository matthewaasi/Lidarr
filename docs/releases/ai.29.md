# Lidarr 3.2.1.5196-ai.29 — Search Unsatisfied on the Artist Page

The artist page now has a **Search Unsatisfied** button next to **Search Monitored**, which searches monitored releases when tracks are missing or files fall below the quality cutoff.

## What changed

- **Search Unsatisfied on the artist page** - a new **Search Unsatisfied** button next to **Search Monitored** searches monitored releases of every type, including albums, EPs, and singles, when tracks are missing or files fall below the quality cutoff.
- **Queue-aware behavior** - releases already in the download queue are skipped.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.29-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.29`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.