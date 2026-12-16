using Lidarr.Http.REST;
using NzbDrone.Core.Configuration;

namespace Lidarr.Api.V1.Config
{
    public class MetadataProviderConfigResource : RestResource
    {
        public string MetadataSource { get; set; }
        public WriteAudioTagsType WriteAudioTags { get; set; }
        public int? RetagWorkers { get; set; }
        public bool ScrubAudioTags { get; set; }
        public bool EmbedCoverArt { get; set; }
    }

    public static class MetadataProviderConfigResourceMapper
    {
        public static MetadataProviderConfigResource ToResource(IConfigService model)
        {
            return new MetadataProviderConfigResource
            {
                MetadataSource = model.MetadataSource,
                WriteAudioTags = model.WriteAudioTags,
                RetagWorkers = model.RetagWorkers,
                ScrubAudioTags = model.ScrubAudioTags,
                EmbedCoverArt = model.EmbedCoverArt,
            };
        }
    }
}
