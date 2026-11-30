namespace SpeechApp.Services;

/// <summary>
/// Konuşma servisleriyle ilgili, kullanıcıya gösterilebilecek anlaşılır hata.
/// Teknik istisna (ör. InvalidOperationException) InnerException içinde saklanır.
/// </summary>
public class SpeechServiceException : Exception
{
    public SpeechServiceException(string message)
        : base(message)
    {
    }

    public SpeechServiceException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
