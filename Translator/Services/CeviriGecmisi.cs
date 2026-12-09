using System.Text;
using Translator.Models;

namespace Translator.Services;

/// <summary>Yapılan çevirilerin listesi; dosyaya kaydedilebilir.</summary>
public class CeviriGecmisi
{
    private readonly List<CeviriSonucu> _kayitlar = new();

    public IReadOnlyList<CeviriSonucu> Kayitlar => _kayitlar;

    public event Action? Degisti;

    public void Ekle(CeviriSonucu sonuc)
    {
        _kayitlar.Insert(0, sonuc); // en yeni en üstte
        Degisti?.Invoke();
    }

    public void Temizle()
    {
        _kayitlar.Clear();
        Degisti?.Invoke();
    }

    public void DosyayaKaydet(string yol)
    {
        using var yazici = new StreamWriter(yol, false, new UTF8Encoding(true));
        yazici.WriteLine($"# YMH219 Translator - Çeviri geçmişi ({DateTime.Now:dd.MM.yyyy HH:mm})");
        yazici.WriteLine();
        foreach (var kayit in _kayitlar.AsEnumerable().Reverse())
        {
            yazici.WriteLine(kayit.ToString());
            yazici.WriteLine();
        }
    }
}
