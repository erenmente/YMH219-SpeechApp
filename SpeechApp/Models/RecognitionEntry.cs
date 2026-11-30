namespace SpeechApp.Models;

/// <summary>
/// Konuşma tanıma motorunun tanıdığı tek bir cümle: zaman, metin ve güven skoru.
/// </summary>
public class RecognitionEntry
{
    public DateTime Timestamp { get; }
    public string Text { get; }

    /// <summary>Motorun sonuçtan ne kadar emin olduğu (0.0 - 1.0).</summary>
    public float Confidence { get; }

    public RecognitionEntry(string text, float confidence)
    {
        Timestamp = DateTime.Now;
        Text = text;
        Confidence = confidence;
    }

    /// <summary>ListBox'ta gösterilen biçim: [17:05:12] merhaba dünya (%87)</summary>
    public override string ToString()
    {
        return $"[{Timestamp:HH:mm:ss}] {Text} (%{Confidence * 100:0})";
    }
}
