public class GeminiRequest
{
    public List<GeminiContent> Contents { get; set; } = new();
    public GeminiSystemInstruction? SystemInstruction { get; set; }
}

public class GeminiSystemInstruction
{
    public List<GeminiPart> Parts { get; set; } = new();
}

public class GeminiContent
{
    public List<GeminiPart> Parts { get; set; } = new();
}

public class GeminiPart
{
    public String Text { get; set; } = string.Empty;
}

public class GeminiResponse
{
    public List<GeminiCandidate>? Candidates { get; set; }
}

public class GeminiCandidate
{
    public GeminiContent? Content { get; set; }
}

