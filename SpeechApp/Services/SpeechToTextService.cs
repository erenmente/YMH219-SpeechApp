using System.Globalization;
using System.Speech.Recognition;
using SpeechApp.Models;

namespace SpeechApp.Services;

/// <summary>
/// Windows'un konuşma tanıma motorunu (SpeechRecognitionEngine) saran sınıf.
/// Mikrofondan sürekli dinler ve tanınan cümleleri olay (event) ile bildirir.
/// </summary>
public class SpeechToTextService : IDisposable
{
    private SpeechRecognitionEngine? _engine;

    public bool IsListening { get; private set; }

    /// <summary>Bir cümle tanındığında tetiklenir.</summary>
    public event EventHandler<RecognitionEntry>? TextRecognized;

    /// <summary>Konuşma sürerken motorun o anki tahmini (henüz kesinleşmemiş metin).</summary>
    public event EventHandler<string>? Hypothesized;

    /// <summary>Mikrofon ses seviyesi değiştiğinde (0-100) tetiklenir.</summary>
    public event EventHandler<int>? AudioLevelChanged;

    /// <summary>Dinleme durduğunda tetiklenir.</summary>
    public event EventHandler? ListeningStopped;

    /// <summary>Bilgisayarda yüklü konuşma tanıma dillerinin kodları (ör. "en-US").</summary>
    public static List<string> GetInstalledLanguages()
    {
        try
        {
            return SpeechRecognitionEngine.InstalledRecognizers()
                .Select(r => r.Culture.Name)
                .Distinct()
                .ToList();
        }
        catch (Exception ex) when (ex is InvalidOperationException or PlatformNotSupportedException)
        {
            return new List<string>();
        }
    }

    /// <summary>
    /// Seçilen dilde mikrofonu dinlemeye başlar.
    /// Tanıma motoru veya mikrofon bulunamazsa SpeechServiceException fırlatır.
    /// </summary>
    public void Start(string languageCode)
    {
        if (IsListening)
        {
            return;
        }

        try
        {
            _engine = new SpeechRecognitionEngine(new CultureInfo(languageCode));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or PlatformNotSupportedException)
        {
            throw new SpeechServiceException(
                $"'{languageCode}' dili için konuşma tanıma motoru bulunamadı.\n" +
                "Windows Ayarlar > Saat ve dil > Konuşma bölümünden konuşma tanıma dilini yükleyin.", ex);
        }

        try
        {
            // Serbest konuşma (dikte) dilbilgisi: belirli komutlar değil, her türlü cümle tanınır.
            _engine.LoadGrammar(new DictationGrammar());
            _engine.SetInputToDefaultAudioDevice();
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or PlatformNotSupportedException)
        {
            DisposeEngine();
            throw new SpeechServiceException(
                "Mikrofona erişilemedi. Bir mikrofonun bağlı olduğundan ve Windows gizlilik ayarlarında " +
                "mikrofon izninin açık olduğundan emin olun.", ex);
        }

        _engine.SpeechRecognized += Engine_SpeechRecognized;
        _engine.SpeechHypothesized += Engine_SpeechHypothesized;
        _engine.AudioLevelUpdated += Engine_AudioLevelUpdated;
        _engine.RecognizeCompleted += Engine_RecognizeCompleted;

        // Multiple: tek cümleden sonra durmaz, Stop() çağrılana kadar dinler.
        _engine.RecognizeAsync(RecognizeMode.Multiple);
        IsListening = true;
    }

    /// <summary>Dinlemeyi durdurur (o anda söylenen cümle tamamlanır).</summary>
    public void Stop()
    {
        if (!IsListening || _engine == null)
        {
            return;
        }

        _engine.RecognizeAsyncStop();
    }

    private void Engine_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
    {
        TextRecognized?.Invoke(this, new RecognitionEntry(e.Result.Text, e.Result.Confidence));
    }

    private void Engine_SpeechHypothesized(object? sender, SpeechHypothesizedEventArgs e)
    {
        Hypothesized?.Invoke(this, e.Result.Text);
    }

    private void Engine_AudioLevelUpdated(object? sender, AudioLevelUpdatedEventArgs e)
    {
        AudioLevelChanged?.Invoke(this, e.AudioLevel);
    }

    private void Engine_RecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
    {
        IsListening = false;
        DisposeEngine();
        ListeningStopped?.Invoke(this, EventArgs.Empty);
    }

    private void DisposeEngine()
    {
        if (_engine == null)
        {
            return;
        }

        _engine.SpeechRecognized -= Engine_SpeechRecognized;
        _engine.SpeechHypothesized -= Engine_SpeechHypothesized;
        _engine.AudioLevelUpdated -= Engine_AudioLevelUpdated;
        _engine.RecognizeCompleted -= Engine_RecognizeCompleted;
        _engine.Dispose();
        _engine = null;
    }

    public void Dispose()
    {
        if (IsListening && _engine != null)
        {
            _engine.RecognizeAsyncCancel();
        }

        IsListening = false;
        DisposeEngine();
    }
}
