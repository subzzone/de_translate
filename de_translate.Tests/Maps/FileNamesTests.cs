using de_translate.Maps;

namespace de_translate.Tests;

public class FileNamesTests
{
    [Theory]
    [InlineData("ze_p_v_z")]
    [InlineData("554#entitylumpname")]
    [InlineData("map v1..2")]
    public void Accepts_the_names_of_real_maps(string name) => Assert.Equal(name, FileNames.Check(name));

    [Theory]
    [InlineData("../../evil")]
    [InlineData(@"..\..\evil")]
    [InlineData("/etc/evil")]
    [InlineData(@"C:\evil")]
    [InlineData("..")]
    [InlineData("")]
    public void A_map_cannot_write_outside_the_output_folder(string name) =>
        Assert.Throws<InvalidOperationException>(() => FileNames.Check(name));
}
