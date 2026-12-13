# Lidarr 4.0.0.5247-ai.34

## Vendor-neutral AI matching

- AI identification is now described as **AI (OpenAI-compatible)** and works with any OpenAI-compatible server: OpenAI, LM Studio, Ollama, vLLM, or a local self-hosted endpoint. Configure the server URL, model identifier, and optional API key in Settings > Identification or via the existing `LIDARR_AI_*` environment variables.
- Internal naming is vendor-neutral (`AiMatcher`, `AiClient`, `AiSettings`, `AiStages`; `Ai*` config keys; `Ai` engine value). No database migration is required: saved `LmStudio*` settings and the saved `LmStudio` engine selection are read transparently and map to the new names.
- No vendor-specific default server URL ships with the release. The AI server URL and model identifier are required whenever an AI engine is selected.
- Settings, error messages, review reasons, and documentation use the neutral wording throughout. Past release notes and changelog entries are unchanged.

## Verification

- Backend: full solution builds; 82 AI-matching unit tests pass.
- Frontend: 24 native-feature tests pass.