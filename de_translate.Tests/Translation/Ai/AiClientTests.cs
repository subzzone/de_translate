using System.Net;
using de_translate.Tests.Helpers;
using de_translate.Translation.Ai;

namespace de_translate.Tests;

public class AiClientTests
{
    [Fact]
    public void Gemini_receives_the_request_in_its_format()
    {
        var web = new FakeWeb("""{ "candidates": [{ "content": { "parts": [{ "text": "{}" }] } }] }""");

        new GeminiClient(web.ToAiHttp(), "KEY", "model-x").Ask("the rules", "the texts", []);

        Assert.EndsWith("/models/model-x:generateContent", web.Url);
        Assert.Equal("KEY", web.Header("x-goog-api-key"));
        Assert.Equal("the rules", (string?)web.Body!["systemInstruction"]!["parts"]![0]!["text"]);
        Assert.Equal("the texts", (string?)web.Body["contents"]![0]!["parts"]![0]!["text"]);
    }

    [Fact]
    public void Gemini_gives_the_answer_without_its_thoughts()
    {
        var web = new FakeWeb("""
            { "candidates": [{ "content": { "parts": [{ "text": "hmm", "thought": true }, { "text": "the answer" }] } }] }
            """);

        Assert.Equal("the answer", new GeminiClient(web.ToAiHttp(), "KEY", "model-x").Ask("", "", []));
    }

    [Fact]
    public void Gemini_says_why_it_does_not_answer()
    {
        var web = new FakeWeb("""{ "candidates": [{ "finishReason": "SAFETY" }] }""");
        var gemini = new GeminiClient(web.ToAiHttp(), "KEY", "model-x");

        var error = Assert.Throws<InvalidOperationException>(() => gemini.Ask("", "", []));

        Assert.Contains("SAFETY", error.Message);
    }

    [Fact]
    public void Claude_receives_the_request_in_its_format()
    {
        var web = new FakeWeb("""{ "stop_reason": "end_turn", "content": [{ "type": "text", "text": "{}" }] }""");

        new ClaudeClient(web.ToAiHttp(), "KEY", "model-x").Ask("the rules", "the texts", []);

        Assert.Equal("https://api.anthropic.com/v1/messages", web.Url);
        Assert.Equal("KEY", web.Header("x-api-key"));
        Assert.Equal("model-x", (string?)web.Body!["model"]);
        Assert.Equal("the rules", (string?)web.Body["system"]);
        Assert.Equal("the texts", (string?)web.Body["messages"]![0]!["content"]);
    }

    [Fact]
    public void Claude_gives_the_answer_without_its_thoughts()
    {
        var web = new FakeWeb("""
            {
              "stop_reason": "end_turn",
              "content": [{ "type": "thinking", "thinking": "hmm" }, { "type": "text", "text": "the answer" }]
            }
            """);

        Assert.Equal("the answer", new ClaudeClient(web.ToAiHttp(), "KEY", "model-x").Ask("", "", []));
    }

    [Fact]
    public void Claude_does_not_accept_an_answer_cut_in_half()
    {
        var web = new FakeWeb("""{ "stop_reason": "max_tokens", "content": [] }""");
        var claude = new ClaudeClient(web.ToAiHttp(), "KEY", "model-x");

        var error = Assert.Throws<InvalidOperationException>(() => claude.Ask("", "", []));

        Assert.Contains("max_tokens", error.Message);
    }

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests, 4)]
    [InlineData(HttpStatusCode.ServiceUnavailable, 4)]
    [InlineData(HttpStatusCode.Unauthorized, 1)]
    public void Tries_again_only_when_the_ai_is_busy(HttpStatusCode code, int requests)
    {
        var web = new FakeWeb("""{ "error": { "message": "the reason" } }""", code);
        var gemini = new GeminiClient(web.ToAiHttp(), "KEY", "model-x");

        Assert.Throws<InvalidOperationException>(() => gemini.Ask("", "", []));

        Assert.Equal(requests, web.Requests);
    }

    [Fact]
    public void The_error_says_the_reason_but_never_the_key()
    {
        var web = new FakeWeb("""{ "error": { "message": "the reason" } }""", HttpStatusCode.Unauthorized);
        var gemini = new GeminiClient(web.ToAiHttp(), "SECRET", "model-x");

        var error = Assert.Throws<InvalidOperationException>(() => gemini.Ask("", "", []));

        Assert.Contains("the reason", error.Message);
        Assert.DoesNotContain("SECRET", error.ToString());
    }
}
