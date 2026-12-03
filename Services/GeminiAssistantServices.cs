
using ClinicManagement.DTOs;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using System.Text.Json;

namespace ClinicManagement.Services
{
    public class GeminiAssistantServices
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GeminiAssistantServices(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }

        // tekrar istek gönderme 
        private async Task<HttpResponseMessage> SendGeminiRequestAsync(
            HttpClient client,
            string model,
            object requestBody,
            CancellationToken cancellationToken)
        {
            for (int retry = 0; retry < 3; retry++)
            {
                var response = await client.PostAsJsonAsync(
                    $"v1beta/models/{model}:generateContent",
                    requestBody,
                    cancellationToken);

                // Başarılıysa veya 503 dışında bir hata geldiyse dön.
                if (response.IsSuccessStatusCode ||
                    (int)response.StatusCode != 503 ||
                    retry == 2)
                {
                    return response;
                }

                response.Dispose();

                // 1 saniye, ardından 2 saniye bekle.
                await Task.Delay(
                    TimeSpan.FromSeconds(Math.Pow(2, retry)),
                    cancellationToken);
            }

            throw new InvalidOperationException("Gemini isteği tamamlanamadı.");
        }

        public async Task<string> SendMessageAsync(
            string message,
            List<AssistantChatHistoryDto> history,
            CancellationToken cancellationToken = default)
        {
            string model = _configuration["Gemini:Model"]
                ?? "gemini-3.8-flash";

            string mcpEndpoint = _configuration["Mcp:Endpoint"]
                ?? throw new InvalidOperationException(
                    "MCP endpoint bulunamadı.");

            Uri mcpUri = new(mcpEndpoint);

            // Kullanıcının Cookie bilgisini aynı uygulamanın
            // MCP endpoint'ine aktar.
            var headers = new Dictionary<string, string>();

            var httpContext = _httpContextAccessor.HttpContext;

            if (httpContext != null)
            {
                string cookie = httpContext.Request.Headers["Cookie"]
                    .ToString();

                if (!string.IsNullOrWhiteSpace(cookie))
                {
                    Uri currentOrigin = new(
                        $"{httpContext.Request.Scheme}://{httpContext.Request.Host}");

                    bool sameOrigin = Uri.Compare(
                        currentOrigin,
                        mcpUri,
                        UriComponents.SchemeAndServer,
                        UriFormat.SafeUnescaped,
                        StringComparison.OrdinalIgnoreCase) == 0;

                    if (!sameOrigin)
                    {
                        throw new InvalidOperationException(
                            "Kullanıcı Cookie bilgisi farklı bir adrese aktarılamaz.");
                    }

                    headers["Cookie"] = cookie;
                }
            }

            // MCP Client bağlantısı.
            var transport = new HttpClientTransport(
                new HttpClientTransportOptions
                {
                    Endpoint = mcpUri,
                    TransportMode = HttpTransportMode.StreamableHttp,
                    AdditionalHeaders = headers
                });

            await using var mcpClient =
                await McpClient.CreateAsync(transport);

            // MCP araçlarını keşfet.
            var discoveredTools =
                await mcpClient.ListToolsAsync(
                    cancellationToken: cancellationToken);

            // Kullanılmasına izin verilen dört araç.
            var allowedToolNames = new[]
            {
                "klinik_hizmetleri",
                "uygun_saatler",
                "randevu_olustur",
                "veteriner_ile_randevu_olustur"
            };

            var allowedTools = discoveredTools
                .Where(x => allowedToolNames.Contains(x.Name))
                .ToList();

            if (!allowedTools.Any())
                throw new InvalidOperationException(
                    "MCP araçları bulunamadı.");

            // MCP şemalarını Gemini Function Declaration formatına aktar.
            var functionDeclarations = allowedTools.Select(tool =>
                new Dictionary<string, object?>
                {
                    ["name"] = tool.Name,
                    ["description"] = tool.Description,
                    ["parametersJsonSchema"] = tool.JsonSchema
                }).ToArray();

            // Konuşma geçmişini Gemini formatına dönüştür.
            var contents = new List<object>();

            foreach (var item in history.TakeLast(12))
            {
                if (string.IsNullOrWhiteSpace(item.Content))
                    continue;

                if (item.Role != "user" &&
                    item.Role != "assistant")
                    continue;

                contents.Add(new
                {
                    role = item.Role == "assistant" ? "model" : "user",
                    parts = new[]
                    {
                        new { text = item.Content }
                    }
                });
            }

            contents.Add(new
            {
                role = "user",
                parts = new[]
                {
                    new { text = message }
                }
            });

            string today = DateTime.Now.ToString("yyyy-MM-dd");

            string systemInstruction = $"""
                Sen ClinicManagement veteriner kliniğinin dijital asistanısın.

                Bugünün tarihi: {today}

                Her zaman Türkçe cevap ver.

                KLİNİK VE HİZMET BİLGİLERİ:

                Kullanıcı klinikleri veya hizmetleri sorarsa
                klinik_hizmetleri aracını çağır.

                RANDEVU UYGUNLUK SORGULAMA:

                Kullanıcı uygun randevu saatlerini sorarsa:

                1. klinik_hizmetleri aracını çağır.
                2. Kullanıcının belirttiği klinik ve hizmet isimlerini
                   sonuçlarla eşleştir.
                3. Gerekli klinik ve hizmet ID değerlerini belirle.
                4. uygun_saatler aracını çağır.
                5. Sonuçları kullanıcıya aktar.

                RANDEVU OLUŞTURMA:

                Kullanıcı açıkça randevu oluşturmak isterse:

                1. Hayvanın adını öğren.
                2. Klinik adını öğren.
                3. Hizmetin adını öğren.
                4. Randevu tarihini öğren.
                5. Kullanıcı veteriner belirtmemişse
                   randevu_olustur aracını çağır.
                6. Kullanıcı belirli bir veteriner istemişse
                   veteriner_ile_randevu_olustur aracını çağır.
                7. Araç sonucunu kullanıcıya aktar.

                Randevu oluşturmak için gerekli bilgiler eksikse
                kullanıcıya sor. Bilgileri tahmin etme.

                Randevu oluşturma araçları klinik, hizmet ve veterineri
                isimleri üzerinden bulabilir. Gerekli ID değerlerini
                senin üretmene gerek yoktur.

                Bir kullanıcı yalnızca uygun saatleri soruyorsa
                kendiliğinden randevu oluşturma.

                Araç başarılı sonuç döndürmedikçe randevunun
                oluşturulduğunu söyleme.

                Randevu talebi oluşturulduğunda bunun veteriner
                onayı beklediğini belirt.

                Veritabanından gelmeyen klinik, hizmet, veteriner
                veya uygun saat bilgisi uydurma.

                Kullanıcıya kısa, doğal ve anlaşılır cevaplar ver.
                """;

            var requestBody = new
            {
                systemInstruction = new
                {
                    parts = new[]
                    {
                        new { text = systemInstruction }
                    }
                },

                contents,

                tools = new[]
                {
                    new
                    {
                        functionDeclarations
                    }
                },

                toolConfig = new
                {
                    functionCallingConfig = new
                    {
                        mode = "AUTO"
                    }
                }
            };

            var geminiClient =
                _httpClientFactory.CreateClient("Gemini");

            // Gemini ve MCP arasında araç çağrı döngüsü.
            for (int attempt = 0; attempt < 3; attempt++)
            {
                using var response = await SendGeminiRequestAsync(
                    geminiClient,
                    model,
                    requestBody,
                    cancellationToken);

                string responseBody =
                    await response.Content.ReadAsStringAsync(
                        cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException(
                        $"Gemini API hatası: {(int)response.StatusCode} - {responseBody}");
                }

                using var document = JsonDocument.Parse(responseBody);

                if (!document.RootElement.TryGetProperty(
                        "candidates", out var candidates) ||
                    candidates.GetArrayLength() == 0)
                {
                    return "Asistandan bir yanıt alınamadı.";
                }

                var modelContent = candidates[0]
                    .GetProperty("content");

                var parts = modelContent.GetProperty("parts");

                var functionCalls = new List<JsonElement>();

                foreach (var part in parts.EnumerateArray())
                {
                    if (part.TryGetProperty(
                            "functionCall", out var functionCall))
                    {
                        functionCalls.Add(functionCall.Clone());
                    }
                }

                // Model doğrudan metin cevabı verdiyse döndür.
                if (!functionCalls.Any())
                {
                    var textParts = parts
                        .EnumerateArray()
                        .Where(x => x.TryGetProperty("text", out _))
                        .Select(x => x.GetProperty("text").GetString());

                    return string.Join("\n", textParts);
                }

                // Modelin araç çağrısı içeren mesajını geçmişe ekle.
                contents.Add(modelContent.Clone());

                var functionResponseParts = new List<object>();

                foreach (var functionCall in functionCalls)
                {
                    string toolName =
                        functionCall.GetProperty("name").GetString()
                        ?? string.Empty;

                    var selectedTool = allowedTools
                        .FirstOrDefault(x => x.Name == toolName);

                    if (selectedTool == null)
                    {
                        throw new InvalidOperationException(
                            "İzin verilmeyen MCP aracı çağrıldı.");
                    }

                    var arguments = new Dictionary<string, object?>();

                    if (functionCall.TryGetProperty(
                            "args", out var args))
                    {
                        foreach (var property in args.EnumerateObject())
                        {
                            arguments[property.Name] =
                                property.Value.Clone();
                        }
                    }

                    // MCP aracı burada gerçekten çalıştırılıyor.
                    var toolResult = await mcpClient.CallToolAsync(
                        toolName,
                        arguments,
                        cancellationToken: cancellationToken
                    );

                    string toolText = string.Join(
                        "\n",
                        toolResult.Content
                            .OfType<TextContentBlock>()
                            .Select(x => x.Text)
                    );

                    // Araç sonucunu Gemini'ye geri gönder.
                    var functionResponse = new Dictionary<string, object?>
                    {
                        ["name"] = toolName,
                        ["response"] = new
                        {
                            result = toolText
                        }
                    };

                    if (functionCall.TryGetProperty(
                            "id", out var callId))
                    {
                        functionResponse["id"] = callId.GetString();
                    }

                    functionResponseParts.Add(new
                    {
                        functionResponse
                    });
                }

                // Araç sonuçlarını tek kullanıcı mesajında gönder.
                contents.Add(new
                {
                    role = "user",
                    parts = functionResponseParts
                });
            }

            return "Asistan araç işlemlerini tamamladı ancak son yanıtı oluşturamadı.";
        }
    }
}
