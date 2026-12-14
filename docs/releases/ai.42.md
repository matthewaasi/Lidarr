# Lidarr 4.0.0.5292-ai.42

## Download import uses the grabbed album

- Automatic and manual import use the album recorded in grab history for single-album downloads, even when a download client reports a title that matches another album.
- Manual import skips saved AI proposals for a different album. Lidarr still checks that the files match tracks on the selected album.

## Package

- Linux amd64 Docker image based on Lidarr 4.0.0.5292. The release workflow smoke-tests the image and checks SQLite upgrades from ai.41.
