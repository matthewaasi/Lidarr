# Lidarr 4.0.0.5292-ai.45

## AI track assignment

The AI matcher now weighs a conflicting embedded MusicBrainz recording ID alongside the artist, album, title, track number, duration, and version details. When AcoustID has no result, the matcher can evaluate the remaining evidence.

Lidarr retries once when the AI returns an inconsistent track assignment or match status. Automatic import still uses the configured AI confidence threshold and normal import checks. Use **Retry Matching** to reevaluate held downloads after updating.

## Package

Linux amd64 Docker image based on Lidarr 4.0.0.5292. The release workflow smoke-tests the image and tests SQLite upgrades from ai.44.
