using System;
using System.Text.Json.Serialization;

namespace Chatbot.Models
{
    /// <summary>Mesajı kimin yazdığı.</summary>
    public enum ChatRole
    {
        User,
        Bot
    }

    /// <summary>Konuşmadaki tek bir mesaj. Oluşturulduktan sonra değişmez.</summary>
    public class ChatMessage
    {
        public ChatMessage(ChatRole role, string text) : this(role, text, DateTime.Now) { }

        /// <summary>Dosyadan okunan mesaj, yazıldığı saatle birlikte oluşturulur.</summary>
        [JsonConstructor]
        public ChatMessage(ChatRole role, string text, DateTime time)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Mesaj boş olamaz.", nameof(text));
            Role = role;
            Text = text;
            Time = time;
        }

        public ChatRole Role { get; }
        public string Text { get; }
        public DateTime Time { get; }
    }
}
