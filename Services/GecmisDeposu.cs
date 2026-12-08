using System.Text;
using Translator.Models;

namespace Translator.Services;

/// <summary>Çeviri geçmişini bellekte tutar ve metin dosyasına kaydeder.</summary>
public sealed class GecmisDeposu
{
    private readonly List<CeviriKaydi> _kayitlar = new();

    public IReadOnlyList<CeviriKaydi> Kayitlar => _kayitlar;

    public void Ekle(CeviriKaydi kayit) => _kayitlar.Add(kayit);

    public void Temizle() => _kayitlar.Clear();

    public void DosyayaKaydet(string yol) =>
        File.WriteAllLines(yol, _kayitlar.Select(k => k.ToString()), Encoding.UTF8);
}
