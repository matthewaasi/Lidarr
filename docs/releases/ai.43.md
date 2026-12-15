# Lidarr 4.0.0.5292-ai.43

## Auto-approve verified recordings

In **Settings → Identification**, enable **Auto-approve verified recordings when the edition is uncertain**. The option starts off and requires Automatic AI import mode and audio fingerprinting for the files.

When the AI is uncertain about the release, the fingerprint and title must match for every file, with durations within two seconds. When multiple editions qualify for the same album, Lidarr can use its single monitored edition. Ambiguous albums and incomplete downloads still require review.

Use **Retry Matching** to reevaluate held downloads after enabling the option.

## Package

Linux amd64 Docker image based on Lidarr 4.0.0.5292. The release workflow smoke-tests the image, checks the default identification setting, and tests SQLite upgrades from ai.42.
