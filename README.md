# YMH219 – Speech-to-Text ve Text-to-Speech Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

Ses ve metin arasında çift yönlü dönüşüm yapan bir Windows Forms uygulaması:

- **Text-to-Speech (TTS):** Yazılan metni seçilen Windows sesiyle sesli okur.
- **Speech-to-Text (STT):** Mikrofondan alınan konuşmayı Windows konuşma tanıma motoruyla metne çevirir.

## Kullanılan Teknolojiler

| Teknoloji / Paket | Açıklama |
|-------------------|----------|
| C# / .NET 8 (`net8.0-windows`) | Uygulama dili ve çalışma ortamı |
| Windows Forms | Arayüz |
| **System.Speech** (NuGet, 8.0.0) | `SpeechSynthesizer` (TTS) ve `SpeechRecognitionEngine` (STT) |
| `System.IO.StreamWriter` | Dönüştürülen metnin .txt olarak kaydedilmesi |

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, Visual Studio 2022 veya 2026 (".NET masaüstü geliştirme" iş yükü)
ya da .NET 8 (veya daha yeni) SDK, hoparlör ve mikrofon.

**Visual Studio ile:**
1. Depoyu klonlayın: `git clone https://github.com/erenmente/YMH219-SpeechApp.git`
2. `YMH219-SpeechApp.sln` dosyasını açın (NuGet paketi otomatik yüklenir).
3. `F5` ile çalıştırın.

**Komut satırı ile:**
```bash
git clone https://github.com/erenmente/YMH219-SpeechApp.git
cd YMH219-SpeechApp
dotnet run --project SpeechApp
```

**Konuşma tanıma için Windows ayarları:**
- *Ayarlar → Gizlilik ve güvenlik → Mikrofon*: masaüstü uygulamalarının mikrofona erişimi açık olmalı.
- *Ayarlar → Saat ve dil → Konuşma*: en az bir konuşma tanıma dili yüklü olmalı. Windows'un masaüstü
  konuşma tanıma motoru Türkçeyi desteklemediği için genellikle **English (United States)** kullanılır.

## Temel Özellikler

**Text-to-Speech**
- Metni okutma, **Duraklat / Devam Et**, **Durdur** ve **Temizle**
- Yüklü Windows seslerinden seçim (ör. Microsoft Zira, David; Türkçe dil paketi varsa Tolga)
- Hız (-10…10) ve ses düzeyi (0…100) ayarı
- Okunan kelime metin içinde **sarı arka planla vurgulanır**
- Durum göstergesi: Hazır / Okunuyor / Duraklatıldı

**Speech-to-Text**
- Tanıma dili seçimi, **Dinlemeyi Başlat / Durdur**, **Temizle**
- Tanınan cümleler metin alanına aktarılır
- Tanıma geçmişi **zaman damgası ve güven skoruyla** listelenir
- Konuşurken anlık tahmin ve **mikrofon ses seviyesi** gösterilir
- Kırmızı "Dinleniyor" göstergesi
- Dönüştürülen metni ve geçmişi **.txt dosyasına kaydetme**

**Hata yönetimi:** Ses çıkışı, konuşma tanıma motoru veya mikrofon bulunamadığında uygulama kapanmaz;
kullanıcıya ne yapması gerektiğini açıklayan bir mesaj gösterilir.

## Sınıf Tasarımı

```
SpeechApp/
├── Program.cs
├── Forms/
│   ├── MainForm.cs                 # Arayüz olayları, durum göstergeleri
│   └── MainForm.Designer.cs
├── Models/
│   └── RecognitionEntry.cs         # Tanınan cümle: zaman, metin, güven skoru
└── Services/
    ├── TextToSpeechService.cs      # SpeechSynthesizer sarmalayıcısı (IDisposable)
    ├── SpeechToTextService.cs      # SpeechRecognitionEngine sarmalayıcısı (IDisposable)
    ├── SpeechServiceException.cs   # Kullanıcıya gösterilebilir özel istisna sınıfı
    └── TranscriptFileService.cs    # Metni .txt'ye kaydetme
```

- **Kapsülleme:** Windows konuşma API'leri servis sınıflarının içinde gizlidir; form yalnızca `Speak()`,
  `Pause()`, `Start()`, `Stop()` gibi basit metotları çağırır.
- **Olaylar:** Servisler `StateChanged`, `WordSpoken`, `TextRecognized`, `AudioLevelChanged` gibi olaylarla
  formu bilgilendirir; form bu olayları `BeginInvoke` ile UI iş parçacığında işler.
- **Kaynak yönetimi:** Her iki servis de `IDisposable` uygular ve form kapanırken serbest bırakılır.
- **Özel istisna:** Teknik hatalar `SpeechServiceException` içine sarılarak anlaşılır mesajla bildirilir.

## Ekran Görüntüleri

| Metni sesli okuma (TTS) | Konuşmayı metne çevirme (STT) |
|-------------------------|-------------------------------|
| ![TTS](docs/screenshots/01-tts.png) | ![STT](docs/screenshots/02-stt.png) |

> İkinci görüntüde tanıma sonuçlarının güven skoru düşüktür (%0-1): test, sanal makine mikrofonu ve
> kullanıcıya göre eğitilmemiş Windows dikte motoruyla yapılmıştır. Tanıma, zaman damgası ve güven skoru
> listeleme işlevleri ise beklendiği gibi çalışmaktadır.

## Bilinen Sınırlamalar / Geliştirme Notları

- `System.Speech` yalnızca Windows'ta çalışır.
- Windows masaüstü konuşma tanıma motoru Türkçeyi desteklemez; tanıma doğruluğu mikrofon kalitesine ve
  ortam gürültüsüne bağlıdır.
- Kullanılabilir TTS sesleri bilgisayarda yüklü dil paketlerine bağlıdır.
- Olası geliştirme: Azure Speech gibi bulut servisleriyle Türkçe konuşma tanıma desteği.

## Öğrenci Bilgileri

- **Ad Soyad:** Muhammet Eren Mente
- **Öğrenci No:** 250542026
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
