using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using de_translate.Translation.Ai;

namespace de_translate.Tests.Helpers;

public class FakeWeb(string answer, HttpStatusCode code = HttpStatusCode.OK) : HttpMessageHandler
{
    private HttpRequestMessage? _request;

    public int Requests { get; private set; }

    public JsonNode? Body { get; private set; }

    public string Url => _request!.RequestUri!.ToString();

    public string Header(string name) => _request!.Headers.GetValues(name).Single();

    // no waiting between retries
    public AiHttp ToAiHttp() => new(new HttpClient(this), TimeSpan.Zero);

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken stop)
    {
        Requests++;
        _request = request;
        Body = JsonNode.Parse(await request.Content!.ReadAsStringAsync(stop));

        return new HttpResponseMessage(code) { Content = new StringContent(answer, Encoding.UTF8, "application/json") };
    }
}
