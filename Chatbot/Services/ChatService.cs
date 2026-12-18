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
        private ILanguageModel model;
        private BotRole role;
        private readonly List<ChatMessage> messages = new List<ChatMessage>();

        public ChatService(ILanguageModel model, BotRole role)
        {
            Model = model;
            Role = role;
        }

        /// <summary>Yanıt veren model. Konuşma sürerken değiştirilebilir; geçmiş korunur.</summary>
        public ILanguageModel Model
        {
            get => model;
            set => model = value ?? throw new ArgumentNullException(nameof(value));
        }

        /// <summary>Botun rolü. Değişince sonraki mesajdan itibaren geçerli olur.</summary>
        public BotRole Role
        {
            get => role;
            set => role = value ?? throw new ArgumentNullException(nameof(value));
        }

        public IReadOnlyList<ChatMessage> Messages => messages;

        /// <summary>Kullanıcının mesajını gönderir ve botun yanıtını döndürür.</summary>
        /// <exception cref="ChatException">Yanıt alınamadı; mesaj geçmişe eklenmemiş sayılır.</exception>
        public async Task<ChatMessage> SendAsync(string text, CancellationToken token)
        {
            var userMessage = new ChatMessage(ChatRole.User, text.Trim());
            messages.Add(userMessage);
            try
            {
                var reply = new ChatMessage(ChatRole.Bot, await model.GetReplyAsync(role.Instruction, messages, token));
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

        /// <summary>Konuşma geçmişini siler; bot önceki mesajları artık hatırlamaz.</summary>
        public void Clear() => messages.Clear();

        /// <summary>Geçmişi verilen mesajlarla değiştirir; bot konuşmaya oradan devam eder.</summary>
        public void Restore(IEnumerable<ChatMessage> savedMessages)
        {
            messages.Clear();
            messages.AddRange(savedMessages);
        }
    }
}
