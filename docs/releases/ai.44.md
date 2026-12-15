# Lidarr 4.0.0.5292-ai.44

## Import recovery after invalid AI mappings

Lidarr can now recover when the AI returns invalid file or track assignments. In Automatic mode with **Auto-approve verified recordings when the edition is uncertain** enabled, Lidarr discards the AI mapping and checks each file against release candidates using its fingerprint, title, and duration within two seconds. The album must be unambiguous, and the normal import checks still apply.

If the files still need review, the import queue shows the specific validation problem, such as two files assigned to the same track. Use **Retry Matching** to reevaluate held downloads after updating.

## Package

Linux amd64 Docker image based on Lidarr 4.0.0.5292. The release workflow smoke-tests the image and tests SQLite upgrades from ai.43.
