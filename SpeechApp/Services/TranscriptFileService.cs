using System.Text;
using SpeechApp.Models;

namespace SpeechApp.Services;

/// <summary>
/// Konuşmadan dönüştürülen metni ve zaman damgalı tanıma geçmişini .txt dosyasına yazar.
/// </summary>
public class TranscriptFileService
{
    public string CreateDefaultFileName()
    {
        return $"konusma_metni_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
    }

    /// <summary>Dosya hataları (izin, kullanımda vb.) çağıran tarafa iletilir.</summary>
    public void Save(string filePath, string text, IEnumerable<RecognitionEntry> entries)
    {
        using var writer = new StreamWriter(filePath, append: false, Encoding.UTF8);

        writer.WriteLine("# YMH219 Speech App - Konuşmadan Metne Dönüştürülen Metin");
        writer.WriteLine($"# Kayıt zamanı: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        writer.WriteLine();
        writer.WriteLine(text.Trim());
        writer.WriteLine();
        writer.WriteLine("# Tanıma geçmişi (zaman, metin, güven skoru)");

        foreach (RecognitionEntry entry in entries)
        {
            writer.WriteLine(entry.ToString());
        }
    }
}
