using System;
using System.Globalization;
using FluentValidation;
using Lidarr.Http;
using Lidarr.Http.REST;
using Lidarr.Http.REST.Attributes;
using Microsoft.AspNetCore.Mvc;
using NzbDrone.Core.Configuration;

namespace Lidarr.Api.V1.Config
{
    public class IdentificationConfigResource : RestResource
    {
        public string MatchingEngine { get; set; }
        public string ManualMatchingEngine { get; set; }
        public int OriginalAlbumMatchPercent { get; set; }
        public int OriginalTrackMatchPercent { get; set; }
        public string AiBaseUrl { get; set; }
        public string AiModel { get; set; }
        public string AiMode { get; set; }
        public int AiConfidencePercent { get; set; }
        public bool? AiApproveRecordingMatches { get; set; }
    }

    [V1ApiController("config/identification")]
    public class IdentificationConfigController : ConfigController<IdentificationConfigResource>
    {
        public IdentificationConfigController(IConfigService config)
            : base(config)
        {
            SharedValidator.RuleFor(x => x.MatchingEngine).Must(x => x == "Original" || x == "Ai" || x == "Hybrid");
            SharedValidator.RuleFor(x => x.ManualMatchingEngine).Must(x => x is null or "Inherit" or "Original" or "Ai" or "Hybrid");
            SharedValidator.RuleFor(x => x.OriginalAlbumMatchPercent).InclusiveBetween(1, 100);
            SharedValidator.RuleFor(x => x.OriginalTrackMatchPercent).InclusiveBetween(1, 100);
            SharedValidator.RuleFor(x => x.AiConfidencePercent).InclusiveBetween(1, 100);
            SharedValidator.RuleFor(x => x.AiMode).Must(x => x == "Review" || x == "Automatic");
            SharedValidator.RuleFor(x => x.AiBaseUrl).Must(x => Uri.TryCreate(x, UriKind.Absolute, out var uri) &&
                (uri.Scheme == "http" || uri.Scheme == "https") && string.IsNullOrEmpty(uri.UserInfo) && string.IsNullOrEmpty(uri.Query) && string.IsNullOrEmpty(uri.Fragment))
                .When(x => x.MatchingEngine != "Original" || (x.ManualMatchingEngine ?? config.ManualMatchingEngine) is "Ai" or "Hybrid");
            SharedValidator.RuleFor(x => x.AiModel).NotEmpty().When(x => x.MatchingEngine != "Original" || (x.ManualMatchingEngine ?? config.ManualMatchingEngine) is "Ai" or "Hybrid");
        }

        protected override IdentificationConfigResource ToResource(IConfigService model)
        {
            var confidence = Environment.GetEnvironmentVariable("LIDARR_AI_MIN_CONFIDENCE");
            return new IdentificationConfigResource
            {
                MatchingEngine = model.MatchingEngine,
                ManualMatchingEngine = model.ManualMatchingEngine,
                OriginalAlbumMatchPercent = model.OriginalAlbumMatchPercent,
                OriginalTrackMatchPercent = model.OriginalTrackMatchPercent,

                // No vendor-specific default; any OpenAI-compatible endpoint works.
                AiBaseUrl = string.IsNullOrWhiteSpace(model.AiBaseUrl) ? Environment.GetEnvironmentVariable("LIDARR_AI_BASE_URL") ?? string.Empty : model.AiBaseUrl,
                AiModel = string.IsNullOrWhiteSpace(model.AiModel) ? Environment.GetEnvironmentVariable("LIDARR_AI_MODEL") ?? string.Empty : model.AiModel,
                AiMode = string.IsNullOrWhiteSpace(model.AiMode) ? Environment.GetEnvironmentVariable("LIDARR_AI_MODE") ?? "Review" : model.AiMode,
                AiApproveRecordingMatches = model.AiApproveRecordingMatches,
                AiConfidencePercent = model.IsDefined("AiConfidencePercent") || !double.TryParse(confidence, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
                    ? model.AiConfidencePercent : (int)Math.Round(value * 100)
            };
        }

        [RestPutById]
        public override ActionResult<IdentificationConfigResource> SaveConfig([FromBody] IdentificationConfigResource resource)
        {
            // Explicitly saving the default 95 must also override a different Docker confidence value.
            _configService.AiConfidencePercent = resource.AiConfidencePercent;
            return base.SaveConfig(resource);
        }
    }
}
