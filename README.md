# LLM ile Sohbet Botu (Chatbot)

**Nesne Tabanlı Programlama (YMH 219): Ek Uygulama Ödevi 9**

C# ve Windows Forms ile yazılmış bir sohbet uygulaması. Kullanıcının mesajını **Google Gemini** büyük dil modeline (LLM) gönderir ve yanıtı ekranda gösterir. Konuşma geçmişi tutulur ve her istekte modele yeniden gönderilir; böylece bot önceki mesajları hatırlar.

| Öğrenci | Bilgi |
|---|---|
| Adı Soyadı | Berkay Tatar |
| Öğrenci No | 250541024 |

## Ekran Görüntüleri

**Bağlamı koruyan sohbet:** ikinci soruda kedinin adı ve yaşı yazılmadığı hâlde bot bunları önceki mesajdan biliyor.

![Sohbet](docs/screenshots/01-sohbet.png)

**Servise ulaşılamadığında:** anlaşılır bir mesaj çıkar, uygulama kapanmaz ve yazılan mesaj kaybolmaz.

![Bağlantı hatası](docs/screenshots/02-baglanti-hatasi.png)

**Rol ve model seçimi:** "Ders Asistanı" rolündeki bot ders sorusunu yanıtlıyor, ders dışı soruda derse yönlendiriyor. İki yanıt farklı modellerden geldi, konuşma kesilmedi.

![Ders asistanı](docs/screenshots/03-ders-asistani.png)

**Kaydedilmiş sohbeti açma:** mesajlar saatleriyle birlikte geri gelir, bot konuşmayı hatırlar.

![Açılan sohbet](docs/screenshots/04-sohbet-acildi.png)

## Kullanılan Teknolojiler ve NuGet Paketleri

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 10, Windows Forms | Uygulama ve arayüz |
| `HttpClient` | Gemini API'ye POST isteği |
| `System.Text.Json` | İstek gövdesini hazırlama, cevabı çözümleme, sohbeti dosyaya yazma ve okuma |
| `async` / `await`, `CancellationToken` | Arayüzü dondurmadan bekleme, isteği iptal etme |
| **Google Gemini API** | Bulut tabanlı dil modeli; varsayılan `gemini-flash-lite-latest` |

Ek NuGet paketi kullanılmadı.

### Model tercihi

Föydeki iki seçenekten **bulut tabanlı API** seçildi: Google Gemini. Ücretsiz kullanım katmanı vardır, Türkçe yanıtları iyidir ve bilgisayara model indirmek gerekmez. API anahtarı kaynak kodda ve bu depoda **yoktur**; uygulama onu `GEMINI_API_KEY` ortam değişkeninden okur.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download) veya daha yenisi, internet bağlantısı ve bir Gemini API anahtarı.

