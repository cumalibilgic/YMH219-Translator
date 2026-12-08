namespace Translator.Models;

/// <summary>Arayüzde gösterilen bir dili ve API'nin beklediği dil kodunu temsil eder.</summary>
public sealed class Dil
{
    public string Ad { get; }
    public string Kod { get; }

    public Dil(string ad, string kod)
    {
        Ad = ad;
        Kod = kod;
    }

    public override string ToString() => Ad;

    public static IReadOnlyList<Dil> Hepsi { get; } = new List<Dil>
    {
        new("Türkçe", "tr"),
        new("İngilizce", "en"),
        new("Almanca", "de"),
        new("Fransızca", "fr"),
        new("İspanyolca", "es"),
        new("İtalyanca", "it"),
        new("Rusça", "ru"),
        new("Arapça", "ar"),
        new("Japonca", "ja"),
        new("Portekizce", "pt"),
    };
}
