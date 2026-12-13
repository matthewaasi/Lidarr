using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace NzbDrone.Core.MediaFiles.TrackImport.Identification
{
    public class AiContextException : Exception
    {
        public AiContextException()
            : base("The AI server rejected a request exceeding its available context")
        {
        }
    }

    public interface IAiClient
    {
        JObject Complete(JObject payload, AiSettings settings);
    }

    public class AiClient : IAiClient
    {
        private static readonly SemaphoreSlim InferenceGate = new SemaphoreSlim(1, 1);
        private static readonly HttpClient Client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, CheckCertificateRevocationList = true })
        {
            Timeout = Timeout.InfiniteTimeSpan,
            MaxResponseContentBufferSize = 2 * 1024 * 1024
        };

        public JObject Complete(JObject payload, AiSettings settings)
        {
            settings.Validate();
            using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(settings.TimeoutSeconds));
            InferenceGate.Wait(cancellation.Token);
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, settings.BaseUrl.TrimEnd('/') + "/chat/completions");
                request.Content = new StringContent(payload.ToString(Formatting.None), Encoding.UTF8, "application/json");
                if (!string.IsNullOrWhiteSpace(settings.ApiKey))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.ApiKey);
                }

                using var response = Client.SendAsync(request, HttpCompletionOption.ResponseContentRead, cancellation.Token).GetAwaiter().GetResult();
                if (!response.IsSuccessStatusCode)
                {
                    var status = (int)response.StatusCode;
                    if (status == 400 || status == 413)
                    {
                        var error = response.Content.ReadAsStringAsync(cancellation.Token).GetAwaiter().GetResult();
                        if (error.Contains("context", StringComparison.OrdinalIgnoreCase) ||
                            error.Contains("too long", StringComparison.OrdinalIgnoreCase) ||
                            error.Contains("token limit", StringComparison.OrdinalIgnoreCase) ||
                            error.Contains("reduce the length", StringComparison.OrdinalIgnoreCase))
                        {
                            throw new AiContextException();
                        }
                    }

                    // Do not include server response bodies, which can contain credentials or full prompts.
                    throw new HttpRequestException($"The AI server returned HTTP {status}");
                }

                return JObject.Parse(response.Content.ReadAsStringAsync(cancellation.Token).GetAwaiter().GetResult());
            }
            finally
            {
                InferenceGate.Release();
            }
        }
    }
}
