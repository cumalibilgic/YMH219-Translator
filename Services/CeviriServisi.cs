using System.Net;
using System.Text.Json;
using Translator.Models;

namespace Translator.Services;

/// <summary>
/// MyMemory (anahtarsız, ücretsiz) çeviri API'sine bağlanan servis sınıfı.
/// Tüm ağ ve JSON işlemleri burada kapsüllenir; arayüz yalnızca <see cref="CevirAsync"/> çağırır.
/// </summary>
public sealed class CeviriServisi : IDisposable
{
    private const string Adres = "https://api.mymemory.translated.net/get";
    public const int EnFazlaKarakter = 500; // MyMemory tek istekte en fazla 500 bayt/karakter kabul eder

    private readonly HttpClient _http;

    public CeviriServisi(HttpClient? http = null)
    {
        _http = http ?? new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
    }

    public async Task<string> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new CeviriHatasi("Lütfen çevrilecek bir metin girin.");
        if (metin.Length > EnFazlaKarakter)
            throw new CeviriHatasi($"Metin en fazla {EnFazlaKarakter} karakter olabilir (şu an {metin.Length}).");
        if (kaynak.Kod == hedef.Kod)
            throw new CeviriHatasi("Kaynak ve hedef dil aynı olamaz.");

        var url = $"{Adres}?q={Uri.EscapeDataString(metin)}&langpair={kaynak.Kod}|{hedef.Kod}";

        try
        {
            using var cevap = await _http.GetAsync(url, iptal).ConfigureAwait(false);
            if (!cevap.IsSuccessStatusCode)
                throw new CeviriHatasi($"Servis hata döndürdü: {(int)cevap.StatusCode} {cevap.ReasonPhrase}");

            var json = await cevap.Content.ReadAsStringAsync(iptal).ConfigureAwait(false);
            return Ayikla(json);
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriHatasi("Sunucuya ulaşılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new CeviriHatasi("İstek zaman aşımına uğradı. Lütfen tekrar deneyin.", ex);
        }
        catch (JsonException ex)
        {
            throw new CeviriHatasi("Servisten gelen cevap çözümlenemedi.", ex);
        }
    }

    /// <summary>MyMemory JSON cevabından çeviri metnini çıkarır.</summary>
    internal static string Ayikla(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var kok = doc.RootElement;

        // responseStatus bazen sayı, bazen metin ("200") olarak gelir
        int durum = 200;
        if (kok.TryGetProperty("responseStatus", out var d))
        {
            durum = d.ValueKind == JsonValueKind.Number
                ? d.GetInt32()
                : int.TryParse(d.GetString(), out var n) ? n : 200;
        }

        if (durum != 200)
        {
            var detay = kok.TryGetProperty("responseDetails", out var rd) ? rd.GetString() : null;
            throw new CeviriHatasi($"Servis çeviriyi reddetti ({durum}): {detay}");
        }

        if (!kok.TryGetProperty("responseData", out var veri) ||
            !veri.TryGetProperty("translatedText", out var metin))
            throw new CeviriHatasi("Servisten beklenmeyen biçimde bir cevap geldi.");

        var sonuc = metin.GetString();
        if (string.IsNullOrWhiteSpace(sonuc))
            throw new CeviriHatasi("Servis boş bir çeviri döndürdü.");
        if (sonuc.StartsWith("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase))
            throw new CeviriHatasi("Servisin günlük ücretsiz çeviri sınırı doldu. Lütfen daha sonra tekrar deneyin.");

        return WebUtility.HtmlDecode(sonuc);
    }

    public void Dispose() => _http.Dispose();
}
