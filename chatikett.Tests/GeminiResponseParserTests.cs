public class GeminiResponseParserTests
{
    [Fact]
    public void ExtractText_ReturnsTrimmedText_WhenResponseIsValid()
    {
        var response = new GeminiResponse
        {
            Candidates = new List<GeminiCandidate>
            {
                new GeminiCandidate
                {
                    Content = new GeminiContent
                    {
                        Parts = new List<GeminiPart> { new GeminiPart { Text = "  BIOAPFEL-1L  "} }
                    }
                }
            }
        };

        Assert.Equal("BIOAPFEL-1L", GeminiResponseParser.ExtractText(response));
    }

    [Fact]
    public void ExtractText_ReturnsEmptyString_WhenCandidatesIsNull()
    {
        var response = new GeminiResponse { Candidates = null };

        Assert.Equal(string.Empty, GeminiResponseParser.ExtractText(response));
    }

    [Fact]
    public void ExtractText_ReturnsEmptyString_WhenResponseIsNull()
    {
        Assert.Equal(string.Empty, GeminiResponseParser.ExtractText(null));   
    }

}