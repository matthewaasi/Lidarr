using System;
using System.Globalization;
using NzbDrone.Core.Configuration;

namespace NzbDrone.Core.MediaFiles.TrackImport.Identification
{
    public interface IAiSettingsProvider
    {
        AiSettings GetSettings();
    }

    public class AiSettings
    {
        public string BaseUrl { get; set; }
        public string Model { get; set; }
        public string ApiKey { get; set; }
        public string ReasoningEffort { get; set; } = "none";
        public int MaxOutputTokens { get; set; } = 4096;
        public bool Automatic { get; set; }
        public bool ApproveRecordingMatches { get; set; }
        public int TimeoutSeconds { get; set; } = 180;
        public double MinimumConfidence { get; set; } = 0.95;
        public int MaxRequestCharacters { get; set; } = 180000;
        public int StageRequestCharacters { get; set; } = 18000;
        public int StageFileCount { get; set; } = 8;

        public void Validate()
        {
            if (!Uri.TryCreate(BaseUrl, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) ||
                !string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment))
            {
                throw new ArgumentException("Set LIDARR_AI_BASE_URL to your OpenAI-compatible HTTP(S) API base URL, including /v1");
            }

            if (string.IsNullOrWhiteSpace(Model))
            {
                throw new ArgumentException("Set LIDARR_AI_MODEL to the model identifier accepted by your OpenAI-compatible server");
            }

            if (TimeoutSeconds < 1 || TimeoutSeconds > 1800 ||
                !double.IsFinite(MinimumConfidence) || MinimumConfidence < 0 || MinimumConfidence > 1 ||
                MaxRequestCharacters < 1000 || MaxRequestCharacters > 1000000 || MaxOutputTokens < 64 || MaxOutputTokens > 32768 ||
                StageRequestCharacters < 1000 || StageRequestCharacters > 1000000 || StageFileCount < 1 || StageFileCount > 32)
            {
                throw new ArgumentException("Invalid AI timeout, confidence, or request size setting");
            }

            if (ReasoningEffort != "none" && ReasoningEffort != "minimal" && ReasoningEffort != "low" &&
                ReasoningEffort != "medium" && ReasoningEffort != "high" && ReasoningEffort != "xhigh")
            {
                throw new ArgumentException("Invalid LIDARR_AI_REASONING_EFFORT; use none, minimal, low, medium, high or xhigh");
            }
        }
    }

    public class AiSettingsProvider : IAiSettingsProvider
    {
        private readonly IConfigService _config;

        public AiSettingsProvider(IConfigService config)
        {
            _config = config;
        }

        public AiSettings GetSettings()
        {
            var mode = !string.IsNullOrWhiteSpace(_config.AiMode) ? _config.AiMode : Environment.GetEnvironmentVariable("LIDARR_AI_MODE") ?? "Review";
            if (!mode.Equals("Review", StringComparison.OrdinalIgnoreCase) && !mode.Equals("Automatic", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("LIDARR_AI_MODE must be Review or Automatic");
            }

            var settings = new AiSettings
            {
                BaseUrl = !string.IsNullOrWhiteSpace(_config.AiBaseUrl) ? _config.AiBaseUrl : Environment.GetEnvironmentVariable("LIDARR_AI_BASE_URL"),
                Model = !string.IsNullOrWhiteSpace(_config.AiModel) ? _config.AiModel : Environment.GetEnvironmentVariable("LIDARR_AI_MODEL"),
                ApiKey = Environment.GetEnvironmentVariable("LIDARR_AI_API_KEY"),
                ReasoningEffort = Environment.GetEnvironmentVariable("LIDARR_AI_REASONING_EFFORT") ?? "none",
                MaxOutputTokens = ParseInt("LIDARR_AI_MAX_OUTPUT_TOKENS", 4096),
                Automatic = mode.Equals("Automatic", StringComparison.OrdinalIgnoreCase),
                ApproveRecordingMatches = _config.AiApproveRecordingMatches,
                TimeoutSeconds = ParseInt("LIDARR_AI_TIMEOUT_SECONDS", 180),
                MinimumConfidence = ParseDouble("LIDARR_AI_MIN_CONFIDENCE", 0.95),
                MaxRequestCharacters = ParseInt("LIDARR_AI_MAX_REQUEST_CHARACTERS", 180000),
                StageRequestCharacters = ParseInt("LIDARR_AI_STAGE_CHARACTERS", 18000),
                StageFileCount = ParseInt("LIDARR_AI_STAGE_FILES", 8)
            };
            if (_config.IsDefined("AiConfidencePercent") || _config.IsDefined("LmStudioConfidencePercent"))
            {
                settings.MinimumConfidence = _config.AiConfidencePercent / 100.0;
            }

            settings.Validate();
            return settings;
        }

        private static int ParseInt(string variable, int fallback)
        {
            var raw = Environment.GetEnvironmentVariable(variable);
            if (string.IsNullOrWhiteSpace(raw))
            {
                return fallback;
            }

            return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result)
                ? result
                : throw new ArgumentException($"Invalid {variable} value '{raw}'; expected a whole number");
        }

        private static double ParseDouble(string variable, double fallback)
        {
            var raw = Environment.GetEnvironmentVariable(variable);
            if (string.IsNullOrWhiteSpace(raw))
            {
                return fallback;
            }

            return double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var result)
                ? result
                : throw new ArgumentException($"Invalid {variable} value '{raw}'; expected a decimal number");
        }
    }
}
