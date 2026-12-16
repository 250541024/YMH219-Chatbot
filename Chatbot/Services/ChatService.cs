using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Chatbot.Models;

namespace Chatbot.Services
{
    /// <summary>
    /// Sohbet mantığı: konuşma geçmişini tutar ve her istekte modele geçmişin tamamını gönderir.
    /// Model istekler arasında bir şey hatırlamaz; bağlamı koruyan bu listedir.
    /// </summary>
    public class ChatService
    {
        private readonly ILanguageModel model;
        private readonly List<ChatMessage> messages = new List<ChatMessage>();

        public ChatService(ILanguageModel model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
        }

        public string ModelName => model.Name;
        public IReadOnlyList<ChatMessage> Messages => messages;

        /// <summary>Kullanıcının mesajını gönderir ve botun yanıtını döndürür.</summary>
        /// <exception cref="ChatException">Yanıt alınamadı; mesaj geçmişe eklenmemiş sayılır.</exception>
        public async Task<ChatMessage> SendAsync(string text, CancellationToken token)
        {
            var userMessage = new ChatMessage(ChatRole.User, text.Trim());
            messages.Add(userMessage);
            try
            {
                var reply = new ChatMessage(ChatRole.Bot, await model.GetReplyAsync(messages, token));
                messages.Add(reply);
                return reply;
            }
            catch
            {
                // Yanıtsız kalan mesaj geri alınır; yoksa tekrar gönderilince geçmişte iki kez yer alırdı
                messages.Remove(userMessage);
                throw;
            }
        }
    }
}
