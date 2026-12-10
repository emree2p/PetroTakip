using System.ComponentModel;

namespace Projem;

public partial class kntPanel : Form
{
    private Pompalar pompalar;
    private Tanklar tanklar;
    private Satislar satislar;
    private Stoklar stoklar;
    private Kasa kasa;
    private Personeller personel;
    private Raporlar raporlar;
    private Sorunlar sorunlar;
    private UserControl aktifKontrol;

    private void ModulGoster(UserControl kontrol)
    {
        if (kontrol == null) return;
        if (aktifKontrol == kontrol) return;

        if (aktifKontrol != null)
            pnlIcerik.Controls.Remove(aktifKontrol);

        kontrol.Dock = DockStyle.Fill;
        pnlIcerik.Controls.Add(kontrol);
        kontrol.BringToFront();
        aktifKontrol = kontrol;
    }

    public kntPanel()
    {
        InitializeComponent();
        ProfilBilgi();
        FormClosed += (s, e) => VeriTabani.CikisKaydi(GirisLog.LogId);
    }

    private async void kntPanel_Load(object sender, EventArgs e)
    {
        RolYetki();
        Yenile();

        try
        {
            await VeriTabani.FiyatGuncelle();
        }
        catch 
        {
            
        }
    }
    private async void kntPanel_Shown(object sender, EventArgs e)
    {
        await Task.Delay(300);

        pompalar = new Pompalar();
        tanklar = new Tanklar();
        satislar = new Satislar();
        stoklar = new Stoklar();
        kasa = new Kasa();
        personel = new Personeller();
        raporlar = new Raporlar();
        sorunlar = new Sorunlar();
    }
    private void kntPanel_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (e.CloseReason != CloseReason.UserClosing) return;

