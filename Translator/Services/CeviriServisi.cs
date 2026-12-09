using System.Net;
using System.Text.Json;
using Translator.Models;

namespace Translator.Services;

/// <summary>
/// MyMemory çeviri API'sine (ücretsiz, anahtarsız) HttpClient ile istek atan servis.
/// API: GET https://api.mymemory.translated.net/get?q=METIN&amp;langpair=tr|en
/// </summary>
public sealed class CeviriServisi : IDisposable
{
    public const string VarsayilanAdres = "https://api.mymemory.translated.net/";
    public const int MaksimumUzunluk = 500; // MyMemory tek istekte en fazla ~500 karakter kabul eder

    private readonly HttpClient _http;

    public CeviriServisi() : this(VarsayilanAdres) { }

    /// <summary>Adres parametresi test için (ör. çevrimdışı durumu denemek) değiştirilebilir.</summary>
    public CeviriServisi(string apiAdresi)
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(apiAdresi),
            Timeout = TimeSpan.FromSeconds(15)
        };
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
    }

    /// <summary>
    /// Metni asenkron çevirir. Hata durumunda her zaman CeviriHatasi fırlatır
    /// (iptal edilirse OperationCanceledException).
    /// </summary>
    public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default)
    {
        metin = metin.Trim();
        if (metin.Length == 0)
            throw new CeviriHatasi("Çevrilecek bir metin yazın.");
        if (metin.Length > MaksimumUzunluk)
            throw new CeviriHatasi($"Metin en fazla {MaksimumUzunluk} karakter olabilir (şu an {metin.Length}).");
        if (kaynak.Kod == hedef.Kod)
            throw new CeviriHatasi("Kaynak ve hedef dil aynı olamaz.");

        string adres = $"get?q={Uri.EscapeDataString(metin)}&langpair={kaynak.Kod}|{hedef.Kod}";

        HttpResponseMessage cevap;
        try
        {
            cevap = await _http.GetAsync(adres, iptal);
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriHatasi("Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new CeviriHatasi("Çeviri servisi zamanında cevap vermedi (zaman aşımı). Tekrar deneyin.", ex);
        }

        using (cevap)
        {
            if (cevap.StatusCode == HttpStatusCode.TooManyRequests)
                throw new CeviriHatasi("Günlük ücretsiz çeviri sınırı doldu. Daha sonra tekrar deneyin.");
            if (!cevap.IsSuccessStatusCode)
                throw new CeviriHatasi($"Çeviri servisi hata döndürdü (HTTP {(int)cevap.StatusCode}).");

            string json = await cevap.Content.ReadAsStringAsync(iptal);
            return CevabiCozumle(json, metin, kaynak, hedef);
        }
    }

    /// <summary>JSON cevabını System.Text.Json ile çözümler ve sonuç nesnesine çevirir.</summary>
    internal static CeviriSonucu CevabiCozumle(string json, string metin, Dil kaynak, Dil hedef)
    {
        MyMemoryCevap? veri;
        try
        {
            veri = JsonSerializer.Deserialize<MyMemoryCevap>(json);
        }
        catch (JsonException ex)
        {
            throw new CeviriHatasi("Servisten beklenmeyen bir cevap geldi.", ex);
        }

        if (veri == null || veri.DurumKodu != 200 || string.IsNullOrWhiteSpace(veri.ResponseData?.TranslatedText))
        {
            string ayrinti = string.IsNullOrWhiteSpace(veri?.ResponseDetails) ? "bilinmeyen hata" : veri!.ResponseDetails!;
            if (veri?.QuotaFinished == true)
                ayrinti = "günlük ücretsiz çeviri sınırı doldu";
            throw new CeviriHatasi($"Çeviri yapılamadı: {ayrinti}");
        }

        string ceviri = WebUtility.HtmlDecode(veri.ResponseData!.TranslatedText!);
        return new CeviriSonucu(DateTime.Now, kaynak, hedef, metin, ceviri, veri.ResponseData.Match);
    }

    public void Dispose() => _http.Dispose();
}
