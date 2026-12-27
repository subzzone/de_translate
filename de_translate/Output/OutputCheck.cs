namespace de_translate.Output;

public static class OutputCheck
{
    private const int TestSize = 1024 * 1024;

    public static void EnsureWritable(string folder)
    {
        Directory.CreateDirectory(folder);

        var testFile = Path.Combine(folder, $".write-test-{Guid.NewGuid():N}");

        try
        {
            File.WriteAllBytes(testFile, new byte[TestSize]);
        }
        finally
        {
            File.Delete(testFile);
        }
    }
}