        if (pompalar != null)
        {
            if (pompalar.AcikPompa() == true)
            {
                MessageBox.Show("Satış yapan pompa var. Satışları bitirip tekrar deneyin.", "Çıkış Yapılamaz!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }
    }
    private void timer1_Tick(object sender, EventArgs e)
    {
        Yenile();
    }
    private void timer2_Tick(object sender, EventArgs e)
    {
        sonsatis();
        GrafikYaz();
    }
    private void btnKontrol_Click(object sender, EventArgs e)
    {
        if (aktifKontrol != null)
        {
            pnlIcerik.Controls.Remove(aktifKontrol);
            aktifKontrol = null;
        }
        SecilenButon(btnKontrol);
    }
    private void btnPompa_Click(object sender, EventArgs e)
    {

        if (pompalar == null)
        {
            pompalar = new Pompalar();
        }
        ModulGoster(pompalar);
        pompalar.DurumYenile();
        SecilenButon(btnPompa);
        pompalar.PersonelYenile();
    }
    private void btnTank_Click(object sender, EventArgs e)
    {
        if (tanklar == null)
        {
            tanklar = new Tanklar();
        }
        ModulGoster(tanklar);
        SecilenButon(btnTank);
    }
    private void btnSatis_Click(object sender, EventArgs e)
    {
        if (satislar == null)
        {
            satislar = new Satislar();
        }
        ModulGoster(satislar);
        SecilenButon(btnSatislar);
    }
    private void btnStok_Click(object sender, EventArgs e)
    {
        if (stoklar == null)
        {
            stoklar = new Stoklar();
        }
        ModulGoster(stoklar);
        SecilenButon(btnStok);
    }
    private void btnKasa_Click(object sender, EventArgs e)
    {
        if (kasa == null)
        {
            kasa = new Kasa();
        }
        ModulGoster(kasa);
        SecilenButon(btnKasa);
    }
    private void btnPersonel_Click(object sender, EventArgs e)
    {
        if (personel == null)
        {
            personel = new Personeller();
        }
        ModulGoster(personel);
        SecilenButon(btnPersonel);
    }
    private void btnRaporlar_Click(object sender, EventArgs e)
    {
        if (raporlar == null)
        {
            raporlar = new Raporlar();
        }
        ModulGoster(raporlar);
        SecilenButon(btnRaporlar);
    }
    private void btnSorunlar_Click(object sender, EventArgs e)
    {
        if (sorunlar == null)
        {
            sorunlar = new Sorunlar();
        }
        ModulGoster(sorunlar);
        SecilenButon(btnSorunlar);
    }
    private void btnYeniSatis_Click(object sender, EventArgs e)
    {
        if (pompalar == null)
        {
            pompalar = new Pompalar();
        }
        ModulGoster(pompalar);
        pompalar.DurumYenile();
        SecilenButon(btnPompa);
        pompalar.PersonelYenile();
    }
    private void btnTankDolum_Click(object sender, EventArgs e)
    {
        if (tanklar == null)
        {
            tanklar = new Tanklar();
        }
        ModulGoster(tanklar);
        SecilenButon(btnTank);
    }
    private void btnRaporOlustur_Click(object sender, EventArgs e)
    {
        if (raporlar == null)
        {
            raporlar = new Raporlar();
        }
        ModulGoster(raporlar);
        SecilenButon(btnRaporlar);
    }
    private void pnlProfil_Click(object sender, EventArgs e)
    {
        pnlProfilEklenti.Visible = !pnlProfilEklenti.Visible;
        if (pnlProfilEklenti.Visible)
            pnlProfilEklenti.BringToFront();
    }
    private void btnProfil_Click(object sender, EventArgs e)
    {
        pnlProfilEklenti.Visible = false;
        using (frmProfil frm = new frmProfil())
        {
            arkaform(frm);
        }
    }
    private void Yenile()
    {
        DataTable sorunlar = VeriTabani.SorunlariGetir();
        DataRow ay = VeriTabani.KasaOzetGetir(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)); DataRow ozet = VeriTabani.OzetGetir().Rows[0];
        KpCiro.Text = ((decimal)ozet["Ciro"]).ToString("N2") + " ₺";
        KpLitre.Text = ((decimal)ozet["Litre"]).ToString("N2") + " L";
        KpOrtalama.Text = ((decimal)ozet["Ortalama"]).ToString("N2") + " ₺";
        int ariza = sorunlar.Select("Durum = 'Sorunlu' AND [Tür] = 'Pompa Arızası'").Length;
        int kritik = sorunlar.Select("Durum = 'Sorunlu' AND [Tür] = 'Kritik Stok'").Length;
        UyariSayi.Text = (ariza + kritik).ToString();
        decimal net = (decimal)ay["Giren"] - (decimal)ay["Cikan"];
        KpNet.Text = net.ToString("N2") + " ₺";

        if (net < 0)
        {
            pnlKpNet.BackgroundImage = Properties.Resources.kart_ust_net_zarar;
            KpNet.ForeColor = Color.FromArgb(248, 113, 113);
        }
        else
        {
            pnlKpNet.BackgroundImage = Properties.Resources.kart_ust_net_kar;
            KpNet.ForeColor = Color.FromArgb(79, 240, 137);
        }

        PompalariYaz();
        TanklariYaz();
        sonsatis();
        GrafikYaz();
    }
    private void TankGoster(Guna2CircleProgressBar bar, Label lbl, DataRow satir, Color renk)
    {
        decimal kapasite = (decimal)satir["kapasite"];
        decimal mevcut = (decimal)satir["mevcut_seviye"];
        decimal kritik = (decimal)satir["kritik_seviye"];

        decimal yuzde = 0;
        if (kapasite > 0)
            yuzde = mevcut / kapasite * 100;

        decimal kesilmis = Math.Floor(yuzde * 10) / 10;

        bar.Maximum = (int)kapasite;
        bar.Value = (int)Math.Min(mevcut, kapasite);

        lbl.Text = "%" + kesilmis.ToString("0.#");
        lbl.ForeColor = mevcut <= kritik
            ? Color.FromArgb(248, 113, 113)
            : renk;
    }
    private void TanklariYaz()
    {
        DataTable dt = VeriTabani.TanklariGetir();

        TankGoster(barTank1, Tank1Yuzde, dt.Rows[0], Color.FromArgb(251, 191, 36));
        TankGoster(barTank2, Tank2Yuzde, dt.Rows[1], Color.FromArgb(251, 191, 36));
        TankGoster(barTank3, Tank3Yuzde, dt.Rows[2], Color.FromArgb(74, 222, 128));
        TankGoster(barTank4, Tank4Yuzde, dt.Rows[3], Color.FromArgb(74, 222, 128));
        TankGoster(barTank5, Tank5Yuzde, dt.Rows[4], Color.FromArgb(96, 165, 250));
        TankGoster(barTank6, Tank6Yuzde, dt.Rows[5], Color.FromArgb(96, 165, 250));
    }
    private void DurumYaz(Guna2Button btn, string durum)
    {
        btn.Text = "● " + durum;

        if (durum == "Dolumda") DolumRenkUygula(btn, 97, 24);
        else if (durum == "Arızalı") ArizaliRenkUygula(btn, 72, 24);
        else if (durum == "Bekliyor") BekliyorRenkUygula(btn, 83, 24);
        else BostaRenkUygula(btn, 68, 24);
    }
    private void PompalariYaz()
    {
        DataTable dt = VeriTabani.PompaDurumLariGetir();
        DurumYaz(btnDurum1, dt.Rows[0]["durum"].ToString());
        DurumYaz(btnDurum2, dt.Rows[1]["durum"].ToString());
        DurumYaz(btnDurum3, dt.Rows[2]["durum"].ToString());
        DurumYaz(btnDurum4, dt.Rows[3]["durum"].ToString());
        DurumYaz(btnDurum5, dt.Rows[4]["durum"].ToString());
        DurumYaz(btnDurum6, dt.Rows[5]["durum"].ToString());
    }
    private void sonsatis()
    {
        DataTable sonsatislar1 = VeriTabani.SonSatislar();
        dgvKpSatis.DataSource = VeriTabani.SonSatislar();
    }
    private void GrafikYaz()
    {
        DataTable dt = VeriTabani.SaatlikSatisGetir();
        decimal[] saatToplam = new decimal[24];

        foreach (DataRow satir in dt.Rows)
        {
            int saat = Convert.ToInt32(satir["saat"]);
            saatToplam[saat] = Convert.ToDecimal(satir["toplam"]);
        }

        SatisGrafik.Series["Alan"].Points.Clear();
        SatisGrafik.Series["Cizgi"].Points.Clear();

        // Noktalar yan yana, sırayla dizilsin
        SatisGrafik.Series["Alan"].IsXValueIndexed = true;
        SatisGrafik.Series["Cizgi"].IsXValueIndexed = true;

        for (int saat = 0; saat <= 23; saat++)
        {
            string etiket = saat.ToString("00") + ":00";
            SatisGrafik.Series["Alan"].Points.AddXY(etiket, saatToplam[saat]);
            SatisGrafik.Series["Cizgi"].Points.AddXY(etiket, saatToplam[saat]);
        }

        SatisGrafik.ChartAreas[0].AxisX.Interval = 2;
    }
    private void BostaRenkUygula(Guna2Button btn, int gen, int yuk)
    {
        Color arkaplan = Color.FromArgb(20, 50, 40);
        Color yazi = Color.FromArgb(74, 222, 128);

        btn.Size = new Size(gen, yuk);
        btn.FillColor = arkaplan;
        btn.FocusedColor = arkaplan;
        btn.HoverState.FillColor = arkaplan;
        btn.HoverState.BorderColor = arkaplan;
        btn.HoverState.CustomBorderColor = arkaplan;
        btn.PressedColor = arkaplan;
        btn.PressedDepth = 0;
        btn.ForeColor = yazi;
        btn.HoverState.ForeColor = yazi;
    }
    private void BekliyorRenkUygula(Guna2Button btn, int gen, int yuk)
    {
        Color arkaplan = Color.FromArgb(60, 50, 15);
        Color yazi = Color.FromArgb(250, 204, 21);

        btn.Size = new Size(gen, yuk);
        btn.FillColor = arkaplan;
        btn.FocusedColor = arkaplan;
        btn.ForeColor = yazi;
        btn.HoverState.BorderColor = arkaplan;
        btn.HoverState.CustomBorderColor = arkaplan;
        btn.HoverState.FillColor = arkaplan;
        btn.HoverState.ForeColor = yazi;
        btn.PressedColor = arkaplan;
        btn.PressedDepth = 0;
    }
    private void DolumRenkUygula(Guna2Button btn, int gen, int yuk)
    {
        Color arkaplan = Color.FromArgb(30, 45, 77);
        Color yazi = Color.FromArgb(96, 165, 250);

        btn.Size = new Size(gen, yuk);
        btn.FillColor = arkaplan;
        btn.FocusedColor = arkaplan;
        btn.ForeColor = yazi;
        btn.HoverState.BorderColor = arkaplan;
        btn.HoverState.CustomBorderColor = arkaplan;
        btn.HoverState.FillColor = arkaplan;
        btn.HoverState.ForeColor = yazi;
        btn.PressedColor = arkaplan;
        btn.PressedDepth = 0;
    }
    private void ArizaliRenkUygula(Guna2Button btn, int gen, int yuk)
    {
        Color arkaplan = Color.FromArgb(56, 28, 34);
        Color yazi = Color.FromArgb(248, 113, 113);

        btn.Size = new Size(gen, yuk);
        btn.FillColor = arkaplan;
        btn.FocusedColor = arkaplan;
        btn.ForeColor = yazi;
        btn.HoverState.BorderColor = arkaplan;
        btn.HoverState.CustomBorderColor = arkaplan;
        btn.HoverState.FillColor = arkaplan;
        btn.HoverState.ForeColor = yazi;
        btn.PressedColor = arkaplan;
        btn.PressedDepth = 0;
    }
    private void SecilenButon(Guna2Button secilenbtn)
    {
        foreach (var btn in new[] { btnKontrol, btnPompa, btnTank, btnSatislar, btnStok,
                                btnKasa, btnPersonel, btnRaporlar, btnSorunlar })
        {
            btn.FillColor = Color.Transparent;
            btn.BorderColor = Color.Transparent;
            btn.BorderThickness = 0;
            btn.BorderRadius = 12;
            btn.ForeColor = Color.FromArgb(203, 213, 225);
            btn.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            btn.HoverState.FillColor = Color.FromArgb(30, 41, 59);
            btn.Image = (Image)Properties.Resources.ResourceManager.GetObject("menu_" + btn.Tag);
        }

        secilenbtn.FillColor = Color.FromArgb(25, 48, 82);
        secilenbtn.BorderColor = Color.FromArgb(37, 68, 108);
        secilenbtn.BorderThickness = 1;
        secilenbtn.BorderRadius = 12;
        secilenbtn.ForeColor = Color.FromArgb(96, 165, 250);
        secilenbtn.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
        secilenbtn.HoverState.FillColor = Color.FromArgb(25, 48, 82);
        secilenbtn.HoverState.BorderColor = Color.FromArgb(37, 68, 108);
        secilenbtn.Image = (Image)Properties.Resources.ResourceManager.GetObject("menu_" + secilenbtn.Tag + "_aktif");
    }
    private void ProfilBilgi()
    {
        if (GirisLog.Ad == "")
            return;
        lblProfilAd.AutoEllipsis = true;
        lblProfilAd.Text = GirisLog.AdSoyad;
        lblRol.Text = GirisLog.Rol;
        lblHarf.Text = GirisLog.AdSoyad.Substring(0, 1).ToUpper();
        lblAd.Text = GirisLog.AdSoyad;
        lblOturum.Text = "Oturum Açma Zamanı: " + GirisLog.GirisZamani.ToString("HH:mm");
    }

    private DialogResult arkaform(Form pencere)
    {
        DialogResult sonuc;

        using (Form arkaplan = new Form
        {
            StartPosition = FormStartPosition.Manual,
            FormBorderStyle = FormBorderStyle.None,
            Bounds = RectangleToScreen(ClientRectangle),
            Opacity = 0.85,
            BackColor = Color.Black,
            ShowInTaskbar = false
        })
        {
            arkaplan.Show();
            sonuc = pencere.ShowDialog(arkaplan);
        }
        return sonuc;
    }

    private void btnCikis_Click(object sender, EventArgs e)
    {
        pnlProfilEklenti.Visible = false;

        if (pompalar != null)
        {
            if (pompalar.AcikPompa() == true)
            {
                MessageBox.Show("Satış yapan pompa var. Satışları bitirip tekrar deneyin.", "Çıkış Yapılamaz!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        using (frmCikisOnay frm = new frmCikisOnay())
        {
            if (arkaform(frm) == DialogResult.Yes)
                Close();
        }
    }

    private void btnSifre_Click(object sender, EventArgs e)
    {
        pnlProfilEklenti.Visible = false;

        using (frmSifreDegistir frm = new frmSifreDegistir())
        {
            arkaform(frm);
        }
    }

    private int RolDuzen(Control panel, Guna2Button[] butonlar, bool[] izinli)
    {
        int ilkY = butonlar[0].Top;
        int adim = butonlar[1].Top - butonlar[0].Top;
        int butonYuksekligi = butonlar[0].Height;
        int altBosluk = panel.Height - butonlar[butonlar.Length - 1].Bottom;

        int sayac = 0;
        for (int i = 0; i < butonlar.Length; i++)
        {
            butonlar[i].Visible = izinli[i];
            if (izinli[i])
            {
                butonlar[i].Top = ilkY + sayac * adim;
                sayac++;
            }
        }

        if (sayac > 0)
            panel.Height = ilkY + (sayac - 1) * adim + butonYuksekligi + altBosluk;

        panel.Visible = sayac > 0;
        return sayac;
    }

    private void RolYetki()
    {
        string rol = GirisLog.Rol.Trim();

        bool pompa = false;
        bool tank = false;
        bool satis = false;
        bool stok = false;
        bool kasa = false;
        bool personel = false;
        bool rapor = false;
        bool sorun = false;

        if (rol == "Yönetici")
        {
            pompa = true;
            tank = true;
            satis = true;
            stok = true;
            kasa = true;
            personel = true;
            rapor = true;
            sorun = true;
        }
        else if (rol == "Pompacı")
        {
            pompa = true;
            satis = true;
            sorun = true;

        }
        else if (rol == "Kasiyer")
        {
            satis = true;
            kasa = true;
            sorun = true;
        }

        int aralik = pnlIsletme.Top - (pnlGenel.Top + pnlGenel.Height);

        int isletmeSayi = RolDuzen(pnlIsletme,
            new Guna2Button[] { btnPompa, btnTank, btnSatislar, btnStok, btnKasa },
            new bool[] { pompa, tank, satis, stok, kasa });

        int yonetimSayi = RolDuzen(pnlYonetim,
            new Guna2Button[] { btnPersonel, btnRaporlar, btnSorunlar },
            new bool[] { personel, rapor, sorun });

        int y = pnlGenel.Top + pnlGenel.Height + aralik;

        if (isletmeSayi > 0)
        {
            pnlIsletme.Top = y;
            y += pnlIsletme.Height + aralik;
        }
        if (yonetimSayi > 0)
        {
            pnlYonetim.Top = y;
        }

        int hizliIlkX = btnYeniSatis.Left;
        int hizliAdim = btnTankDolum.Left - btnYeniSatis.Left;
        int butonGenislik = btnYeniSatis.Width;
        int butonBosluk = hizliAdim - butonGenislik;
        int kartBosluk = pnlKpNet.Left - pnlHizli.Right;
        int satirSol = pnlHizli.Left;
        int satirGenislik = pnlKpUyari.Right - pnlHizli.Left;
        int hizliSayac = 0;

        btnYeniSatis.Visible = pompa;
        btnTankDolum.Visible = tank;
        btnRaporOlustur.Visible = rapor;

        if (pompa)
        {
            btnYeniSatis.Left = hizliIlkX + hizliSayac * hizliAdim;
            hizliSayac++;
        }
        if (tank)
        {
            btnTankDolum.Left = hizliIlkX + hizliSayac * hizliAdim;
            hizliSayac++;
        }
        if (rapor)
        {
            btnRaporOlustur.Left = hizliIlkX + hizliSayac * hizliAdim;
            hizliSayac++;
        }

        pnlHizli.Visible = hizliSayac > 0;

        if (hizliSayac > 0 && hizliSayac < 3)
        {
            pnlHizli.Width = 2 * hizliIlkX + hizliSayac * butonGenislik + (hizliSayac - 1) * butonBosluk;
        }

        int toplam = pnlKpNet.Width + kartBosluk + pnlKpUyari.Width;
        if (hizliSayac > 0)
        {
            toplam += pnlHizli.Width + kartBosluk;
        }

        int x = satirSol + (satirGenislik - toplam) / 2;

        if (hizliSayac > 0)
        {
            pnlHizli.Left = x;
            x += pnlHizli.Width + kartBosluk;
        }

        pnlKpNet.Left = x;
        x += pnlKpNet.Width + kartBosluk;
        pnlKpUyari.Left = x;
    }
}