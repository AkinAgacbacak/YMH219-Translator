namespace Translator;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblKaynak = new Label();
        cmbKaynak = new ComboBox();
        btnDegistir = new Button();
        lblHedef = new Label();
        cmbHedef = new ComboBox();
        txtKaynak = new TextBox();
        txtHedef = new TextBox();
        lblKarakter = new Label();
        lblEslesme = new Label();
        btnCevir = new Button();
        btnIptal = new Button();
        btnTemizle = new Button();
        btnKopyala = new Button();
        btnSesli = new Button();
        pnlDurum = new Panel();
        lblDurum = new Label();
        prgCalisiyor = new ProgressBar();
        grpGecmis = new GroupBox();
        lvGecmis = new ListView();
        colZaman = new ColumnHeader();
        colDil = new ColumnHeader();
        colMetin = new ColumnHeader();
        colCeviri = new ColumnHeader();
        btnGecmisKaydet = new Button();
        btnGecmisTemizle = new Button();
        pnlDurum.SuspendLayout();
        grpGecmis.SuspendLayout();
        SuspendLayout();
        //
        // lblKaynak
        //
        lblKaynak.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblKaynak.Location = new Point(12, 12);
        lblKaynak.Size = new Size(200, 22);
        lblKaynak.Text = "Kaynak dil";
        //
        // cmbKaynak
        //
        cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynak.Font = new Font("Segoe UI", 10.5F);
        cmbKaynak.Location = new Point(12, 36);
        cmbKaynak.Size = new Size(440, 33);
        //
        // btnDegistir
        //
        btnDegistir.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnDegistir.Location = new Point(458, 34);
        btnDegistir.Size = new Size(44, 36);
        btnDegistir.Text = "⇄";
        btnDegistir.UseVisualStyleBackColor = true;
        btnDegistir.Click += BtnDegistir_Click;
        //
        // lblHedef
        //
        lblHedef.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblHedef.Location = new Point(508, 12);
        lblHedef.Size = new Size(200, 22);
        lblHedef.Text = "Hedef dil";
        //
        // cmbHedef
        //
        cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedef.Font = new Font("Segoe UI", 10.5F);
        cmbHedef.Location = new Point(508, 36);
        cmbHedef.Size = new Size(440, 33);
        //
        // txtKaynak
        //
        txtKaynak.Font = new Font("Segoe UI", 12F);
        txtKaynak.Location = new Point(12, 78);
        txtKaynak.Multiline = true;
        txtKaynak.PlaceholderText = "Çevrilecek metni yazın...";
        txtKaynak.ScrollBars = ScrollBars.Vertical;
        txtKaynak.Size = new Size(490, 190);
        txtKaynak.KeyDown += TxtKaynak_KeyDown;
        txtKaynak.TextChanged += TxtKaynak_TextChanged;
        //
        // txtHedef
        //
        txtHedef.BackColor = Color.FromArgb(248, 250, 252);
        txtHedef.Font = new Font("Segoe UI", 12F);
        txtHedef.Location = new Point(508, 78);
        txtHedef.Multiline = true;
        txtHedef.PlaceholderText = "Çeviri burada görünecek";
        txtHedef.ReadOnly = true;
        txtHedef.ScrollBars = ScrollBars.Vertical;
        txtHedef.Size = new Size(440, 190);
        //
        // lblKarakter
        //
        lblKarakter.ForeColor = Color.DimGray;
        lblKarakter.Location = new Point(392, 272);
        lblKarakter.Size = new Size(110, 20);
        lblKarakter.Text = "0 / 500";
        lblKarakter.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblEslesme
        //
        lblEslesme.ForeColor = Color.DimGray;
        lblEslesme.Location = new Point(808, 272);
        lblEslesme.Size = new Size(140, 20);
        lblEslesme.TextAlign = ContentAlignment.MiddleRight;
        //
        // btnCevir
        //
        btnCevir.BackColor = Color.FromArgb(37, 99, 235);
        btnCevir.FlatAppearance.BorderSize = 0;
        btnCevir.FlatStyle = FlatStyle.Flat;
        btnCevir.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnCevir.ForeColor = Color.White;
        btnCevir.Location = new Point(12, 298);
        btnCevir.Size = new Size(200, 42);
        btnCevir.Text = "Çevir  (Ctrl+Enter)";
        btnCevir.UseVisualStyleBackColor = false;
        btnCevir.Click += BtnCevir_Click;
        //
        // btnIptal
        //
        btnIptal.Location = new Point(220, 298);
        btnIptal.Size = new Size(100, 42);
        btnIptal.Text = "İptal";
        btnIptal.UseVisualStyleBackColor = true;
        btnIptal.Click += BtnIptal_Click;
        //
        // btnTemizle
        //
        btnTemizle.Location = new Point(328, 298);
        btnTemizle.Size = new Size(100, 42);
        btnTemizle.Text = "Temizle";
        btnTemizle.UseVisualStyleBackColor = true;
        btnTemizle.Click += BtnTemizle_Click;
        //
        // btnKopyala
        //
        btnKopyala.Location = new Point(508, 298);
        btnKopyala.Size = new Size(120, 42);
        btnKopyala.Text = "📋 Kopyala";
        btnKopyala.UseVisualStyleBackColor = true;
        btnKopyala.Click += BtnKopyala_Click;
        //
        // btnSesli
        //
        btnSesli.Location = new Point(636, 298);
        btnSesli.Size = new Size(140, 42);
        btnSesli.Text = "🔊 Sesli Oku";
        btnSesli.UseVisualStyleBackColor = true;
        btnSesli.Click += BtnSesli_Click;
        //
        // pnlDurum
        //
        pnlDurum.Controls.Add(lblDurum);
        pnlDurum.Controls.Add(prgCalisiyor);
        pnlDurum.Location = new Point(12, 350);
        pnlDurum.Size = new Size(936, 38);
        //
        // lblDurum
        //
        lblDurum.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblDurum.Location = new Point(10, 8);
        lblDurum.Size = new Size(740, 24);
        lblDurum.Text = "Hazır.";
        //
        // prgCalisiyor
        //
        prgCalisiyor.Location = new Point(760, 11);
        prgCalisiyor.MarqueeAnimationSpeed = 30;
        prgCalisiyor.Size = new Size(166, 16);
        prgCalisiyor.Style = ProgressBarStyle.Marquee;
        prgCalisiyor.Visible = false;
        //
        // grpGecmis
        //
        grpGecmis.Controls.Add(lvGecmis);
        grpGecmis.Controls.Add(btnGecmisKaydet);
        grpGecmis.Controls.Add(btnGecmisTemizle);
        grpGecmis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpGecmis.Location = new Point(12, 396);
        grpGecmis.Size = new Size(936, 236);
        grpGecmis.Text = "Çeviri Geçmişi (0)";
        //
        // lvGecmis
        //
        lvGecmis.Columns.AddRange(new ColumnHeader[] { colZaman, colDil, colMetin, colCeviri });
        lvGecmis.Font = new Font("Segoe UI", 9.5F);
        lvGecmis.FullRowSelect = true;
        lvGecmis.Location = new Point(12, 26);
        lvGecmis.MultiSelect = false;
        lvGecmis.Size = new Size(912, 160);
        lvGecmis.View = View.Details;
        lvGecmis.DoubleClick += LvGecmis_DoubleClick;
        colZaman.Text = "Saat";
        colZaman.Width = 80;
        colDil.Text = "Diller";
        colDil.Width = 90;
        colMetin.Text = "Metin";
        colMetin.Width = 360;
        colCeviri.Text = "Çeviri";
        colCeviri.Width = 360;
        //
        // btnGecmisKaydet
        //
        btnGecmisKaydet.Font = new Font("Segoe UI", 9.5F);
        btnGecmisKaydet.Location = new Point(12, 192);
        btnGecmisKaydet.Size = new Size(180, 34);
        btnGecmisKaydet.Text = "Geçmişi .txt Kaydet";
        btnGecmisKaydet.UseVisualStyleBackColor = true;
        btnGecmisKaydet.Click += BtnGecmisKaydet_Click;
        //
        // btnGecmisTemizle
        //
        btnGecmisTemizle.Font = new Font("Segoe UI", 9.5F);
        btnGecmisTemizle.Location = new Point(200, 192);
        btnGecmisTemizle.Size = new Size(150, 34);
        btnGecmisTemizle.Text = "Geçmişi Temizle";
        btnGecmisTemizle.UseVisualStyleBackColor = true;
        btnGecmisTemizle.Click += BtnGecmisTemizle_Click;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(960, 644);
        Controls.Add(lblKaynak);
        Controls.Add(cmbKaynak);
        Controls.Add(btnDegistir);
        Controls.Add(lblHedef);
        Controls.Add(cmbHedef);
        Controls.Add(txtKaynak);
        Controls.Add(txtHedef);
        Controls.Add(lblKarakter);
        Controls.Add(lblEslesme);
        Controls.Add(btnCevir);
        Controls.Add(btnIptal);
        Controls.Add(btnTemizle);
        Controls.Add(btnKopyala);
        Controls.Add(btnSesli);
        Controls.Add(pnlDurum);
        Controls.Add(grpGecmis);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - Çok Dilli Sözlük ve Çeviri";
        FormClosing += MainForm_FormClosing;
        pnlDurum.ResumeLayout(false);
        grpGecmis.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblKaynak;
    private ComboBox cmbKaynak;
    private Button btnDegistir;
    private Label lblHedef;
    private ComboBox cmbHedef;
    private TextBox txtKaynak;
    private TextBox txtHedef;
    private Label lblKarakter;
    private Label lblEslesme;
    private Button btnCevir;
    private Button btnIptal;
    private Button btnTemizle;
    private Button btnKopyala;
    private Button btnSesli;
    private Panel pnlDurum;
    private Label lblDurum;
    private ProgressBar prgCalisiyor;
    private GroupBox grpGecmis;
    private ListView lvGecmis;
    private ColumnHeader colZaman;
    private ColumnHeader colDil;
    private ColumnHeader colMetin;
    private ColumnHeader colCeviri;
    private Button btnGecmisKaydet;
    private Button btnGecmisTemizle;
}
