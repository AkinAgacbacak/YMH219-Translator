namespace Translator.Models;

/// <summary>Bir dil: API'ye giden kod (ör. "tr") ve ekranda görünen ad.</summary>
public record Dil(string Kod, string Ad, string KulturKodu)
{
    public override string ToString() => $"{Ad} ({Kod})";

    /// <summary>Hazır dil listesi (menüden kolay seçim için).</summary>
    public static readonly IReadOnlyList<Dil> Liste = new List<Dil>
    {
        new("tr", "Türkçe", "tr-TR"),
        new("en", "İngilizce", "en-US"),
        new("de", "Almanca", "de-DE"),
        new("fr", "Fransızca", "fr-FR"),
        new("es", "İspanyolca", "es-ES"),
        new("it", "İtalyanca", "it-IT"),
        new("pt", "Portekizce", "pt-PT"),
        new("ru", "Rusça", "ru-RU"),
        new("ar", "Arapça", "ar-SA"),
        new("ja", "Japonca", "ja-JP"),
        new("ko", "Korece", "ko-KR"),
        new("zh-CN", "Çince (Basitleştirilmiş)", "zh-CN"),
        new("nl", "Felemenkçe", "nl-NL"),
        new("az", "Azerbaycan Türkçesi", "az-Latn-AZ"),
    };

    public static Dil Bul(string kod) => Liste.First(d => d.Kod == kod);
}