1. [Google AI Studio](https://aistudio.google.com/apikey) adresinden ücretsiz bir API anahtarı alın.
2. Anahtarı PowerShell'de ortam değişkeni olarak kaydedin:
   ```powershell
   [Environment]::SetEnvironmentVariable("GEMINI_API_KEY", "anahtarınız", "User")
   ```
3. Depoyu klonlayıp çalıştırın:
   ```powershell
   git clone https://github.com/250541024/YMH219-Chatbot.git
   cd YMH219-Chatbot
   dotnet run --project Chatbot
   ```
   veya `Chatbot.slnx` dosyasını Visual Studio ile açıp **F5**'e basın.

## Temel Özellikler

| Föydeki gereksinim | Uygulamada |
|---|---|
| Mesaj gönderme, yanıtı görme | **Enter** gönderir, **Shift+Enter** yeni satır açar |
| Konuşma geçmişi ve bağlam | `ChatService` mesajları bir `List<ChatMessage>` içinde tutar, her istekte tamamını gönderir |
| Yerel model veya bulut API | Gemini API (bkz. "Model tercihi") |
| Servise erişilemezse anlaşılır mesaj | Aşağıdaki tabloya bakın |
| Sohbet mantığı ayrı serviste | `ChatService` (föydeki "ChatServisi") |

### İsteğe bağlı geliştirmeler

- **Bota rol verme:** Genel Asistan, Ders Asistanı ve İngilizce Öğretmeni. Rolün talimatı modele `systemInstruction` alanıyla gönderilir; rol değişince sonraki mesajdan itibaren geçerli olur.
- **Model seçme:** Gemini Flash Lite (hızlı), Gemini 3.1 Flash Lite ve Gemini Flash (güçlü, yavaş). Model değişince konuşma kaldığı yerden sürer.
- **Sohbeti kaydetme ve açma:** **Kaydet…** konuşmayı ve rolü bir JSON dosyasına yazar, **Aç…** geri yükler. Bot, açılan konuşmaya kaldığı yerden devam eder.
- **Geçmişi temizleme:** onay sorar, sonra konuşmayı siler; bot önceki mesajları artık hatırlamaz.

Ek olarak: yanıt beklenirken düğme **İptal** olur, başlıktaki gösterge botun durumunu gösterir.

### Hata durumları

| Durum | Ne olur |
|---|---|
| İnternet yok, servise ulaşılamıyor | "Sohbet servisine ulaşılamadı" mesajı |
| 60 saniyede yanıt gelmedi | Zaman aşımı mesajı |
| Anahtar yok veya geçersiz | Anahtarın nereye yazılacağını söyleyen mesaj |
| Ücretsiz sınır doldu, servis yoğun | Beklemeyi veya başka model seçmeyi öneren mesaj |
| Sohbet dosyası bozuk veya okunamıyor | Uyarı gösterilir, ekrandaki konuşma değişmez |
| Mesaj boş | İstek gönderilmez, durum çubuğunda uyarı |

Yanıt alınamayan mesaj geçmişe eklenmez ve yazma kutusuna geri konur; tekrar göndermek için yeniden yazmak gerekmez.

## Proje Yapısı

```
YMH219-Chatbot/
├── Chatbot.slnx
├── docs/screenshots/            README ekran görüntüleri
└── Chatbot/
    ├── Program.cs
    ├── MainForm.cs / .Designer.cs   Sohbet penceresi
    ├── Models/
    │   ├── ChatMessage.cs       Mesaj (kimden, metin, saat)
    │   └── BotRole.cs           Botun rolleri ve sistem talimatları
    └── Services/
        ├── ChatService.cs       Sohbet mantığı ve konuşma geçmişi
        ├── ChatFile.cs          Sohbeti JSON dosyasına yazma ve okuma
        ├── ILanguageModel.cs    Dil modeli arayüzü
        ├── GeminiModel.cs       Gemini API'ye istek ve hata yönetimi
        ├── GeminiJson.cs        İstek ve cevap JSON'unun C# karşılıkları
        └── ChatException.cs     Kullanıcıya gösterilebilen hata
```

### Nesne tabanlı tasarım

- **Kapsülleme:** pencere HTTP ve JSON ayrıntılarını bilmez, konuşmayı `ChatService` üzerinden yönetir; geçmiş dışarıya salt okunur (`IReadOnlyList`) verilir.
- **Soyutlama:** `ChatService`, `ILanguageModel` arayüzünü kullanır. Başka bir model için bu arayüzü uygulayan yeni bir sınıf yeterlidir.
- **Kalıtım:** `ChatException`, `Exception` sınıfından türer; beklenen hatalar diğerlerinden ayrılır.

## Bilinen Sınırlamalar / Geliştirme Notları

- İnternet bağlantısı ve API anahtarı olmadan çalışmaz.
- Ücretsiz katmanda dakikalık ve günlük istek sınırı vardır.
- Gemini Flash (güçlü) modeli ücretsiz katmanda sık sık yoğundur ve yanıt vermeyebilir; bu durumda Lite modellerden biri seçilmelidir.
- Konuşma uzadıkça her istek büyür, çünkü geçmişin tamamı gönderilir.
- Konuşma otomatik kaydedilmez; **Kaydet…** ile kaydedilmeyen konuşma uygulama kapanınca silinir.
- Dil modeli yanlış bilgi verebilir; önemli bilgiler doğrulanmalıdır. Mesajlar Google'a gönderildiği için kişisel bilgi yazılmamalıdır.
