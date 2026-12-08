namespace Translator.Services;

/// <summary>Çeviri sırasında oluşan, kullanıcıya gösterilebilecek anlaşılır hata.</summary>
public sealed class CeviriHatasi : Exception
{
    public CeviriHatasi(string message, Exception? inner = null) : base(message, inner) { }
}
