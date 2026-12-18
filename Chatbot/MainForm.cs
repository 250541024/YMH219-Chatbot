using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Chatbot.Models;
using Chatbot.Services;

namespace Chatbot
{
    /// <summary>
    /// Ana pencere: mesajı alır, ChatService'e verir ve konuşmayı gösterir.
    /// HTTP, JSON ve geçmiş ayrıntılarını bilmez.
    /// </summary>
    public partial class MainForm : Form
    {
        private static readonly Color ReadyColor = Color.FromArgb(22, 163, 74);
        private static readonly Color BusyColor = Color.FromArgb(217, 119, 6);
        private static readonly Color ErrorColor = Color.FromArgb(220, 38, 38);
        private static readonly Color SendColor = Color.FromArgb(37, 99, 235);
        private static readonly Color UserNameColor = Color.FromArgb(37, 99, 235);
        private static readonly Color BotNameColor = Color.FromArgb(13, 148, 136);

        private readonly ChatService chat;
        private CancellationTokenSource cancellation;

        public MainForm() : this(new ChatService(GeminiModel.All[0], BotRole.All[0])) { }

        public MainForm(ChatService chat)
        {
            this.chat = chat ?? throw new ArgumentNullException(nameof(chat));
            InitializeComponent();

            foreach (BotRole role in BotRole.All) cmbRole.Items.Add(role);
            foreach (GeminiModel model in GeminiModel.All) cmbModel.Items.Add(model);
            cmbRole.SelectedItem = chat.Role;
            cmbModel.SelectedItem = chat.Model;
            // Olaylar ilk seçimden sonra bağlanır; yoksa açılışta da "değişti" mesajı çıkardı
            cmbRole.SelectedIndexChanged += CmbRole_SelectedIndexChanged;
            cmbModel.SelectedIndexChanged += CmbModel_SelectedIndexChanged;

            SetBusy(false);
            SetStatus("●  HAZIR", ReadyColor, "Mesajınızı yazıp Enter'a basın. Yeni satır için Shift+Enter.");
        }

        private bool IsBusy => cancellation != null;

        private async void BtnSend_Click(object sender, EventArgs e)
        {
            // Yanıt beklenirken aynı düğme "İptal" olarak çalışır
            if (IsBusy)
            {
                cancellation.Cancel();
                return;
            }

            string text = txtMessage.Text.Trim();
            if (text.Length == 0)
            {
                tsslStatus.Text = "Göndermek için önce bir mesaj yazın.";
                txtMessage.Focus();
                return;
            }

            cancellation = new CancellationTokenSource();
            SetBusy(true);
            SetStatus("●  YAZIYOR…", BusyColor, "Botun yanıtı bekleniyor…");
            AppendMessage("Siz", text, UserNameColor, DateTime.Now);
            txtMessage.Clear();

            string error = null;
            try
            {
                ChatMessage reply = await chat.SendAsync(text, cancellation.Token);
                AppendMessage("Bot", reply.Text, BotNameColor, reply.Time);
                SetStatus("●  HAZIR", ReadyColor, "Yanıt geldi. Geçmişte " + chat.Messages.Count + " mesaj var.");
            }
            catch (OperationCanceledException)
            {
                RestoreUnsentMessage(text);
                SetStatus("●  HAZIR", ReadyColor, "İptal edildi. Mesajınız yazma kutusuna geri kondu.");
            }
            catch (ChatException ex)
            {
                RestoreUnsentMessage(text);
                SetStatus("●  YANIT ALINAMADI", ErrorColor, "Yanıt alınamadı. Mesajınız yazma kutusuna geri kondu.");
                error = ex.Message;
            }
            finally
            {
                cancellation.Dispose();
                cancellation = null;
                if (!IsDisposed) SetBusy(false);
            }

            if (IsDisposed) return;
            // Mesaj kutusu, pencere "meşgul" durumundan çıktıktan sonra gösterilir
            if (error != null) MessageBox.Show(this, error, "Yanıt alınamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMessage.Focus();
        }

        private void CmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            chat.Role = (BotRole)cmbRole.SelectedItem;
            tsslStatus.Text = "Bot sonraki mesajdan itibaren \"" + chat.Role.Name + "\" rolünde.";
        }

