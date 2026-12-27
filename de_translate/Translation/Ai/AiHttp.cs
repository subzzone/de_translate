using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;

namespace de_translate.Translation.Ai;

public class AiHttp(HttpClient http, TimeSpan firstWait)
{
    private const int Tries = 4;

    public static AiHttp Create() =>
        new(new HttpClient { Timeout = TimeSpan.FromMinutes(10) }, TimeSpan.FromSeconds(15));

    public JsonNode Post(string name, string url, string keyHeader, string key, JsonObject body, params (string, string)[] headers)
    {
        for (var tried = 1; ; tried++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = JsonContent.Create(body) };
            request.Headers.Add(keyHeader, key);
            foreach (var (header, value) in headers) request.Headers.Add(header, value);

            using var response = http.SendAsync(request).GetAwaiter().GetResult();
            var text = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

            if (response.IsSuccessStatusCode)
                return JsonNode.Parse(text) ?? throw new InvalidOperationException($"{name}: empty answer.");

            if (!IsBusy(response.StatusCode) || tried == Tries)
                throw new InvalidOperationException($"{name} ({(int)response.StatusCode}): {ErrorIn(text)}");

            Thread.Sleep(firstWait * tried);
        }
    }

    private static bool IsBusy(HttpStatusCode code) => code == HttpStatusCode.TooManyRequests || (int)code >= 500;

    private static string ErrorIn(string text)
    {
        try
        {
            return (string?)JsonNode.Parse(text)?["error"]?["message"] ?? "unknown error";
        }
        catch (Exception)
        {
            return "unknown error";
        }
    }
}
