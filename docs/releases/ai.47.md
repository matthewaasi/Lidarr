# Lidarr 4.0.0.5292-ai.47

## Artist retagging

Artist retag previews and manual retags can process multiple files at once. Set **Retag Workers** under **Settings → Metadata**. The default is 2, with a range of 1–8. Set it to 1 for sequential processing.

Cancelling a retag stops new work and lets active writes finish. Hard-linked files are processed in sequence.

## Package

Linux amd64 Docker image based on Lidarr 4.0.0.5292. The release workflow smoke-tests the image and tests SQLite upgrades from ai.46.
