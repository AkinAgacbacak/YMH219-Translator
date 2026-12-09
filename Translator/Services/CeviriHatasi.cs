namespace Translator.Services;

/// <summary>
/// Çeviri sırasında oluşan, kullanıcıya gösterilebilecek anlaşılır hata.
/// Form sadece bu türü yakalar; teknik ayrıntı InnerException'da kalır.
/// </summary>
public class CeviriHatasi : Exception
{
    public CeviriHatasi(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
}
