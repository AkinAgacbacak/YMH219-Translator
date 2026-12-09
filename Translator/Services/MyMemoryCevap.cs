using System.Text.Json;
using System.Text.Json.Serialization;

namespace Translator.Services;

/// <summary>
/// MyMemory API'sinin JSON cevabı (sadece kullandığımız alanlar).
/// Örnek: {"responseData":{"translatedText":"Hello world","match":0.99},"responseStatus":200,"responseDetails":""}
/// </summary>
internal class MyMemoryCevap
{
    [JsonPropertyName("responseData")]
    public MyMemoryVeri? ResponseData { get; set; }

    /// <summary>Başarıda 200 (sayı), hatada bazen "403" gibi metin gelir; bu yüzden JsonElement.</summary>
    [JsonPropertyName("responseStatus")]
    public JsonElement ResponseStatus { get; set; }

    [JsonPropertyName("responseDetails")]
    public string? ResponseDetails { get; set; }

    [JsonPropertyName("quotaFinished")]
    public bool? QuotaFinished { get; set; }

    public int DurumKodu => ResponseStatus.ValueKind switch
    {
        JsonValueKind.Number => ResponseStatus.GetInt32(),
        JsonValueKind.String when int.TryParse(ResponseStatus.GetString(), out int k) => k,
        _ => 0
    };
}

internal class MyMemoryVeri
{
    [JsonPropertyName("translatedText")]
    public string? TranslatedText { get; set; }

    [JsonPropertyName("match")]
    public double Match { get; set; }
}
