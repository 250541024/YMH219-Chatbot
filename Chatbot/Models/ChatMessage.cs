using System;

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
        public ChatMessage(ChatRole role, string text)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Mesaj boş olamaz.", nameof(text));
            Role = role;
            Text = text;
            Time = DateTime.Now;
        }

        public ChatRole Role { get; }
        public string Text { get; }
        public DateTime Time { get; }
    }
}
