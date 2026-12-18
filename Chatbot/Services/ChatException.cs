using System;

namespace Chatbot.Services
{
    /// <summary>Bottan yanıt alınamadı veya sohbet dosyası okunup yazılamadı. Mesajı Türkçedir ve kullanıcıya olduğu gibi gösterilebilir.</summary>
    public class ChatException : Exception
    {
        public ChatException(string message, Exception inner = null) : base(message, inner) { }
    }
}
