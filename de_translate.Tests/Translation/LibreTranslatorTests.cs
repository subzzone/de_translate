using System.Net;
using System.Text;
using de_translate.Translation;
using Newtonsoft.Json.Linq;

namespace de_translate.Tests;

public class LibreTranslatorTests
{
    private readonly FakeServer _server = new();

    [Fact]
    public void Translates_and_keeps_the_order()
    {
        Assert.Equal(["[es] One", "[es] 你好", "[es] Two"], Translate("One", "你好", "Two"));
    }

    [Fact]
    public void Sends_each_language_separately_because_a_map_can_mix_them()
    {
        Translate("One", "大门打开了", "ドアが開いた", "문이 열렸다", "Two");

        Assert.Equal(["auto", "zh", "ja", "ko"], _server.Requests.Select(r => (string?)r["source"]));
        Assert.Equal(["One", "Two"], _server.Requests[0]["q"]!.Select(q => (string?)q));
        Assert.All(_server.Requests, r => Assert.Equal("es", (string?)r["target"]));
    }

    [Fact]
    public void Splits_a_big_map_in_several_requests()
    {
        var texts = Enumerable.Range(1, 120).Select(i => $"Text {i}").ToArray();

        Assert.Equal(texts.Select(t => $"[es] {t}"), Translate(texts));
        Assert.Equal(3, _server.Requests.Count);
    }

    [Fact]
    public void Says_what_LibreTranslate_answers_when_it_fails()
    {
        _server.Error = "ko is not supported";

        var error = Assert.Throws<InvalidOperationException>(() => Translate("문이 열렸다"));

        Assert.Contains("ko is not supported", error.Message);
    }

    private IReadOnlyList<string> Translate(params string[] texts) =>
        new LibreTranslator("es", new HttpClient(_server) { BaseAddress = new Uri("http://fake") }).Translate(texts);

    private class FakeServer : HttpMessageHandler
    {
        public List<JObject> Requests { get; } = [];
        public string? Error { get; set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken stop)
        {
            var body = JObject.Parse(await request.Content!.ReadAsStringAsync(stop));
            Requests.Add(body);

            var answer = Error != null
                ? new JObject { ["error"] = Error }
                : new JObject { ["translatedText"] = new JArray(body["q"]!.Select(q => $"[es] {q}")) };

            return new HttpResponseMessage(Error != null ? HttpStatusCode.BadRequest : HttpStatusCode.OK)
            {
                Content = new StringContent(answer.ToString(), Encoding.UTF8, "application/json")
            };
        }
    }
}
