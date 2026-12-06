# Lidarr 3.2.1.5196-ai.26 — Aligned Library Maintenance Status Columns

The Library table now aligns the **Rename Files** and **Retag** headers with their rows, and both columns use compact, theme-aware status text and icons.

## What changed

- **Aligned maintenance status columns** - the **Rename Files** and **Retag** headers now line up with their rows in the Library table.
- **Compact, theme-aware status display** - both status columns use compact status text and icons that follow the active theme.
- **Direct access to previews** - click a status to open the artist's preview, or hover for details.

## Installation

1. Back up appdata and any external PostgreSQL database.
2. Load the image: `docker load -i lidarr-ai-3.2.1.5196-ai.26-amd64.tar.gz`.
3. Recreate the container with image `lidarr-ai:3.2.1.5196-ai.26`, preserving existing appdata, database and volume mappings.
4. Hard-refresh the browser.