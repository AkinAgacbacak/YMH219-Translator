using System.Globalization;
using System.Speech.Synthesis;

namespace Translator.Services;

/// <summary>Çevrilen metni Windows'un ses motoruyla okur (System.Speech).</summary>
public sealed class SesliOkuyucu : IDisposable
{
    private readonly SpeechSynthesizer _sentezleyici = new();

    public event Action? Bitti;

    public SesliOkuyucu()
    {
        _sentezleyici.SetOutputToDefaultAudioDevice();
        _sentezleyici.SpeakCompleted += (_, _) => Bitti?.Invoke();
    }

    public bool Okuyor => _sentezleyici.State != SynthesizerState.Ready;

    /// <summary>
    /// Metni okur. Hedef dile uygun ses yüklüyse onu seçer; değilse varsayılan sesle okur
    /// ve false döner (form kullanıcıyı uyarır).
    /// </summary>
    public bool Oku(string metin, string kulturKodu)
    {
        Durdur();
        bool uygunSesVar = SesSec(kulturKodu);
        _sentezleyici.SpeakAsync(metin);
        return uygunSesVar;
    }

    public void Durdur() => _sentezleyici.SpeakAsyncCancelAll();

    private bool SesSec(string kulturKodu)
    {
        var dil = new CultureInfo(kulturKodu).TwoLetterISOLanguageName;
        var ses = _sentezleyici.GetInstalledVoices()
            .Where(v => v.Enabled)
            .FirstOrDefault(v => v.VoiceInfo.Culture?.TwoLetterISOLanguageName == dil);

        if (ses?.VoiceInfo.Name is not string ad) return false;
        _sentezleyici.SelectVoice(ad);
        return true;
    }

    public void Dispose() => _sentezleyici.Dispose();
}
