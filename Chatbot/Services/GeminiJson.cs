using System.Collections.Generic;

namespace Chatbot.Services
{
    // Gemini API'nin istek ve cevap JSON'unun C# karşılıkları (yalnızca kullanılan alanlar).
    // İstek:  { "systemInstruction": { "parts": [ ... ] },
    //           "contents": [ { "role": "user", "parts": [ { "text": "..." } ] } ] }
    // Cevap:  { "candidates": [ { "content": { "role": "model", "parts": [ ... ] } } ] }

    internal class GeminiRequest
    {
        public GeminiContent SystemInstruction { get; set; }
        public List<GeminiContent> Contents { get; set; }
    }

    internal class GeminiResponse
    {
        public List<GeminiCandidate> Candidates { get; set; }
    }

    internal class GeminiCandidate
    {
        public GeminiContent Content { get; set; }
    }

    internal class GeminiContent
    {
        public string Role { get; set; }
        public List<GeminiPart> Parts { get; set; }
    }

    internal class GeminiPart
    {
        public string Text { get; set; }
    }
}
