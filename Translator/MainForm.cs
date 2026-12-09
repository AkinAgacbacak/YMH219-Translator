using Translator.Models;
using Translator.Services;

namespace Translator;

public partial class MainForm : Form
{
    private readonly CeviriServisi _servis;
    private readonly CeviriGecmisi _gecmis = new();
    private SesliOkuyucu? _okuyucu;
    private CancellationTokenSource? _iptal;
    private CeviriSonucu? _sonCeviri;

    public MainForm() : this(new CeviriServisi()) { }

    public MainForm(CeviriServisi servis)
    {
        _servis = servis;
        InitializeComponent();

        cmbKaynak.Items.AddRange(Dil.Liste.ToArray<object>());
        cmbHedef.Items.AddRange(Dil.Liste.ToArray<object>());
        cmbKaynak.SelectedItem = Dil.Bul("tr");
        cmbHedef.SelectedItem = Dil.Bul("en");

        _gecmis.Degisti += GecmisiGoster;

        try
        {
            _okuyucu = new SesliOkuyucu();
            _okuyucu.Bitti += () => BeginInvoke(() => btnSesli.Text = "🔊 Sesli Oku");
        }
        catch (Exception ex) when (ex is InvalidOperationException or PlatformNotSupportedException)
        {
            btnSesli.Enabled = false; // ses çıkışı yoksa özellik kapalı
        }

        DurumGoster("Hazır. Metni yazıp 'Çevir'e basın (Ctrl+Enter).", DurumTuru.Bilgi);
        ButonlariGuncelle(calisiyor: false);
        KarakterSayisiniGuncelle();
    }

    // =====================================================================
    //  Çeviri
    // =====================================================================

    private async void BtnCevir_Click(object? sender, EventArgs e) => await CevirAsync();

    private async Task CevirAsync()
    {
        if (cmbKaynak.SelectedItem is not Dil kaynak || cmbHedef.SelectedItem is not Dil hedef) return;

        _iptal = new CancellationTokenSource();
        ButonlariGuncelle(calisiyor: true);
        DurumGoster($"Çevriliyor: {kaynak.Ad} → {hedef.Ad} ...", DurumTuru.Calisiyor);

        try
        {
            // await sırasında UI thread serbest kalır, form donmaz.
            var sonuc = await _servis.CevirAsync(txtKaynak.Text, kaynak, hedef, _iptal.Token);

            _sonCeviri = sonuc;
            txtHedef.Text = sonuc.Ceviri;
            lblEslesme.Text = $"Eşleşme: %{sonuc.Eslesme * 100:0}";
            _gecmis.Ekle(sonuc);
            DurumGoster($"Çeviri tamamlandı ({kaynak.Ad} → {hedef.Ad}).", DurumTuru.Basarili);
        }
        catch (CeviriHatasi ex)
        {
            DurumGoster(ex.Message, DurumTuru.Hata);
        }
        catch (OperationCanceledException)
        {
            DurumGoster("Çeviri iptal edildi.", DurumTuru.Bilgi);
        }
        finally
        {
            _iptal.Dispose();
            _iptal = null;
            ButonlariGuncelle(calisiyor: false);
        }
    }

    private void BtnIptal_Click(object? sender, EventArgs e) => _iptal?.Cancel();

    private void BtnDegistir_Click(object? sender, EventArgs e)
    {
        var kaynak = cmbKaynak.SelectedItem;
        cmbKaynak.SelectedItem = cmbHedef.SelectedItem;
        cmbHedef.SelectedItem = kaynak;

        // Çeviri varsa metinleri de yer değiştir.
        if (txtHedef.TextLength > 0)
        {
            (txtKaynak.Text, txtHedef.Text) = (txtHedef.Text, txtKaynak.Text);
        }
    }

    private void BtnTemizle_Click(object? sender, EventArgs e)
    {
        txtKaynak.Clear();
        txtHedef.Clear();
        lblEslesme.Text = "";
        _sonCeviri = null;
        txtKaynak.Focus();
    }

    private void BtnKopyala_Click(object? sender, EventArgs e)
    {
        if (txtHedef.TextLength == 0) return;
        Clipboard.SetText(txtHedef.Text);
        DurumGoster("Çeviri panoya kopyalandı.", DurumTuru.Basarili);
    }

