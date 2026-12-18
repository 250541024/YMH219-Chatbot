using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Chatbot.Models;

namespace Chatbot.Services
{
    /// <summary>Bir sohbeti (rol ve mesajlar) JSON dosyasına yazar ve dosyadan okur.</summary>
    public class ChatFile
    {
        public const string Filter = "Sohbet dosyası (*.json)|*.json";

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            // Türkçe harfler dosyada \u011f gibi kodlarla değil, olduğu gibi yazılsın
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() }
        };

        public string Role { get; set; }
        public List<ChatMessage> Messages { get; set; }

        /// <exception cref="ChatException">Dosya yazılamadı.</exception>
        public static void Save(string path, BotRole role, IReadOnlyList<ChatMessage> messages)
        {
            var file = new ChatFile { Role = role.Name, Messages = messages.ToList() };
            try
            {
                File.WriteAllText(path, JsonSerializer.Serialize(file, JsonOptions));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new ChatException("Sohbet kaydedilemedi:\n" + path, ex);
            }
        }

        /// <exception cref="ChatException">Dosya okunamadı veya geçerli bir sohbet dosyası değil.</exception>
        public static ChatFile Load(string path)
        {
            ChatFile file;
            try
            {
                file = JsonSerializer.Deserialize<ChatFile>(File.ReadAllText(path), JsonOptions);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new ChatException("Dosya okunamadı:\n" + path, ex);
            }
            catch (Exception ex) when (ex is JsonException || ex is ArgumentException)
            {
                throw new ChatException("Bu dosya geçerli bir sohbet dosyası değil.", ex);
            }

            if (!IsConversation(file?.Messages)) throw new ChatException("Bu dosya geçerli bir sohbet dosyası değil.");
            return file;
        }

        /// <summary>Konuşma, kullanıcı ve bot mesajlarının sırayla gelmesinden oluşur ve botun yanıtıyla biter.</summary>
        private static bool IsConversation(List<ChatMessage> messages)
        {
            if (messages == null || messages.Count == 0 || messages.Count % 2 != 0) return false;
            for (int i = 0; i < messages.Count; i++)
            {
                ChatRole expected = i % 2 == 0 ? ChatRole.User : ChatRole.Bot;
                if (messages[i] == null || messages[i].Role != expected) return false;
            }
            return true;
        }
    }
}
