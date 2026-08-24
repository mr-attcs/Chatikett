public class BarcodeURLBuilderTests
{
    [Fact]
    public void Build_ContainsBaseURLAndCode128()
    {
        var url = BarcodeURLBuilder.Build("ABC-123");

        Assert.StartsWith("https://barcode.tec-it.com/barcode.ashx", url);
        Assert.Contains("code=Code128", url);
    }

    [Fact]
    public void Build_URLEncodesSpecialCharacters()
    {
        var url = BarcodeURLBuilder.Build("A B&C");

        Assert.Contains("data=A%20B%26C", url);
    }

    [Fact]
    public void Build_HandlesEmptyString()
    {
        var url = BarcodeURLBuilder.Build("");

        Assert.Contains("data=&", url);
    }


}