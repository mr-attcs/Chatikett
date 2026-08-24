public static class GeminiResponseParser
{
    public static string ExtractText(GeminiResponse? response)
    {
        return response?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text?.Trim()
                ?? string.Empty;
    }
}