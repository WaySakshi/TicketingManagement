using Google.Apis.Auth.OAuth2;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using TicketingBusiness.FcmService;

namespace Ticketing.FcmService
{
    public class FcmService : IFcmService
    {
        private readonly HttpClient _httpClient;
        private readonly string _serviceAccountsDir;
        private const string DefaultFcmProject = "wayinfoerp";

    public FcmService(HttpClient httpClient, string serviceAccountsDir)
    {
        _httpClient = httpClient;
        _serviceAccountsDir = serviceAccountsDir;
    }

        private async Task<string> GetAccessTokenAsync(string serviceAccountPath)
        {
            await using var stream = new FileStream(serviceAccountPath, FileMode.Open, FileAccess.Read);

            var credential = GoogleCredential.FromStream(stream)
                .CreateScoped(new[]
                {
                    "https://www.googleapis.com/auth/firebase.messaging",
                    "https://www.googleapis.com/auth/cloud-platform"
                });

            if (credential.UnderlyingCredential is ServiceAccountCredential sac)
            {
                return await sac.GetAccessTokenForRequestAsync();
            }

            throw new InvalidOperationException("Unable to obtain access token.");
        }

        public async Task<bool> SendPushNotificationAsync(
            string target,
            string title,
            string body,
            IDictionary<string, string>? data = null,
            bool isTopic = false,
            string? projectId = null)
        {
            try
            {
                var project = string.IsNullOrWhiteSpace(projectId)
                    ? DefaultFcmProject
                    : projectId;

                var serviceAccountPath =
                    Path.Combine(_serviceAccountsDir, $"{project}.json");

                if (!File.Exists(serviceAccountPath))
                {
                    Console.WriteLine($"❌ Service account not found: {serviceAccountPath}");
                    return false;
                }

                var accessToken = await GetAccessTokenAsync(serviceAccountPath);

                var url =
                    $"https://fcm.googleapis.com/v1/projects/{project}/messages:send";

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);

                var message = new Dictionary<string, object?>
                {
                    ["message"] = new Dictionary<string, object?>
                    {
                        [isTopic ? "topic" : "token"] =
                            isTopic && target.StartsWith("/topics/")
                                ? target.Substring(8)
                                : target,

                        ["notification"] = new Dictionary<string, string>
                        {
                            ["title"] = title ?? "",
                            ["body"] = body ?? ""
                        }
                    }
                };

                if (data?.Any() == true)
                {
                    ((Dictionary<string, object?>)message["message"]!)["data"] =
                        data.ToDictionary(k => k.Key, v => v.Value ?? "");
                }

                var json = JsonConvert.SerializeObject(message);
                var content =
                    new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(url, content);
                var responseText = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("✅ FCM sent successfully");
                    return true;
                }

                Console.WriteLine($"❌ FCM error: {response.StatusCode} - {responseText}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception: {ex.Message}");
                return false;
            }
        }
    }
}
