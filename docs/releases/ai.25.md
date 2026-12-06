# Lidarr 3.2.1.5196-ai.25 — Library Rename and Retag Previews

The Library toolbar adds Preview Rename and Preview Retag, letting you inspect and apply suggested file renames and tag fixes from the Library view.

## What changed

- **Preview Rename and Preview Retag** - the Library toolbar offers **Preview Rename** and **Preview Retag**; select artists to target those artists, or use the current Library filter, and clear the filter and selection to preview the entire Lidarr library.
- **Inspect and apply changes** - open an artist in the preview to inspect the suggested path or tag changes and any skipped files; Apply queues the reviewed changes and checks them again before writing to disk.
- **Library status columns** - in Library table view, enable the **Rename Files** and **Retag** columns in **Options**; each column shows the latest saved check, including whether it needs to be repeated. Hover over a status for the last checked and last successfully applied dates, or click it to preview that artist.
- **No startup scan** - existing artists start as **Not checked**; the Library reads saved checks and does not scan the music on page load.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.25-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.25`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.

**Warning: this release includes database migration 84, which adds the artist file status table.**