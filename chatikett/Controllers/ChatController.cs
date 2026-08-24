using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

public class ChatController : Controller
{

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _config;

    public ChatController(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _httpClientFactory = httpClientFactory;
        _config = config;
    }

    public IActionResult Index()
    {
        return View();
    }


    [HttpPost]
    public async Task<IActionResult> GenerateBarcode([FromBody] ChatRequest request)
    {
        var client = _httpClientFactory.CreateClient();

        var barcodeValue = await GetBarcodeStringFromGemini(client, request.Message);

        if (string.IsNullOrWhiteSpace(barcodeValue))
        {
            return Json(new BarcodeResponse { BarcodeValue = "Fehler. Keine Gültige Antwort von Gemini" });
        }

        var barcodeUrl = BarcodeURLBuilder.Build(barcodeValue);

        var imageBytes = await client.GetByteArrayAsync(barcodeUrl);
        var base64Image = Convert.ToBase64String(imageBytes);

        return Json(new BarcodeResponse
        {
            ImageBase64 = base64Image,
            BarcodeValue = barcodeValue
        });
    }

    [HttpPost]
    private async Task<String> GetBarcodeStringFromGemini(HttpClient client, string userMessage)
    {
        var apiKey = _config["Gemini:ApiKey"];
        var model = "gemini-3.5-flash";

        var geminiRequest = new GeminiRequest
        {
            SystemInstruction = new GeminiSystemInstruction
            {
                Parts = new List<GeminiPart>
                {
                    new GeminiPart { Text = "Extrahiere aus dem Userinput einen kurzen Text (max. 50 Zeichen. " +
                    "nur Buchstaben, Zahlen, Bindestriche), der sich als Code182-Barcode " +
                    "encodieren lässt. Wandle Volumenangaben (1.5L, 1,5L, 2L, usw.) in ML um (1.5L = 1500)." +
                    "Lasse das Kürzel für die Einheit aber weg. Das Format ist 'Herstellerkürzel-Produktname-Menge in ml-Verpackung-Gebindegröße' " + 
                    "Achte bei der Gebindegröße, dass du nach der jeweiligen Zahl ohne Abstand 'ER' hinzufügst(24ER, 6ER, usw). " + 
                    "Achte beim Produktnamen und beim Herstellerkürzel darauf, dass du einen Abgleich zu einem realen Produkt findest, damit hier keine Fehler passieren." +
                    "Antworte AUSSCHLIESSLICH mit diesem Text, ohne Anführungszeichen, ohne Erklärung, ohne Markdown."}
                }
            },
            Contents = new List<GeminiContent>
            {
                new GeminiContent
                {
                    Parts = new List<GeminiPart> { new GeminiPart { Text = userMessage } }
                }
            }
        };

        var json = JsonSerializer.Serialize(geminiRequest, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post,
            $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent");
        httpRequest.Headers.Add("x-goog-api-key", apiKey);
        httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.SendAsync(httpRequest);
        response.EnsureSuccessStatusCode();

        var responseBody = await response.Content.ReadAsStringAsync();
        var geminiResponse = JsonSerializer.Deserialize<GeminiResponse>(responseBody, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return GeminiResponseParser.ExtractText(geminiResponse);
    }

}