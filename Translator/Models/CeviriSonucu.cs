namespace Translator.Models;

/// <summary>Tamamlanmış bir çeviri (geçmişte de bu nesne tutulur).</summary>
public record CeviriSonucu(DateTime Zaman, Dil Kaynak, Dil Hedef, string KaynakMetin, string Ceviri, double Eslesme)
{
    public string DilCifti => $"{Kaynak.Kod} → {Hedef.Kod}";

    public override string ToString() =>
        $"[{Zaman:dd.MM.yyyy HH:mm:ss}] {Kaynak.Ad} -> {Hedef.Ad}{Environment.NewLine}" +
        $"  {KaynakMetin}{Environment.NewLine}  => {Ceviri}";
}
