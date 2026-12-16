using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Chatbot.Models;

namespace Chatbot.Services
{
    /// <summary>
    /// Google Gemini API ile konuşur. API anahtarı koda yazılmaz; GEMINI_API_KEY ortam değişkeninden okunur.
    /// </summary>
    public class GeminiModel : ILanguageModel
    {
        public const string KeyVariable = "GEMINI_API_KEY";
        private const string UrlFormat = "https://generativelanguage.googleapis.com/v1beta/models/{0}:generateContent";

        // Bütün istekler için tek HttpClient kullanılır
        private static readonly HttpClient Client = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        public string Name => "gemini-flash-lite-latest";

        public async Task<string> GetReplyAsync(IReadOnlyList<ChatMessage> messages, CancellationToken token)
        {
            string json = JsonSerializer.Serialize(CreateRequest(messages), JsonOptions);
            using (var request = new HttpRequestMessage(HttpMethod.Post, string.Format(UrlFormat, Name)))
            {
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                // Anahtar adrese değil başlığa yazılır; böylece adres kayıtlarında görünmez
                request.Headers.Add("x-goog-api-key", ReadApiKey());

                try
                {
                    using (HttpResponseMessage response = await Client.SendAsync(request, token))
                    {
                        string body = await response.Content.ReadAsStringAsync(token);
                        if (!response.IsSuccessStatusCode) throw new ChatException(DescribeError(response.StatusCode, body));
                        return ParseReply(body);
                    }
                }
                catch (HttpRequestException ex)
                {
                    throw new ChatException("Sohbet servisine ulaşılamadı.\n\nİnternet bağlantınızı kontrol edin.", ex);
                }
                catch (TaskCanceledException ex) when (!token.IsCancellationRequested)
                {
                    throw new ChatException("Sohbet servisi zamanında yanıt vermedi. Biraz sonra tekrar deneyin.", ex);
                }
            }
        }

        private static GeminiRequest CreateRequest(IReadOnlyList<ChatMessage> messages)
        {
            return new GeminiRequest
            {
                Contents = messages.Select(m => new GeminiContent
                {
                    Role = m.Role == ChatRole.User ? "user" : "model",
                    Parts = new List<GeminiPart> { new GeminiPart { Text = m.Text } }
                }).ToList()
            };
        }

        private static string ParseReply(string body)
        {
            GeminiResponse response;
            try
            {
                response = JsonSerializer.Deserialize<GeminiResponse>(body, JsonOptions);
            }
            catch (JsonException ex)
            {
                throw new ChatException("Sohbet servisinden beklenmeyen bir cevap geldi.", ex);
            }

            List<GeminiPart> parts = response?.Candidates?.FirstOrDefault()?.Content?.Parts;
            string text = parts == null ? "" : string.Concat(parts.Select(p => p.Text)).Trim();
            // Güvenlik filtresi devreye girerse cevap metinsiz gelir
            if (text.Length == 0) throw new ChatException("Bot bu mesaja yanıt vermedi. Mesajı farklı bir şekilde yazmayı deneyin.");
            return text;
        }

        private static string DescribeError(HttpStatusCode status, string body)
        {
            int code = (int)status;
            if (code == 401 || code == 403 || body.Contains("API_KEY_INVALID"))
                return "API anahtarı kabul edilmedi.\n\n" + KeyVariable + " ortam değişkenindeki anahtarı kontrol edin.";
            if (code == 429) return "Ücretsiz kullanım sınırına ulaşıldı. Bir süre bekleyip tekrar deneyin.";
            if (code >= 500) return "Sohbet servisi şu anda çok yoğun. Biraz sonra tekrar deneyin.";
            return "Sohbet servisi isteği kabul etmedi (HTTP " + code + ").";
        }

        /// <summary>
        /// Programın ortamında yoksa kullanıcının kayıtlı değişkenlerine de bakar; böylece anahtar
        /// yeni kaydedildiyse Visual Studio'yu yeniden başlatmak gerekmez.
        /// </summary>
        private static string ReadApiKey()
        {
            string key = Environment.GetEnvironmentVariable(KeyVariable);
            if (string.IsNullOrWhiteSpace(key))
                key = Environment.GetEnvironmentVariable(KeyVariable, EnvironmentVariableTarget.User);
            if (string.IsNullOrWhiteSpace(key))
                throw new ChatException("Gemini API anahtarı bulunamadı.\n\nAnahtarı " + KeyVariable +
                                        " ortam değişkenine kaydedin (adımlar README dosyasında).");
            return key.Trim();
        }
    }
}
