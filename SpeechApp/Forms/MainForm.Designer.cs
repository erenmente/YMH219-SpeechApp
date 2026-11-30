namespace SpeechApp.Forms;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.grpTts = new System.Windows.Forms.GroupBox();
        this.rtbTtsText = new System.Windows.Forms.RichTextBox();
        this.lblVoice = new System.Windows.Forms.Label();
        this.cmbVoices = new System.Windows.Forms.ComboBox();
        this.lblRate = new System.Windows.Forms.Label();
        this.tbRate = new System.Windows.Forms.TrackBar();
        this.lblRateValue = new System.Windows.Forms.Label();
        this.lblVolume = new System.Windows.Forms.Label();
        this.tbVolume = new System.Windows.Forms.TrackBar();
        this.lblVolumeValue = new System.Windows.Forms.Label();
        this.btnSpeak = new System.Windows.Forms.Button();
        this.btnPause = new System.Windows.Forms.Button();
        this.btnStopSpeaking = new System.Windows.Forms.Button();
        this.btnClearTts = new System.Windows.Forms.Button();
        this.pnlTtsIndicator = new System.Windows.Forms.Panel();
        this.lblTtsStatus = new System.Windows.Forms.Label();
        this.grpStt = new System.Windows.Forms.GroupBox();
        this.lblLanguage = new System.Windows.Forms.Label();
        this.cmbLanguages = new System.Windows.Forms.ComboBox();
        this.btnStartListening = new System.Windows.Forms.Button();
        this.btnStopListening = new System.Windows.Forms.Button();
        this.btnClearStt = new System.Windows.Forms.Button();
        this.btnSaveStt = new System.Windows.Forms.Button();
        this.pnlSttIndicator = new System.Windows.Forms.Panel();
        this.lblSttStatus = new System.Windows.Forms.Label();
        this.lblMic = new System.Windows.Forms.Label();
        this.pbMicLevel = new System.Windows.Forms.ProgressBar();
        this.lblHypothesis = new System.Windows.Forms.Label();
        this.rtbSttText = new System.Windows.Forms.RichTextBox();
        this.lblHistory = new System.Windows.Forms.Label();
        this.lstRecognitions = new System.Windows.Forms.ListBox();
        this.statusStrip = new System.Windows.Forms.StatusStrip();
        this.tsslStatus = new System.Windows.Forms.ToolStripStatusLabel();
        this.grpTts.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.tbRate)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.tbVolume)).BeginInit();
        this.grpStt.SuspendLayout();
        this.statusStrip.SuspendLayout();
        this.SuspendLayout();
        //
        // grpTts
        //
        this.grpTts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Left)));
        this.grpTts.Controls.Add(this.rtbTtsText);
        this.grpTts.Controls.Add(this.lblVoice);
        this.grpTts.Controls.Add(this.cmbVoices);
        this.grpTts.Controls.Add(this.lblRate);
        this.grpTts.Controls.Add(this.tbRate);
        this.grpTts.Controls.Add(this.lblRateValue);
        this.grpTts.Controls.Add(this.lblVolume);
        this.grpTts.Controls.Add(this.tbVolume);
        this.grpTts.Controls.Add(this.lblVolumeValue);
        this.grpTts.Controls.Add(this.btnSpeak);
        this.grpTts.Controls.Add(this.btnPause);
        this.grpTts.Controls.Add(this.btnStopSpeaking);
        this.grpTts.Controls.Add(this.btnClearTts);
        this.grpTts.Controls.Add(this.pnlTtsIndicator);
        this.grpTts.Controls.Add(this.lblTtsStatus);
        this.grpTts.Location = new System.Drawing.Point(12, 12);
        this.grpTts.Name = "grpTts";
        this.grpTts.Size = new System.Drawing.Size(430, 530);
        this.grpTts.TabIndex = 0;
        this.grpTts.TabStop = false;
        this.grpTts.Text = "Metinden Sese (Text-to-Speech)";
        //
        // rtbTtsText
        //
        this.rtbTtsText.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.rtbTtsText.Location = new System.Drawing.Point(12, 24);
        this.rtbTtsText.Name = "rtbTtsText";
        this.rtbTtsText.Size = new System.Drawing.Size(406, 220);
        this.rtbTtsText.TabIndex = 0;
        this.rtbTtsText.Text = "Hello! This application was developed for the Object Oriented Programming course. Type any text here and press the Read button.";
        //
        // lblVoice
        //
        this.lblVoice.AutoSize = true;
        this.lblVoice.Location = new System.Drawing.Point(12, 258);
        this.lblVoice.Name = "lblVoice";
        this.lblVoice.Size = new System.Drawing.Size(28, 15);
        this.lblVoice.TabIndex = 1;
        this.lblVoice.Text = "Ses:";
        //
        // cmbVoices
        //
        this.cmbVoices.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbVoices.FormattingEnabled = true;
        this.cmbVoices.Location = new System.Drawing.Point(90, 254);
        this.cmbVoices.Name = "cmbVoices";
        this.cmbVoices.Size = new System.Drawing.Size(328, 23);
        this.cmbVoices.TabIndex = 2;
        this.cmbVoices.SelectedIndexChanged += new System.EventHandler(this.cmbVoices_SelectedIndexChanged);
        //
        // lblRate
        //
        this.lblRate.AutoSize = true;
        this.lblRate.Location = new System.Drawing.Point(12, 294);
        this.lblRate.Name = "lblRate";
        this.lblRate.Size = new System.Drawing.Size(27, 15);
        this.lblRate.TabIndex = 3;
        this.lblRate.Text = "Hız:";
        //
        // tbRate
        //
        this.tbRate.LargeChange = 2;
        this.tbRate.Location = new System.Drawing.Point(84, 286);
        this.tbRate.Maximum = 10;
        this.tbRate.Minimum = -10;
        this.tbRate.Name = "tbRate";
        this.tbRate.Size = new System.Drawing.Size(280, 45);
        this.tbRate.TabIndex = 4;
        this.tbRate.TickFrequency = 2;
        this.tbRate.ValueChanged += new System.EventHandler(this.tbRate_ValueChanged);
        //
        // lblRateValue
        //
        this.lblRateValue.AutoSize = true;
        this.lblRateValue.Location = new System.Drawing.Point(372, 294);
        this.lblRateValue.Name = "lblRateValue";
        this.lblRateValue.Size = new System.Drawing.Size(13, 15);
        this.lblRateValue.TabIndex = 5;
        this.lblRateValue.Text = "0";
        //
        // lblVolume
        //
        this.lblVolume.AutoSize = true;
        this.lblVolume.Location = new System.Drawing.Point(12, 340);
        this.lblVolume.Name = "lblVolume";
        this.lblVolume.Size = new System.Drawing.Size(66, 15);
        this.lblVolume.TabIndex = 6;
        this.lblVolume.Text = "Ses düzeyi:";
        //
        // tbVolume
        //
        this.tbVolume.LargeChange = 10;
        this.tbVolume.Location = new System.Drawing.Point(84, 332);
        this.tbVolume.Maximum = 100;
        this.tbVolume.Name = "tbVolume";
        this.tbVolume.Size = new System.Drawing.Size(280, 45);
        this.tbVolume.SmallChange = 5;
        this.tbVolume.TabIndex = 7;
        this.tbVolume.TickFrequency = 10;
        this.tbVolume.Value = 100;
        this.tbVolume.ValueChanged += new System.EventHandler(this.tbVolume_ValueChanged);
        //
        // lblVolumeValue
        //
        this.lblVolumeValue.AutoSize = true;
        this.lblVolumeValue.Location = new System.Drawing.Point(372, 340);
        this.lblVolumeValue.Name = "lblVolumeValue";
        this.lblVolumeValue.Size = new System.Drawing.Size(25, 15);
        this.lblVolumeValue.TabIndex = 8;
        this.lblVolumeValue.Text = "100";
        //
        // btnSpeak
        //
        this.btnSpeak.Location = new System.Drawing.Point(12, 386);
        this.btnSpeak.Name = "btnSpeak";
        this.btnSpeak.Size = new System.Drawing.Size(96, 34);
        this.btnSpeak.TabIndex = 9;
        this.btnSpeak.Text = "▶ Oku";
        this.btnSpeak.UseVisualStyleBackColor = true;
        this.btnSpeak.Click += new System.EventHandler(this.btnSpeak_Click);
        //
        // btnPause
        //
        this.btnPause.Location = new System.Drawing.Point(114, 386);
        this.btnPause.Name = "btnPause";
        this.btnPause.Size = new System.Drawing.Size(110, 34);
        this.btnPause.TabIndex = 10;
        this.btnPause.Text = "Duraklat";
        this.btnPause.UseVisualStyleBackColor = true;
        this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
        //
        // btnStopSpeaking
        //
        this.btnStopSpeaking.Location = new System.Drawing.Point(230, 386);
        this.btnStopSpeaking.Name = "btnStopSpeaking";
        this.btnStopSpeaking.Size = new System.Drawing.Size(90, 34);
        this.btnStopSpeaking.TabIndex = 11;
        this.btnStopSpeaking.Text = "■ Durdur";
        this.btnStopSpeaking.UseVisualStyleBackColor = true;
        this.btnStopSpeaking.Click += new System.EventHandler(this.btnStopSpeaking_Click);
        //
        // btnClearTts
        //
        this.btnClearTts.Location = new System.Drawing.Point(326, 386);
        this.btnClearTts.Name = "btnClearTts";
        this.btnClearTts.Size = new System.Drawing.Size(92, 34);
        this.btnClearTts.TabIndex = 12;
        this.btnClearTts.Text = "Temizle";
        this.btnClearTts.UseVisualStyleBackColor = true;
        this.btnClearTts.Click += new System.EventHandler(this.btnClearTts_Click);
        //
        // pnlTtsIndicator
        //
        this.pnlTtsIndicator.BackColor = System.Drawing.Color.Gray;
        this.pnlTtsIndicator.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pnlTtsIndicator.Location = new System.Drawing.Point(12, 438);
        this.pnlTtsIndicator.Name = "pnlTtsIndicator";
        this.pnlTtsIndicator.Size = new System.Drawing.Size(16, 16);
        this.pnlTtsIndicator.TabIndex = 13;
        //
        // lblTtsStatus
        //
        this.lblTtsStatus.AutoSize = true;
        this.lblTtsStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblTtsStatus.Location = new System.Drawing.Point(34, 437);
        this.lblTtsStatus.Name = "lblTtsStatus";
        this.lblTtsStatus.Size = new System.Drawing.Size(42, 17);
        this.lblTtsStatus.TabIndex = 14;
        this.lblTtsStatus.Text = "Hazır";
        //
        // grpStt
        //
        this.grpStt.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.grpStt.Controls.Add(this.lblLanguage);
        this.grpStt.Controls.Add(this.cmbLanguages);
        this.grpStt.Controls.Add(this.btnStartListening);
        this.grpStt.Controls.Add(this.btnStopListening);
        this.grpStt.Controls.Add(this.btnClearStt);
        this.grpStt.Controls.Add(this.btnSaveStt);
        this.grpStt.Controls.Add(this.pnlSttIndicator);
        this.grpStt.Controls.Add(this.lblSttStatus);
        this.grpStt.Controls.Add(this.lblMic);
        this.grpStt.Controls.Add(this.pbMicLevel);
        this.grpStt.Controls.Add(this.lblHypothesis);
        this.grpStt.Controls.Add(this.rtbSttText);
        this.grpStt.Controls.Add(this.lblHistory);
        this.grpStt.Controls.Add(this.lstRecognitions);
        this.grpStt.Location = new System.Drawing.Point(456, 12);
        this.grpStt.Name = "grpStt";
        this.grpStt.Size = new System.Drawing.Size(432, 530);
        this.grpStt.TabIndex = 1;
        this.grpStt.TabStop = false;
        this.grpStt.Text = "Sesten Metne (Speech-to-Text)";
        //
        // lblLanguage
        //
        this.lblLanguage.AutoSize = true;
        this.lblLanguage.Location = new System.Drawing.Point(12, 28);
        this.lblLanguage.Name = "lblLanguage";
        this.lblLanguage.Size = new System.Drawing.Size(71, 15);
        this.lblLanguage.TabIndex = 0;
        this.lblLanguage.Text = "Tanıma dili:";
        //
        // cmbLanguages
        //
        this.cmbLanguages.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbLanguages.FormattingEnabled = true;
        this.cmbLanguages.Location = new System.Drawing.Point(96, 24);
        this.cmbLanguages.Name = "cmbLanguages";
        this.cmbLanguages.Size = new System.Drawing.Size(120, 23);
        this.cmbLanguages.TabIndex = 1;
        //
        // btnStartListening
        //
        this.btnStartListening.Location = new System.Drawing.Point(12, 60);
        this.btnStartListening.Name = "btnStartListening";
        this.btnStartListening.Size = new System.Drawing.Size(150, 34);
        this.btnStartListening.TabIndex = 2;
        this.btnStartListening.Text = "● Dinlemeyi Başlat";
        this.btnStartListening.UseVisualStyleBackColor = true;
        this.btnStartListening.Click += new System.EventHandler(this.btnStartListening_Click);
        //
        // btnStopListening
        //
        this.btnStopListening.Location = new System.Drawing.Point(168, 60);
        this.btnStopListening.Name = "btnStopListening";
        this.btnStopListening.Size = new System.Drawing.Size(90, 34);
        this.btnStopListening.TabIndex = 3;
        this.btnStopListening.Text = "■ Durdur";
        this.btnStopListening.UseVisualStyleBackColor = true;
        this.btnStopListening.Click += new System.EventHandler(this.btnStopListening_Click);
        //
        // btnClearStt
        //
        this.btnClearStt.Location = new System.Drawing.Point(264, 60);
        this.btnClearStt.Name = "btnClearStt";
        this.btnClearStt.Size = new System.Drawing.Size(76, 34);
        this.btnClearStt.TabIndex = 4;
        this.btnClearStt.Text = "Temizle";
        this.btnClearStt.UseVisualStyleBackColor = true;
        this.btnClearStt.Click += new System.EventHandler(this.btnClearStt_Click);
        //
        // btnSaveStt
        //
        this.btnSaveStt.Location = new System.Drawing.Point(346, 60);
        this.btnSaveStt.Name = "btnSaveStt";
        this.btnSaveStt.Size = new System.Drawing.Size(74, 34);
        this.btnSaveStt.TabIndex = 5;
        this.btnSaveStt.Text = "Kaydet";
        this.btnSaveStt.UseVisualStyleBackColor = true;
        this.btnSaveStt.Click += new System.EventHandler(this.btnSaveStt_Click);
        //
        // pnlSttIndicator
        //
        this.pnlSttIndicator.BackColor = System.Drawing.Color.Gray;
        this.pnlSttIndicator.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pnlSttIndicator.Location = new System.Drawing.Point(12, 108);
        this.pnlSttIndicator.Name = "pnlSttIndicator";
        this.pnlSttIndicator.Size = new System.Drawing.Size(16, 16);
        this.pnlSttIndicator.TabIndex = 6;
        //
        // lblSttStatus
        //
        this.lblSttStatus.AutoSize = true;
        this.lblSttStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblSttStatus.Location = new System.Drawing.Point(34, 107);
        this.lblSttStatus.Name = "lblSttStatus";
        this.lblSttStatus.Size = new System.Drawing.Size(85, 17);
        this.lblSttStatus.TabIndex = 7;
        this.lblSttStatus.Text = "Dinlenmiyor";
        //
        // lblMic
        //
        this.lblMic.AutoSize = true;
        this.lblMic.Location = new System.Drawing.Point(196, 108);
        this.lblMic.Name = "lblMic";
        this.lblMic.Size = new System.Drawing.Size(60, 15);
        this.lblMic.TabIndex = 8;
        this.lblMic.Text = "Mikrofon:";
        //
        // pbMicLevel
        //
        this.pbMicLevel.Location = new System.Drawing.Point(262, 106);
        this.pbMicLevel.Name = "pbMicLevel";
        this.pbMicLevel.Size = new System.Drawing.Size(158, 18);
        this.pbMicLevel.TabIndex = 9;
        //
        // lblHypothesis
        //
        this.lblHypothesis.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
        this.lblHypothesis.ForeColor = System.Drawing.SystemColors.GrayText;
        this.lblHypothesis.Location = new System.Drawing.Point(12, 132);
        this.lblHypothesis.Name = "lblHypothesis";
        this.lblHypothesis.Size = new System.Drawing.Size(408, 20);
        this.lblHypothesis.TabIndex = 10;
        //
        // rtbSttText
        //
        this.rtbSttText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.rtbSttText.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.rtbSttText.Location = new System.Drawing.Point(12, 156);
        this.rtbSttText.Name = "rtbSttText";
        this.rtbSttText.Size = new System.Drawing.Size(408, 200);
        this.rtbSttText.TabIndex = 11;
        this.rtbSttText.Text = "";
        //
        // lblHistory
        //
        this.lblHistory.AutoSize = true;
        this.lblHistory.Location = new System.Drawing.Point(12, 364);
        this.lblHistory.Name = "lblHistory";
        this.lblHistory.Size = new System.Drawing.Size(230, 15);
        this.lblHistory.TabIndex = 12;
        this.lblHistory.Text = "Tanıma geçmişi (zaman ve güven skoru):";
        //
        // lstRecognitions
        //
        this.lstRecognitions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.lstRecognitions.FormattingEnabled = true;
        this.lstRecognitions.HorizontalScrollbar = true;
        this.lstRecognitions.IntegralHeight = false;
        this.lstRecognitions.ItemHeight = 15;
        this.lstRecognitions.Location = new System.Drawing.Point(12, 384);
        this.lstRecognitions.Name = "lstRecognitions";
        this.lstRecognitions.Size = new System.Drawing.Size(408, 134);
        this.lstRecognitions.TabIndex = 13;
        //
        // statusStrip
        //
        this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.tsslStatus});
        this.statusStrip.Location = new System.Drawing.Point(0, 558);
        this.statusStrip.Name = "statusStrip";
        this.statusStrip.Size = new System.Drawing.Size(900, 22);
        this.statusStrip.TabIndex = 2;
        //
        // tsslStatus
        //
        this.tsslStatus.Name = "tsslStatus";
        this.tsslStatus.Size = new System.Drawing.Size(36, 17);
        this.tsslStatus.Text = "Hazır";
        //
        // MainForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(900, 580);
        this.Controls.Add(this.grpTts);
        this.Controls.Add(this.grpStt);
        this.Controls.Add(this.statusStrip);
        this.MinimumSize = new System.Drawing.Size(916, 619);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Speech-to-Text / Text-to-Speech - YMH219";
        this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
        this.Load += new System.EventHandler(this.MainForm_Load);
        this.grpTts.ResumeLayout(false);
        this.grpTts.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.tbRate)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.tbVolume)).EndInit();
        this.grpStt.ResumeLayout(false);
        this.grpStt.PerformLayout();
        this.statusStrip.ResumeLayout(false);
        this.statusStrip.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.GroupBox grpTts;
    private System.Windows.Forms.RichTextBox rtbTtsText;
    private System.Windows.Forms.Label lblVoice;
    private System.Windows.Forms.ComboBox cmbVoices;
    private System.Windows.Forms.Label lblRate;
    private System.Windows.Forms.TrackBar tbRate;
    private System.Windows.Forms.Label lblRateValue;
    private System.Windows.Forms.Label lblVolume;
    private System.Windows.Forms.TrackBar tbVolume;
    private System.Windows.Forms.Label lblVolumeValue;
    private System.Windows.Forms.Button btnSpeak;
    private System.Windows.Forms.Button btnPause;
    private System.Windows.Forms.Button btnStopSpeaking;
    private System.Windows.Forms.Button btnClearTts;
    private System.Windows.Forms.Panel pnlTtsIndicator;
    private System.Windows.Forms.Label lblTtsStatus;
    private System.Windows.Forms.GroupBox grpStt;
    private System.Windows.Forms.Label lblLanguage;
    private System.Windows.Forms.ComboBox cmbLanguages;
    private System.Windows.Forms.Button btnStartListening;
    private System.Windows.Forms.Button btnStopListening;
    private System.Windows.Forms.Button btnClearStt;
    private System.Windows.Forms.Button btnSaveStt;
    private System.Windows.Forms.Panel pnlSttIndicator;
    private System.Windows.Forms.Label lblSttStatus;
    private System.Windows.Forms.Label lblMic;
    private System.Windows.Forms.ProgressBar pbMicLevel;
    private System.Windows.Forms.Label lblHypothesis;
    private System.Windows.Forms.RichTextBox rtbSttText;
    private System.Windows.Forms.Label lblHistory;
    private System.Windows.Forms.ListBox lstRecognitions;
    private System.Windows.Forms.StatusStrip statusStrip;
    private System.Windows.Forms.ToolStripStatusLabel tsslStatus;
}
