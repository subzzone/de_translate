using de_translate.Translation.Ai;

namespace de_translate.Tests;

public class AiPromptTests
{
    [Theory]
    [InlineData("es", "Spanish (Spain)")]
    [InlineData("ES", "Spanish (Spain)")]
    [InlineData("pt-BR", "Portuguese (Brazil)")]
    [InlineData("xx", "the language with the code \"xx\"")]
    public void Asks_for_the_chosen_language(string language, string name)
    {
        Assert.Contains($"into {name}.", AiPrompt.For(language));
    }

    [Fact]
    public void Leaves_no_gaps_without_filling()
    {
        Assert.DoesNotContain("{{", AiPrompt.For("es"));
    }
}
