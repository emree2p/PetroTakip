namespace Projem
{
    public partial class Tanklar : UserControl
    {
        int secilenTank = 0;
        public Tanklar()
        {
            InitializeComponent();

        }
        private void Tanklar_Load(object sender, EventArgs e)
        {
            TanklariGuncelle();
            TankGuncelle();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            TanklariGuncelle();
            TankGuncelle();
        }
        private void pnlTank1_Click(object sender, EventArgs e)
        {
            secilenTank = 1;
            pnlTankIslem.Enabled = true;
            seciliYok.Visible = false;
            pnlSecili.FillColor = Color.Transparent;
            pnlSecili.BackgroundImage = Properties.Resources.secili_Motorin;
            SeciliTank.Visible = true;
            SeciliTank.Text = "Tank 1 • Motorin";
            SecilmisTank();
        }
        private void pnlTank2_Click(object sender, EventArgs e)
        {
            secilenTank = 2;
            pnlTankIslem.Enabled = true;
            seciliYok.Visible = false;
            pnlSecili.FillColor = Color.Transparent;
            pnlSecili.BackgroundImage = Properties.Resources.secili_Motorin;
            SeciliTank.Visible = true;
            SeciliTank.Text = "Tank 2 • Motorin";
            SecilmisTank();
        }
        private void pnlTank3_Click(object sender, EventArgs e)
        {
            secilenTank = 3;
            pnlTankIslem.Enabled = true;
            seciliYok.Visible = false;
            pnlSecili.FillColor = Color.Transparent;
            pnlSecili.BackgroundImage = Properties.Resources.secili_Benzin;
            SeciliTank.Visible = true;
            SeciliTank.Text = "Tank 3 • Benzin";
            SecilmisTank();
        }
        private void pnlTank4_Click(object sender, EventArgs e)
        {
            secilenTank = 4;
            pnlTankIslem.Enabled = true;
            seciliYok.Visible = false;
            pnlSecili.FillColor = Color.Transparent;
            pnlSecili.BackgroundImage = Properties.Resources.secili_Benzin;
            SeciliTank.Visible = true;
            SeciliTank.Text = "Tank 4 • Benzin";
            SecilmisTank();
        }
        private void pnlTank5_Click(object sender, EventArgs e)
        {
            secilenTank = 5;
            pnlTankIslem.Enabled = true;
            seciliYok.Visible = false;
            pnlSecili.FillColor = Color.Transparent;
            pnlSecili.BackgroundImage = Properties.Resources.secili_LPG;
            SeciliTank.Visible = true;
            SeciliTank.Text = "Tank 5 • LPG";
            SecilmisTank();
        }
        private void pnlTank6_Click(object sender, EventArgs e)
        {
            secilenTank = 6;
            pnlTankIslem.Enabled = true;
            seciliYok.Visible = false;
            pnlSecili.FillColor = Color.Transparent;
            pnlSecili.BackgroundImage = Properties.Resources.secili_LPG;
            SeciliTank.Visible = true;
            SeciliTank.Text = "Tank 6 • LPG";
            SecilmisTank();
        }
        private void btnDolum_Click(object sender, EventArgs e)
        {
            if (numTankLitre.Value == 0 || txtTedarikciAd.Text == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                decimal bosYer = VeriTabani.TankBosYer(secilenTank);

                if (numTankLitre.Value > bosYer)
                {
                    MessageBox.Show("Tank kapasitesi aşılamaz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                VeriTabani.TankDolumYap(secilenTank, numTankLitre.Value, txtTedarikciAd.Text);
                MessageBox.Show("Tank dolumu başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                numTankLitre.Value = 0;
                txtTedarikciAd.Clear();
                TanklariGuncelle();
                TankGuncelle();
            }
        }
        private void txtTedarikciAd_TextChanged(object sender, EventArgs e)
        {
            if (txtTedarikciAd.Text.Length > 0)
            {
                string text = txtTedarikciAd.Text;
                txtTedarikciAd.Text = char.ToUpper(text[0]) + text.Substring(1).ToLower();
                txtTedarikciAd.SelectionStart = txtTedarikciAd.Text.Length;
            }
        }
        private void SecilmisTank()
        {
            if (secilenTank == 1)
            {
                pnlTank1.BackgroundImage = Properties.Resources.kart_tank_motorin_secili;
            }
            else
            {
                pnlTank1.BackgroundImage = Properties.Resources.kart_tank_motorin;
            }
            if(secilenTank == 2)
            {
                pnlTank2.BackgroundImage = Properties.Resources.kart_tank_motorin_secili;
            }
            else
            {
                pnlTank2.BackgroundImage = Properties.Resources.kart_tank_motorin;
            }
            if (secilenTank == 3)
            {
                pnlTank3.BackgroundImage = Properties.Resources.kart_tank_benzin_secili;
            }
            else
            {
                pnlTank3.BackgroundImage = Properties.Resources.kart_tank_benzin;
            }
            if (secilenTank == 4)
            {
                pnlTank4.BackgroundImage = Properties.Resources.kart_tank_benzin_secili;
            }
            else
            {
                pnlTank4.BackgroundImage = Properties.Resources.kart_tank_benzin;
            }
            if (secilenTank == 5)
            {
                pnlTank5.BackgroundImage = Properties.Resources.kart_tank_lpg_secili;
            }
            else
            {
                pnlTank5.BackgroundImage = Properties.Resources.kart_tank_lpg;
            }
            if (secilenTank == 6)
            {
                pnlTank6.BackgroundImage = Properties.Resources.kart_tank_lpg_secili;
            }
            else
            {
                pnlTank6.BackgroundImage = Properties.Resources.kart_tank_lpg;
            }
        }
        private void TankGuncelle()
        {
            DataTable dt = VeriTabani.TanklariGetir();

            Guna2PictureBox[] resimler = { pctTank1, pctTank2, pctTank3, pctTank4, pctTank5, pctTank6 };
            Guna2Button[] yuzdeler = { btnYuzde1, btnYuzde2, btnYuzde3, btnYuzde4, btnYuzde5, btnYuzde6 };
            string[] yakitlar = { "motorin", "motorin", "benzin", "benzin", "lpg", "lpg" };
            CultureInfo tr = new CultureInfo("tr-TR");

            for (int i = 0; i < dt.Rows.Count && i < 6; i++)
            {
                DataRow satir = dt.Rows[i];

                decimal mevcut = Convert.ToDecimal(satir["mevcut_seviye"]);
                decimal kapasite = Convert.ToDecimal(satir["kapasite"]);
                decimal kritik = 0;

                if (satir["kritik_seviye"] != DBNull.Value)
                {
                    kritik = Convert.ToDecimal(satir["kritik_seviye"]);
                }

                decimal yuzde = 0;
                if (kapasite > 0)
                {
                    yuzde = mevcut / kapasite * 100;
                }

                if (yuzde > 100) yuzde = 100;
                if (yuzde < 0) yuzde = 0;

                int onluk = (int)Math.Ceiling(yuzde / 10 - 0.5m);
                int seviye = onluk * 10;

                string resimAdi = "tank_" + yakitlar[i] + "_" + seviye;
                resimler[i].BackgroundImage = (Image)Properties.Resources.ResourceManager.GetObject(resimAdi);

                decimal kesilmis = Math.Floor(yuzde * 10) / 10;
                string yuzdeYazisi = "%" + kesilmis.ToString("0.#", tr);

                if (mevcut <= kritik)
                {
                    yuzdeler[i].Text = yuzdeYazisi + " • Kritik";
                    ButonAyarla(yuzdeler[i], 103, 24);
                    KritikRenkUygula(yuzdeler[i]);
                }
                else
                {
                    yuzdeler[i].Text = yuzdeYazisi;
                    ButonAyarla(yuzdeler[i], 65, 24);
                    NormalRenkUygula(yuzdeler[i], yakitlar[i]);
                }
            }
        }
        private void TanklariGuncelle()
        {
            DataTable dt = VeriTabani.TanklariGetir();

            decimal mevcut1 = (decimal)dt.Rows[0]["mevcut_seviye"];
            decimal kritik1 = (decimal)dt.Rows[0]["kritik_seviye"];
            lblTankKalan1.Text = mevcut1.ToString("N0") + " L";
            lblTankKalan1.ForeColor = mevcut1 <= kritik1 ? Color.FromArgb(248, 94, 93) : Color.FromArgb(203, 156, 33);

            decimal mevcut2 = (decimal)dt.Rows[1]["mevcut_seviye"];
            decimal kritik2 = (decimal)dt.Rows[1]["kritik_seviye"];
            lblTankKalan2.Text = mevcut2.ToString("N0") + " L";
            lblTankKalan2.ForeColor = mevcut2 <= kritik2 ? Color.FromArgb(248, 94, 93) : Color.FromArgb(203, 156, 33);

            decimal mevcut3 = (decimal)dt.Rows[2]["mevcut_seviye"];
            decimal kritik3 = (decimal)dt.Rows[2]["kritik_seviye"];
            lblTankKalan3.Text = mevcut3.ToString("N0") + " L";
            lblTankKalan3.ForeColor = mevcut3 <= kritik3 ? Color.FromArgb(248, 94, 93) : Color.FromArgb(61, 180, 106);

            decimal mevcut4 = (decimal)dt.Rows[3]["mevcut_seviye"];
            decimal kritik4 = (decimal)dt.Rows[3]["kritik_seviye"];
            lblTankKalan4.Text = mevcut4.ToString("N0") + " L";
            lblTankKalan4.ForeColor = mevcut4 <= kritik4 ? Color.FromArgb(248, 94, 93) : Color.FromArgb(61, 180, 106);

            decimal mevcut5 = (decimal)dt.Rows[4]["mevcut_seviye"];
            decimal kritik5 = (decimal)dt.Rows[4]["kritik_seviye"];
            lblTankKalan5.Text = mevcut5.ToString("N0") + " L";
            lblTankKalan5.ForeColor = mevcut5 <= kritik5 ? Color.FromArgb(248, 94, 93) : Color.FromArgb(79, 135, 204);

            decimal mevcut6 = (decimal)dt.Rows[5]["mevcut_seviye"];
            decimal kritik6 = (decimal)dt.Rows[5]["kritik_seviye"];
            lblTankKalan6.Text = mevcut6.ToString("N0") + " L";
            lblTankKalan6.ForeColor = mevcut6 <= kritik6 ? Color.FromArgb(248, 94, 93) : Color.FromArgb(79, 135, 204);
        }
        private void ButonAyarla(Guna2Button btn, int gen, int yuk)
        {
            int sag = btn.Right;
            btn.Size = new Size(gen, yuk);
            btn.Left = sag - gen;
        }
        private void KritikRenkUygula(Guna2Button btn)
        {
            Color arkaplan = Color.FromArgb(56, 28, 34);
            Color yazi = Color.FromArgb(248, 94, 93);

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
        private void NormalRenkUygula(Guna2Button btn, string yakit)
        {
            Color arkaplan;
            Color yazi;

            if (yakit == "motorin")
            {
                arkaplan = Color.FromArgb(56, 46, 18);
                yazi = Color.FromArgb(251, 191, 36);
            }
            else if (yakit == "benzin")
            {
                arkaplan = Color.FromArgb(20, 50, 40);
                yazi = Color.FromArgb(74, 222, 128);
            }
            else
            {
                arkaplan = Color.FromArgb(30, 45, 77);
                yazi = Color.FromArgb(96, 165, 250);
            }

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
    }
}
