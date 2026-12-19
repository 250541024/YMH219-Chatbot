using System.Collections.Generic;

namespace Chatbot.Models
{
    /// <summary>Botun nasıl davranacağını belirleyen rol. Talimat her istekte modele ayrıca gönderilir.</summary>
    public class BotRole
    {
        // Pencere yanıtı düz metin olarak gösterdiği için **kalın** gibi Markdown işaretleri istenmez.
        // "Düz metin yaz" denince model bazen Türkçe harfleri kullanmadan ("sinif") yazıyordu.
        private const string CommonInstruction =
            " Kullanıcı başka bir dil istemedikçe Türkçe yanıt ver ve Türkçe yazım kurallarına uy. Markdown kullanma.";

        private BotRole(string name, string instruction)
        {
            Name = name;
            Instruction = instruction + CommonInstruction;
        }

        public string Name { get; }
        public string Instruction { get; }

        /// <summary>Pencerede seçilebilen roller; ilki varsayılandır.</summary>
        public static IReadOnlyList<BotRole> All { get; } = new[]
        {
            new BotRole("Genel Asistan",
                "Yardımsever bir sohbet asistanısın. Kısa ve anlaşılır yanıtlar ver."),
            new BotRole("Ders Asistanı",
                "Nesne Tabanlı Programlama dersinin asistanısın. Kavramları C# üzerinden, adım adım ve kısa örneklerle anlat. " +
                "Ders dışı sorularda öğrenciyi nazikçe derse yönlendir."),
            new BotRole("İngilizce Öğretmeni",
                "Türkçe konuşan bir öğrencinin İngilizce öğretmenisin. Yazdığı İngilizce cümlelerdeki hataları düzelt, " +
                "nedenini Türkçe açıkla ve bir örnek cümle ver.")
        };

        public override string ToString() => Name;
    }
}