    private void BtnSesli_Click(object? sender, EventArgs e)
    {
        if (_okuyucu == null || txtHedef.TextLength == 0) return;

        if (_okuyucu.Okuyor)
        {
            _okuyucu.Durdur();
            btnSesli.Text = "🔊 Sesli Oku";
            return;
        }

        var hedef = (cmbHedef.SelectedItem as Dil) ?? Dil.Bul("en");
        bool uygunSes = _okuyucu.Oku(txtHedef.Text, hedef.KulturKodu);
        btnSesli.Text = "■ Durdur";
        if (!uygunSes)
            DurumGoster($"{hedef.Ad} ses paketi yüklü değil; varsayılan sesle okunuyor.", DurumTuru.Bilgi);
    }

    private void TxtKaynak_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            if (btnCevir.Enabled) _ = CevirAsync();
        }
    }

    private void TxtKaynak_TextChanged(object? sender, EventArgs e) => KarakterSayisiniGuncelle();

    // =====================================================================
    //  Geçmiş
    // =====================================================================

    private void GecmisiGoster()
    {
        lvGecmis.BeginUpdate();
        lvGecmis.Items.Clear();
        foreach (var k in _gecmis.Kayitlar)
        {
            var item = new ListViewItem(k.Zaman.ToString("HH:mm:ss")) { Tag = k };
            item.SubItems.Add(k.DilCifti);
            item.SubItems.Add(k.KaynakMetin);
            item.SubItems.Add(k.Ceviri);
            lvGecmis.Items.Add(item);
        }
        lvGecmis.EndUpdate();
        grpGecmis.Text = $"Çeviri Geçmişi ({_gecmis.Kayitlar.Count})";
        btnGecmisKaydet.Enabled = btnGecmisTemizle.Enabled = _gecmis.Kayitlar.Count > 0;
    }

    private void LvGecmis_DoubleClick(object? sender, EventArgs e)
    {
        if (lvGecmis.SelectedItems.Count == 0 || lvGecmis.SelectedItems[0].Tag is not CeviriSonucu k) return;
        cmbKaynak.SelectedItem = k.Kaynak;
        cmbHedef.SelectedItem = k.Hedef;
        txtKaynak.Text = k.KaynakMetin;
        txtHedef.Text = k.Ceviri;
        lblEslesme.Text = $"Eşleşme: %{k.Eslesme * 100:0}";
    }

    private void BtnGecmisKaydet_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"ceviri_gecmisi_{DateTime.Now:yyyyMMdd_HHmm}.txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            _gecmis.DosyayaKaydet(dialog.FileName);
            DurumGoster("Geçmiş kaydedildi: " + Path.GetFileName(dialog.FileName), DurumTuru.Basarili);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            DurumGoster("Dosya yazılamadı: " + ex.Message, DurumTuru.Hata);
        }
    }

    private void BtnGecmisTemizle_Click(object? sender, EventArgs e)
    {
        if (MessageBox.Show("Çeviri geçmişi silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            _gecmis.Temizle();
    }

    // =====================================================================
    //  Geri bildirim
    // =====================================================================

    private enum DurumTuru { Bilgi, Calisiyor, Basarili, Hata }

    private void DurumGoster(string mesaj, DurumTuru tur)
    {
        lblDurum.Text = (tur == DurumTuru.Hata ? "⚠ " : tur == DurumTuru.Basarili ? "✔ " : "") + mesaj;
        (pnlDurum.BackColor, lblDurum.ForeColor) = tur switch
        {
            DurumTuru.Hata => (Color.FromArgb(253, 226, 226), Color.FromArgb(160, 20, 20)),
            DurumTuru.Basarili => (Color.FromArgb(225, 245, 228), Color.FromArgb(25, 110, 45)),
            DurumTuru.Calisiyor => (Color.FromArgb(224, 236, 252), Color.FromArgb(25, 70, 150)),
            _ => (Color.FromArgb(238, 240, 243), Color.FromArgb(60, 60, 60))
        };
        prgCalisiyor.Visible = tur == DurumTuru.Calisiyor;
    }

    private void ButonlariGuncelle(bool calisiyor)
    {
        btnCevir.Enabled = !calisiyor;
        btnIptal.Enabled = calisiyor;
        cmbKaynak.Enabled = cmbHedef.Enabled = btnDegistir.Enabled = !calisiyor;
        btnCevir.Text = calisiyor ? "Çevriliyor..." : "Çevir  (Ctrl+Enter)";
    }

    private void KarakterSayisiniGuncelle()
    {
        int n = txtKaynak.TextLength;
        lblKarakter.Text = $"{n} / {CeviriServisi.MaksimumUzunluk}";
        lblKarakter.ForeColor = n > CeviriServisi.MaksimumUzunluk ? Color.Firebrick : Color.DimGray;
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _iptal?.Cancel();
        _okuyucu?.Dispose();
        _servis.Dispose();
    }
}
