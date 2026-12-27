using de_translate.Translation;

namespace de_translate.Tests;

public class ApiKeyTests
{
    // made-up name, so it never touches a real key
    private const string Name = "DE_TRANSLATE_TEST_KEY";

    [Fact]
    public void Reads_the_key_from_the_env_file()
    {
        var file = Path.GetFullPath(".env");
        File.WriteAllText(file, $"{Name}=abc123\n");

        try
        {
            Assert.Equal("abc123", ApiKey.Read(Name));
        }
        finally
        {
            File.Delete(file);
            Environment.SetEnvironmentVariable(Name, null);
        }
    }

    [Fact]
    public void Says_which_key_is_missing()
    {
        var error = Assert.Throws<InvalidOperationException>(() => ApiKey.Read($"{Name}_MISSING"));

        Assert.Contains($"{Name}_MISSING", error.Message);
        Assert.Contains(".env", error.Message);
    }
}
