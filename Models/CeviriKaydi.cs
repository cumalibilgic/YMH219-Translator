namespace Translator.Models;

/// <summary>Yapılan bir çevirinin geçmiş kaydı.</summary>
public sealed record CeviriKaydi(DateTime Zaman, string KaynakDil, string HedefDil, string Metin, string Sonuc)
{
    public override string ToString() =>
        $"[{Zaman:HH:mm:ss}] {KaynakDil}→{HedefDil}: {Metin} = {Sonuc}";
}
