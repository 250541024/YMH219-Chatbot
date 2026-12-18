namespace Chatbot
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();
            lblStatus = new System.Windows.Forms.Label();
            lblRole = new System.Windows.Forms.Label();
            cmbRole = new System.Windows.Forms.ComboBox();
            lblModel = new System.Windows.Forms.Label();
            cmbModel = new System.Windows.Forms.ComboBox();
            btnOpen = new System.Windows.Forms.Button();
            btnSave = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();
            rtbChat = new System.Windows.Forms.RichTextBox();
            txtMessage = new System.Windows.Forms.TextBox();
            btnSend = new System.Windows.Forms.Button();
            statusStrip = new System.Windows.Forms.StatusStrip();
            tsslStatus = new System.Windows.Forms.ToolStripStatusLabel();
            pnlHeader.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblStatus);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new System.Drawing.Size(780, 72);
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(14, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Sohbet Botu";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            lblSubtitle.Location = new System.Drawing.Point(17, 44);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Önceki mesajları hatırlayan yapay zeka sohbeti";
            //
            // lblStatus
            //
            lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblStatus.ForeColor = System.Drawing.Color.White;
            lblStatus.Location = new System.Drawing.Point(566, 18);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(200, 36);
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblRole
            //
            lblRole.AutoSize = true;
            lblRole.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblRole.Location = new System.Drawing.Point(14, 91);
            lblRole.Name = "lblRole";
            lblRole.Text = "Rol";
            //
            // cmbRole
            //
            cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbRole.Location = new System.Drawing.Point(46, 86);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new System.Drawing.Size(170, 25);
            cmbRole.TabIndex = 3;
            //
            // lblModel
            //
            lblModel.AutoSize = true;
            lblModel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblModel.Location = new System.Drawing.Point(232, 91);
            lblModel.Name = "lblModel";
            lblModel.Text = "Model";
            //
            // cmbModel
            //
            cmbModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbModel.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbModel.Location = new System.Drawing.Point(282, 86);
            cmbModel.Name = "cmbModel";
            cmbModel.Size = new System.Drawing.Size(212, 25);
            cmbModel.TabIndex = 4;
            //
            // btnOpen
            //
            btnOpen.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnOpen.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            btnOpen.Location = new System.Drawing.Point(504, 84);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new System.Drawing.Size(56, 30);
            btnOpen.TabIndex = 5;
            btnOpen.Text = "Aç…";
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += BtnOpen_Click;
            //
            // btnSave
            //
            btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            btnSave.Location = new System.Drawing.Point(564, 84);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(78, 30);
            btnSave.TabIndex = 6;
            btnSave.Text = "Kaydet…";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += BtnSave_Click;
            //
            // btnClear
            //
            btnClear.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            btnClear.Location = new System.Drawing.Point(646, 84);
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(120, 30);
            btnClear.TabIndex = 7;
            btnClear.Text = "Geçmişi Temizle";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += BtnClear_Click;
            //
            // rtbChat
            //
            rtbChat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            rtbChat.BackColor = System.Drawing.Color.White;
            rtbChat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            rtbChat.DetectUrls = false;
            rtbChat.Font = new System.Drawing.Font("Segoe UI", 11F);
            rtbChat.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            rtbChat.Location = new System.Drawing.Point(14, 124);
            rtbChat.Name = "rtbChat";
            rtbChat.ReadOnly = true;
            rtbChat.Size = new System.Drawing.Size(752, 342);
            rtbChat.TabIndex = 2;
            //
            // txtMessage
            //
            txtMessage.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtMessage.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtMessage.Location = new System.Drawing.Point(14, 478);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.PlaceholderText = "Mesajınızı yazın…";
            txtMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtMessage.Size = new System.Drawing.Size(626, 66);
            txtMessage.TabIndex = 0;
            txtMessage.KeyDown += TxtMessage_KeyDown;
            //
            // btnSend
            //
            btnSend.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSend.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnSend.ForeColor = System.Drawing.Color.White;
            btnSend.Location = new System.Drawing.Point(650, 478);
            btnSend.Name = "btnSend";
            btnSend.Size = new System.Drawing.Size(116, 66);
            btnSend.TabIndex = 1;
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += BtnSend_Click;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsslStatus });
            statusStrip.Location = new System.Drawing.Point(0, 558);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new System.Drawing.Size(780, 22);
            //
            // tsslStatus
            //
            tsslStatus.Name = "tsslStatus";
            //
            // MainForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            ClientSize = new System.Drawing.Size(780, 580);
            Controls.Add(txtMessage);
            Controls.Add(btnSend);
            Controls.Add(rtbChat);
            Controls.Add(lblRole);
            Controls.Add(cmbRole);
            Controls.Add(lblModel);
            Controls.Add(cmbModel);
            Controls.Add(btnOpen);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(statusStrip);
            Controls.Add(pnlHeader);
            MinimumSize = new System.Drawing.Size(796, 420);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Sohbet Botu";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.ComboBox cmbModel;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.RichTextBox rtbChat;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel tsslStatus;
    }
}
