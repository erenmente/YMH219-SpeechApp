using System.Speech.Synthesis;

namespace SpeechApp.Services;

/// <summary>
/// Windows'un konuşma sentezleyicisini (SpeechSynthesizer) saran sınıf.
/// Metni sesli okur; duraklatma, devam etme, durdurma, ses seçimi, hız ve ses düzeyi ayarı sağlar.
/// IDisposable: sentezleyici yönetilmeyen kaynak (ses aygıtı) kullandığı için iş bitince serbest bırakılmalıdır.
/// </summary>
public class TextToSpeechService : IDisposable
{
    private readonly SpeechSynthesizer _synthesizer = new();

    public TextToSpeechService()
    {
        _synthesizer.SetOutputToDefaultAudioDevice();

        _synthesizer.StateChanged += (_, e) => StateChanged?.Invoke(this, e.State);
        _synthesizer.SpeakProgress += (_, e) => WordSpoken?.Invoke(this, e);
        _synthesizer.SpeakCompleted += (_, e) => SpeakCompleted?.Invoke(this, e.Cancelled);
    }

    /// <summary>Sentezleyicinin durumu: Ready (hazır), Speaking (okuyor), Paused (duraklatıldı).</summary>
    public SynthesizerState State => _synthesizer.State;

    /// <summary>Durum değiştiğinde tetiklenir.</summary>
    public event EventHandler<SynthesizerState>? StateChanged;

    /// <summary>Her kelime okunmaya başladığında tetiklenir (metin içindeki konumu ile).</summary>
    public event EventHandler<SpeakProgressEventArgs>? WordSpoken;

    /// <summary>Okuma bittiğinde tetiklenir. Parametre: kullanıcı durdurduysa true.</summary>
    public event EventHandler<bool>? SpeakCompleted;

    /// <summary>Bilgisayarda yüklü ve etkin konuşma seslerinin adları.</summary>
    public List<string> GetVoiceNames()
    {
        return _synthesizer.GetInstalledVoices()
            .Where(v => v.Enabled)
            .Select(v => $"{v.VoiceInfo.Name} ({v.VoiceInfo.Culture.Name})")
            .ToList();
    }

    /// <summary>GetVoiceNames() listesindeki bir sesi seçer.</summary>
    public void SelectVoice(string displayName)
    {
        // "Microsoft Zira Desktop (en-US)" -> "Microsoft Zira Desktop"
        int index = displayName.LastIndexOf(" (", StringComparison.Ordinal);
        string voiceName = index > 0 ? displayName[..index] : displayName;
        _synthesizer.SelectVoice(voiceName);
    }

    /// <summary>Konuşma hızı: -10 (en yavaş) ile 10 (en hızlı) arası.</summary>
    public int Rate
    {
        get => _synthesizer.Rate;
        set => _synthesizer.Rate = Math.Clamp(value, -10, 10);
    }

    /// <summary>Ses düzeyi: 0 ile 100 arası.</summary>
    public int Volume
    {
        get => _synthesizer.Volume;
        set => _synthesizer.Volume = Math.Clamp(value, 0, 100);
    }

    /// <summary>Metni arka planda okumaya başlar (arayüz donmaz).</summary>
    public void Speak(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Okunacak metin boş olamaz.", nameof(text));
        }

        Stop();
        _synthesizer.SpeakAsync(text);
    }

    public void Pause()
    {
        if (_synthesizer.State == SynthesizerState.Speaking)
        {
            _synthesizer.Pause();
        }
    }

    public void Resume()
    {
        if (_synthesizer.State == SynthesizerState.Paused)
        {
            _synthesizer.Resume();
        }
    }

    /// <summary>Okumayı tamamen durdurur.</summary>
    public void Stop()
    {
        // Duraklatılmış sentezleyici iptal edilmeden önce devam ettirilmelidir; aksi hâlde takılı kalır.
        if (_synthesizer.State == SynthesizerState.Paused)
        {
            _synthesizer.Resume();
        }

        _synthesizer.SpeakAsyncCancelAll();
    }

    public void Dispose()
    {
        Stop();
        _synthesizer.Dispose();
    }
}
