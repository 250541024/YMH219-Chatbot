using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Chatbot.Models;

namespace Chatbot.Services
{
    /// <summary>Dil modeline bağlanan servisin sözleşmesi. Sohbet mantığı hangi modelin kullanıldığını bilmez.</summary>
    public interface ILanguageModel
    {
        string Name { get; }

        /// <summary>Konuşmanın tamamını gönderir, modelin son mesaja verdiği yanıtı döndürür.</summary>
        /// <exception cref="ChatException">Servise ulaşılamadı veya servis yanıt vermedi.</exception>
        Task<string> GetReplyAsync(IReadOnlyList<ChatMessage> messages, CancellationToken token);
    }
}