        private void CmbModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            chat.Model = (ILanguageModel)cmbModel.SelectedItem;
            tsslStatus.Text = "Sonraki mesajlar şu modele gidecek: " + chat.Model.Name;
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(this,
                "Konuşmadaki " + chat.Messages.Count + " mesaj silinsin mi?\nBot önceki mesajları hatırlamayacak.",
                "Geçmişi temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes) return;

            chat.Clear();
            ShowConversation();
            SetBusy(false);
            SetStatus("●  HAZIR", ReadyColor, "Geçmiş temizlendi, yeni bir konuşma başladı.");
            txtMessage.Focus();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Sohbeti kaydet";
                dialog.Filter = ChatFile.Filter;
                dialog.FileName = "sohbet_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".json";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    ChatFile.Save(dialog.FileName, chat.Role, chat.Messages);
                    tsslStatus.Text = chat.Messages.Count + " mesaj kaydedildi: " + Path.GetFileName(dialog.FileName);
                }
                catch (ChatException ex)
                {
                    MessageBox.Show(this, ex.Message, "Kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnOpen_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Sohbet aç";
                dialog.Filter = ChatFile.Filter;
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    ChatFile file = ChatFile.Load(dialog.FileName);
                    if (chat.Messages.Count > 0 && MessageBox.Show(this,
                        "Ekrandaki konuşmanın yerine dosyadaki açılacak. Devam edilsin mi?",
                        "Sohbet aç", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                    chat.Restore(file.Messages);
                    // Dosyadaki rol artık listede yoksa seçili rol kalır
                    cmbRole.SelectedItem = BotRole.All.FirstOrDefault(r => r.Name == file.Role) ?? chat.Role;
                    ShowConversation();
                    SetBusy(false);
                    SetStatus("●  HAZIR", ReadyColor, chat.Messages.Count + " mesaj açıldı. Konuşmaya kaldığınız yerden devam edebilirsiniz.");
                    txtMessage.Focus();
                }
                catch (ChatException ex)
                {
                    MessageBox.Show(this, ex.Message, "Açılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        /// <summary>Gönderilemeyen mesajı konuşmadan siler ve yazma kutusuna geri koyar.</summary>
        private void RestoreUnsentMessage(string text)
        {
            if (IsDisposed) return;
            ShowConversation();
            txtMessage.Text = text;
            txtMessage.SelectionStart = text.Length;
        }

        /// <summary>Konuşmayı servisteki geçmişten yeniden çizer.</summary>
        private void ShowConversation()
        {
            rtbChat.Clear();
            foreach (ChatMessage message in chat.Messages)
            {
                bool fromUser = message.Role == ChatRole.User;
                AppendMessage(fromUser ? "Siz" : "Bot", message.Text, fromUser ? UserNameColor : BotNameColor, message.Time);
            }
        }

        private void AppendMessage(string name, string text, Color nameColor, DateTime time)
        {
            AppendText(name + "  ", nameColor, FontStyle.Bold);
            AppendText(time.ToString("HH:mm") + "\n", Color.Gray, FontStyle.Regular);
            AppendText(text + "\n\n", rtbChat.ForeColor, FontStyle.Regular);
            rtbChat.ScrollToCaret();
        }

        private void AppendText(string text, Color color, FontStyle style)
        {
            rtbChat.Select(rtbChat.TextLength, 0);
            using (var font = new Font(rtbChat.Font, style))
            {
                rtbChat.SelectionFont = font;
                rtbChat.SelectionColor = color;
                rtbChat.AppendText(text);
            }
        }

        private void TxtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            // Enter gönderir, Shift+Enter yeni satır açar
            if (e.KeyCode != Keys.Enter || e.Shift) return;
            e.SuppressKeyPress = true;
            if (!IsBusy) btnSend.PerformClick();
        }

        private void SetBusy(bool busy)
        {
            btnSend.Text = busy ? "İptal" : "Gönder";
            btnSend.BackColor = busy ? BusyColor : SendColor;
            txtMessage.ReadOnly = busy;
            cmbRole.Enabled = cmbModel.Enabled = !busy;
            btnOpen.Enabled = !busy;
            btnSave.Enabled = btnClear.Enabled = !busy && chat.Messages.Count > 0;
        }

        private void SetStatus(string badge, Color color, string detail)
        {
            if (IsDisposed) return;
            lblStatus.Text = badge;
            lblStatus.BackColor = color;
            tsslStatus.Text = detail;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            cancellation?.Cancel();
            base.OnFormClosing(e);
        }
    }
}
