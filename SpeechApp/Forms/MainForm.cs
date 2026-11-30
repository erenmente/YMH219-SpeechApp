using System.Speech.Synthesis;
using SpeechApp.Services;

namespace SpeechApp.Forms;

/// <summary>
/// Ana pencere: solda metni sesli okuma (TTS), sağda konuşmayı metne çevirme (STT).
/// Konuşma işlemleri Services klasöründeki sınıflarda; form yalnızca arayüzü yönetir.
/// </summary>
public partial class MainForm : Form
{
    private TextToSpeechService? _tts;

    // Okunan kelimenin vurgulanması için son vurgulanan aralık
    private int _highlightStart = -1;
    private int _highlightLength;

    public MainForm()
    {
        InitializeComponent();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        InitializeTextToSpeech();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _tts?.Dispose();
    }

    #region Text-to-Speech

    private void InitializeTextToSpeech()
    {
        try
        {
            _tts = new TextToSpeechService();
            _tts.StateChanged += Tts_StateChanged;
            _tts.WordSpoken += Tts_WordSpoken;
            _tts.SpeakCompleted += Tts_SpeakCompleted;

            List<string> voices = _tts.GetVoiceNames();
            cmbVoices.Items.AddRange(voices.ToArray());

            if (voices.Count > 0)
            {
                cmbVoices.SelectedIndex = 0;
            }
            else
            {
                ShowWarning("Bu bilgisayarda yüklü bir konuşma sesi bulunamadı. Metin okuma çalışmayabilir.");
            }
        }
        catch (Exception ex)
        {
            // Ses aygıtı yoksa veya Windows konuşma bileşenleri eksikse buraya düşer; uygulama kapanmaz.
            _tts = null;
            ShowError($"Metin okuma (TTS) servisi başlatılamadı. Ses çıkış aygıtını kontrol edin.\n\nAyrıntı: {ex.Message}");
        }

        UpdateTtsStatus();
    }

    private void btnSpeak_Click(object? sender, EventArgs e)
    {
        if (_tts == null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(rtbTtsText.Text))
        {
            ShowWarning("Lütfen okunacak metni yazın.");
            rtbTtsText.Focus();
            return;
        }

        ClearHighlight();
        _tts.Speak(rtbTtsText.Text);
        tsslStatus.Text = "Metin okunuyor...";
    }

    /// <summary>Okuma sürüyorsa duraklatır, duraklatılmışsa devam ettirir.</summary>
    private void btnPause_Click(object? sender, EventArgs e)
    {
        if (_tts == null)
        {
            return;
        }

        if (_tts.State == SynthesizerState.Speaking)
        {
            _tts.Pause();
        }
        else if (_tts.State == SynthesizerState.Paused)
        {
            _tts.Resume();
        }
    }

    private void btnStopSpeaking_Click(object? sender, EventArgs e)
    {
        _tts?.Stop();
    }

    private void btnClearTts_Click(object? sender, EventArgs e)
    {
        _tts?.Stop();
        _highlightStart = -1;
        rtbTtsText.Clear();
        rtbTtsText.Focus();
    }

    private void cmbVoices_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_tts == null || cmbVoices.SelectedItem is not string voice)
        {
            return;
        }

        try
        {
            _tts.SelectVoice(voice);
            tsslStatus.Text = $"Seçilen ses: {voice}";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            ShowError($"Bu ses seçilemedi.\n\nAyrıntı: {ex.Message}");
        }
    }

    private void tbRate_ValueChanged(object? sender, EventArgs e)
    {
        lblRateValue.Text = tbRate.Value.ToString();
        if (_tts != null)
        {
            _tts.Rate = tbRate.Value;
        }
    }

    private void tbVolume_ValueChanged(object? sender, EventArgs e)
    {
        lblVolumeValue.Text = tbVolume.Value.ToString();
        if (_tts != null)
        {
            _tts.Volume = tbVolume.Value;
        }
    }

    private void Tts_StateChanged(object? sender, SynthesizerState state)
    {
        RunOnUiThread(UpdateTtsStatus);
    }

    private void Tts_WordSpoken(object? sender, SpeakProgressEventArgs e)
    {
        RunOnUiThread(() => HighlightWord(e.CharacterPosition, e.CharacterCount));
    }

    private void Tts_SpeakCompleted(object? sender, bool cancelled)
    {
        RunOnUiThread(() =>
        {
            ClearHighlight();
            tsslStatus.Text = cancelled ? "Okuma durduruldu." : "Okuma tamamlandı.";
        });
    }

    /// <summary>Okunmakta olan kelimeyi sarı arka planla işaretler.</summary>
    private void HighlightWord(int start, int length)
    {
        ClearHighlight();

        if (start < 0 || start + length > rtbTtsText.TextLength)
        {
            return;
        }

        SetTextBackColor(start, length, Color.Yellow);
        _highlightStart = start;
        _highlightLength = length;
    }

    private void ClearHighlight()
    {
        if (_highlightStart >= 0 && _highlightStart + _highlightLength <= rtbTtsText.TextLength)
        {
            SetTextBackColor(_highlightStart, _highlightLength, rtbTtsText.BackColor);
        }

        _highlightStart = -1;
    }

    private void SetTextBackColor(int start, int length, Color color)
    {
        // Kullanıcının imleç konumu korunur
        int selectionStart = rtbTtsText.SelectionStart;
        int selectionLength = rtbTtsText.SelectionLength;

        rtbTtsText.Select(start, length);
        rtbTtsText.SelectionBackColor = color;
        rtbTtsText.Select(selectionStart, selectionLength);
    }

    /// <summary>TTS butonlarını ve durum göstergesini sentezleyicinin durumuna göre günceller.</summary>
    private void UpdateTtsStatus()
    {
        bool available = _tts != null;
        SynthesizerState state = _tts?.State ?? SynthesizerState.Ready;

        btnSpeak.Enabled = available;
        btnPause.Enabled = available && state != SynthesizerState.Ready;
        btnStopSpeaking.Enabled = available && state != SynthesizerState.Ready;
        btnPause.Text = state == SynthesizerState.Paused ? "▶ Devam Et" : "Duraklat";

        switch (state)
        {
            case SynthesizerState.Speaking:
                pnlTtsIndicator.BackColor = Color.LimeGreen;
                lblTtsStatus.Text = "Okunuyor...";
                lblTtsStatus.ForeColor = Color.Green;
                break;

            case SynthesizerState.Paused:
                pnlTtsIndicator.BackColor = Color.Orange;
                lblTtsStatus.Text = "Duraklatıldı";
                lblTtsStatus.ForeColor = Color.DarkOrange;
                break;

            default:
                pnlTtsIndicator.BackColor = Color.Gray;
                lblTtsStatus.Text = available ? "Hazır" : "TTS kullanılamıyor";
                lblTtsStatus.ForeColor = SystemColors.ControlText;
                break;
        }
    }

    #endregion

    #region Yardımcı metotlar

    private void ShowError(string message)
    {
        tsslStatus.Text = "Hata oluştu.";
        MessageBox.Show(message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void ShowWarning(string message)
    {
        MessageBox.Show(message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    /// <summary>
    /// Konuşma motorlarının olayları arka plan iş parçacığından gelebilir.
    /// Kontroller yalnızca UI iş parçacığından güncellenebildiği için BeginInvoke kullanılır.
    /// </summary>
    private void RunOnUiThread(Action action)
    {
        if (IsDisposed || !IsHandleCreated)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(action);
        }
        else
        {
            action();
        }
    }

    #endregion
}
