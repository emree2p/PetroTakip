namespace Projem
{
    public partial class Pompalar : UserControl
    {
        public Pompalar()
        {
            InitializeComponent();
        }

        int secilenPompa = 0;
        bool bilgiYukle = false;
        decimal hiz = 0.5m;
        bool[] satisAcik = new bool[6];
        bool[] calisiyor = new bool[6];
        decimal[] sayaclar = new decimal[6];
        decimal[] hedefler = new decimal[6];
        decimal[] hedefTutar = new decimal[6];
        decimal[] fiyatlar = new decimal[6];
        string[] pompaPlakalar = { "", "", "", "", "", "" };
        int[] pompaPersoneller = new int[6];


        private void Pompalar_Load(object sender, EventArgs e)
        {
            FiyatYaz();
            DurumBaslangic(1);
            DurumBaslangic(2);
            DurumBaslangic(3);
            DurumBaslangic(4);
            DurumBaslangic(5);
            DurumBaslangic(6);
            DurumYenile();

            cmbPersonel.DataSource = VeriTabani.PompaciGetir();
            cmbPersonel.DisplayMember = "adsoyad";
            cmbPersonel.ValueMember = "personel_id";
            cmbPersonel.SelectedIndex = -1;

            for (int no = 1; no <= 6; no++)
            {
                Etiket("PompaPlaka", no).Text = "-";
                Etiket("PompaPompaci", no).Text = "-";
            }
        }
        private void txtPlaka_TextChanged(object sender, EventArgs e)
        {
            if (bilgiYukle || secilenPompa == 0) return;

            int imlec = txtPlaka.SelectionStart;
            int oncekiKarakter = 0;

            for (int k = 0; k < imlec && k < txtPlaka.Text.Length; k++)
            {
                if (txtPlaka.Text[k] != ' ')
                    oncekiKarakter++;
            }

            string plaka = txtPlaka.Text.ToUpperInvariant().Replace(" ", "");
            if (plaka.Length > 8)
                plaka = plaka.Substring(0, 8);


            string yeniPlaka = "";
            for (int k = 0; k < plaka.Length; k++)
            {
                char c = plaka[k];

                if (k == 2)
                {
                    yeniPlaka += " ";
                }
                else if (k > 2 && char.IsDigit(c) && char.IsLetter(plaka[k - 1]))
                {
                    yeniPlaka += " ";

                }
                else if (k > 2 && char.IsLetter(c) && char.IsDigit(plaka[k - 1]))
                {
                    yeniPlaka += " ";
                }
                yeniPlaka += c;
            }

            if (txtPlaka.Text != yeniPlaka)
            {
                txtPlaka.Text = yeniPlaka;

                int yeniImlec = 0;
                int sayac = 0;
                while (yeniImlec < yeniPlaka.Length && sayac < oncekiKarakter)
                {
                    if (yeniPlaka[yeniImlec] != ' ')
                        sayac++;
                    yeniImlec++;
                }
                txtPlaka.SelectionStart = yeniImlec;
            }

            pompaPlakalar[secilenPompa - 1] = yeniPlaka;

            if (yeniPlaka == "")
            {
                Etiket("PompaPlaka", secilenPompa).Text = "-";
            }
            else
            {
                Etiket("PompaPlaka", secilenPompa).Text = yeniPlaka;
            }
        }
        private void cmbPersonel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (bilgiYukle || secilenPompa == 0) return;
            Label etiket = Etiket("PompaPompaci", secilenPompa);

            if (cmbPersonel.SelectedIndex == -1)
            {
                pompaPersoneller[secilenPompa - 1] = 0;
                etiket.Text = "-";
                return;
            }

            pompaPersoneller[secilenPompa - 1] = Convert.ToInt32(cmbPersonel.SelectedValue);
            etiket.Text = cmbPersonel.Text;
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            for (int no = 1; no <= 6; no++)
            {
                int i = no - 1;
                if (!calisiyor[i])
                    continue;

                sayaclar[i] = Math.Min(sayaclar[i] + hiz, hedefler[i]);

                decimal tutar = sayaclar[i] * fiyatlar[i];
                if (hedefTutar[i] > 0 && sayaclar[i] == hedefler[i])
                {
                    tutar = hedefTutar[i];
                }

                Etiket("lblLitre", no).Text = sayaclar[i].ToString("N2") + " L";
                Etiket("lblTutar", no).Text = tutar.ToString("N2") + " TL";

                if (sayaclar[i] == hedefler[i])
                {
                    calisiyor[i] = false;
                    DurumYaz(no, "Bekliyor");
                    VeriTabani.PompaDurumYaz(no, "Bekliyor");
                }
                if (!BirisCalisiyorMu())
                    timer1.Stop();
            }
        }
        private void timer2_Tick(object sender, EventArgs e)
        {
            timer2.Stop();

            bilgiYukle = true;
            cmbPersonel.DataSource = VeriTabani.PompaciGetir();
            cmbPersonel.DisplayMember = "adsoyad";
            cmbPersonel.ValueMember = "personel_id";

            if (secilenPompa > 0 && pompaPersoneller[secilenPompa - 1] > 0)
            {
                cmbPersonel.SelectedValue = pompaPersoneller[secilenPompa - 1];
            }
            else
            {
                cmbPersonel.SelectedIndex = -1;
            }
            bilgiYukle = false;
        }
        private void pnlPompa1_Click(object sender, EventArgs e)
        {
            PompaSec(1);
        }
        private void pnlPompa2_Click(object sender, EventArgs e)
        {
            PompaSec(2);
        }
        private void pnlPompa3_Click(object sender, EventArgs e)
        {
            PompaSec(3);
        }
        private void pnlPompa4_Click(object sender, EventArgs e)
        {
            PompaSec(4);
        }
        private void pnlPompa5_Click(object sender, EventArgs e)
        {
            PompaSec(5);
        }
        private void pnlPompa6_Click(object sender, EventArgs e)
        {
            PompaSec(6);
        }
        private void btnBaslat_Click(object sender, EventArgs e)
        {
            int i = secilenPompa - 1;
            bool gecerliPlaka = Regex.IsMatch(pompaPlakalar[i].Replace(" ", ""), @"^(0[1-9]|[1-7][0-9]|8[01])(?:[A-PR-VYZ](?!0+$)\d{2,5}|[A-PR-VYZ]{2}(?!0+$)\d{2,4}|[A-PR-VYZ]{3}(?!0+$)\d{2,3})$");

            if (VeriTabani.DurumGetir(secilenPompa) == "Arızalı")
            {
                MessageBox.Show("Pompa arızalı işlem yapılamaz.");
                return;
            }

            if (satisAcik[i])
            {
                if (calisiyor[i]) return;

                if (sayaclar[i] >= hedefler[i])
                {
                    MessageBox.Show("Bu pompa zaten dolu olduğu için işlem yapılamaz.");
                    return;
                }

                calisiyor[i] = true;
                DurumYaz(secilenPompa, "Dolumda");
                timer1.Start();
                return;
            }

            decimal girilenTutar = 0;
            decimal.TryParse(txtFiyat.Text.Replace('.', ','), out girilenTutar);

            if (cmbPersonel.SelectedIndex == -1 || txtPlaka.Text.Trim() == "")
            {
                MessageBox.Show("Pompacı veya plaka girin.");
                return;
            }
            if (!gecerliPlaka)
            {
                MessageBox.Show("Geçerli bir plaka girin.");
                return;
            }
            if (numLitre.Value == 0 && girilenTutar == 0)
            {
                MessageBox.Show("Litre ya da tutar girin.");
                return;
            }
            if (numLitre.Value > 0 && girilenTutar > 0)
            {
                MessageBox.Show("Litre ve tutardan sadece birini girin.");
                return;
            }

            fiyatlar[i] = VeriTabani.FiyatGetir(secilenPompa);

            if (girilenTutar > 0)
            {
                hedefler[i] = Math.Round(girilenTutar / fiyatlar[i], 2);
                hedefTutar[i] = girilenTutar;
            }
            else
            {
                hedefler[i] = numLitre.Value;
                hedefTutar[i] = 0;
            }

            if (hedefler[i] <= 0)
            {
                MessageBox.Show("Miktar çok küçük.");
                return;
            }
            if (VeriTabani.TankSeviyeGetir(secilenPompa) < hedefler[i])
            {
                MessageBox.Show("Tankta yeterli yakıt yok.");
                return;
            }

            pompaPersoneller[i] = (int)cmbPersonel.SelectedValue;
            pompaPlakalar[i] = txtPlaka.Text.Trim().ToUpperInvariant();
            sayaclar[i] = 0;
            satisAcik[i] = true;
            calisiyor[i] = true;
            GirisleriKilitle(true);
            DurumYaz(secilenPompa, "Dolumda");
            VeriTabani.PompaDurumYaz(secilenPompa, "Dolumda");
            timer1.Start();
        }
        private void btnDurdur_Click(object sender, EventArgs e)
        {
            int i = secilenPompa - 1;
            if (!calisiyor[i]) return;

            calisiyor[i] = false;
            DurumYaz(secilenPompa, "Bekliyor");
            VeriTabani.PompaDurumYaz(secilenPompa, "Bekliyor");

            if (!BirisCalisiyorMu()) timer1.Stop();
        }
        private void btnTamamla_Click(object sender, EventArgs e)
        {
            int i = secilenPompa - 1;

            if (satisAcik[i])
            {
                if (sayaclar[i] > 0)
                {
                    decimal tutar = 0;

                    if (hedefTutar[i] > 0 && sayaclar[i] == hedefler[i])
                    {
                        tutar = hedefTutar[i];
                    }
                    else
                    {
                        tutar = Math.Round(sayaclar[i] * fiyatlar[i], 2);
                    }

                    try
                    {
                        VeriTabani.SatisYap(secilenPompa, pompaPersoneller[i], pompaPlakalar[i], sayaclar[i], tutar);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Satış kaydedilemedi: " + ex.Message);
                        return;
                    }
                }

                calisiyor[i] = false;
                satisAcik[i] = false;
                sayaclar[i] = 0;

                if (!BirisCalisiyorMu())
                    timer1.Stop();

                DurumYaz(secilenPompa, "Boşta");
                VeriTabani.PompaDurumYaz(secilenPompa, "Boşta");
                DurumYenile();
                Etiket("lblLitre", secilenPompa).Text = "0,00 L";
                Etiket("lblTutar", secilenPompa).Text = "0,00 TL";
            }
            Temizle();
        }
        private void FiyatYaz()
        {
            lblYakitMotorin1.Text = "MOTORİN | " + VeriTabani.FiyatGetir(1).ToString("N2") + "₺ / L";
            lblYakitMotorin2.Text = "MOTORİN | " + VeriTabani.FiyatGetir(2).ToString("N2") + "₺ / L";
            lblYakitBenzin1.Text = "BENZİN 95 | " + VeriTabani.FiyatGetir(3).ToString("N2") + "₺ / L";
            lblYakitBenzin2.Text = "BENZİN 95 | " + VeriTabani.FiyatGetir(4).ToString("N2") + "₺ / L";
            lblYakitLPG1.Text = "LPG | " + VeriTabani.FiyatGetir(5).ToString("N2") + "₺ / L";
            lblYakitLPG2.Text = "LPG | " + VeriTabani.FiyatGetir(6).ToString("N2") + "₺ / L";
        }
        private void PompaSec(int no)
        {
            if (VeriTabani.DurumGetir(no) == "Arızalı")
            {
                MessageBox.Show("Pompa " + no + " arızalı olduğu için seçilemez.", "Pompa Seçilemez", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            secilenPompa = no;
            int i = no - 1;

            bilgiYukle = true;

            txtPlaka.Text = pompaPlakalar[i];

            if (pompaPersoneller[i] > 0) cmbPersonel.SelectedValue = pompaPersoneller[i];
            else cmbPersonel.SelectedIndex = -1;

            if (satisAcik[i] && hedefTutar[i] > 0)
            {
                numLitre.Value = 0;
                txtFiyat.Text = hedefTutar[i].ToString("0.##");
            }
            else if (satisAcik[i])
            {
                numLitre.Value = Math.Min(hedefler[i], numLitre.Maximum);
                txtFiyat.Clear();
            }
            else
            {
                numLitre.Value = 0;
                txtFiyat.Clear();
            }

            bilgiYukle = false;

            GirisleriKilitle(satisAcik[i]);
            lblIslemBaslik.Text = "POMPA " + no;
            pnlIslem.Enabled = true;
            SeciliPompa();
        }
        private void SeciliPompa()
        {
            if (secilenPompa == 1)
            {
                pnlPompa1.BackgroundImage = Properties.Resources.kart_pompa_motorin_secili;
            }
            else
            {
                pnlPompa1.BackgroundImage = Properties.Resources.kart_pompa_motorin;
            }
            if (secilenPompa == 2)
            {
                pnlPompa2.BackgroundImage = Properties.Resources.kart_pompa_motorin_secili;
            }
            else
            {
                pnlPompa2.BackgroundImage = Properties.Resources.kart_pompa_motorin;
            }
            if (secilenPompa == 3)
            {
                pnlPompa3.BackgroundImage = Properties.Resources.kart_pompa_benzin_secili;
            }
            else
            {
                pnlPompa3.BackgroundImage = Properties.Resources.kart_pompa_benzin;
            }
            if (secilenPompa == 4)
            {
                pnlPompa4.BackgroundImage = Properties.Resources.kart_pompa_benzin_secili;
            }
            else
            {
                pnlPompa4.BackgroundImage = Properties.Resources.kart_pompa_benzin;
            }
            if (secilenPompa == 5)
            {
                pnlPompa5.BackgroundImage = Properties.Resources.kart_pompa_lpg_secili;
            }
            else
            {
                pnlPompa5.BackgroundImage = Properties.Resources.kart_pompa_lpg;
            }
            if (secilenPompa == 6)
            {
                pnlPompa6.BackgroundImage = Properties.Resources.kart_pompa_lpg_secili;
            }
            else
            {
                pnlPompa6.BackgroundImage = Properties.Resources.kart_pompa_lpg;
            }
        }
        private void GirisleriKilitle(bool kilitle)
        {
            cmbPersonel.Enabled = !kilitle;
            txtPlaka.Enabled = !kilitle;
            numLitre.Enabled = !kilitle;
            txtFiyat.Enabled = !kilitle;
        }
        private bool BirisCalisiyorMu()
        {
            for (int i = 0; i < 6; i++)
            {
                if (calisiyor[i]) return true;
            }
            return false;
        }
        private void DurumYaz(int pompa, string durum)
        {
            Guna2Button btn = Durum(pompa);
            Color arkaplan;
            Color yazi;
            int gen;

            if (durum == "Dolumda")
            {
                arkaplan = Color.FromArgb(30, 45, 77);
                yazi = Color.FromArgb(96, 165, 250);
                gen = 97;
            }
            else if (durum == "Bekliyor")
            {
                arkaplan = Color.FromArgb(60, 50, 15);
                yazi = Color.FromArgb(250, 204, 21);
                gen = 100;
            }
            else if (durum == "Arızalı")
            {
                arkaplan = Color.FromArgb(56, 28, 34);
                yazi = Color.FromArgb(248, 113, 113);
                gen = 72;
            }
            else
            {
                durum = "Boşta";
                arkaplan = Color.FromArgb(20, 50, 40);
                yazi = Color.FromArgb(74, 222, 128);
                gen = 68;
            }

            int sag = btn.Right;
            btn.Text = "● " + durum;
            btn.Size = new Size(gen, 24);
            btn.Left = sag - gen;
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
        private void DurumBaslangic(int pompa)
        {
            string durum = VeriTabani.DurumGetir(pompa);

            if (durum == "Dolumda" || durum == "Bekliyor") VeriTabani.PompaDurumYaz(pompa, "Boşta");
        }
        private void Temizle()
        {
            int i = secilenPompa - 1;
            bilgiYukle = true;
            txtPlaka.Clear();
            txtFiyat.Clear();
            numLitre.Value = 0;
            cmbPersonel.SelectedIndex = -1;
            bilgiYukle = false;

            pompaPlakalar[i] = "";
            pompaPersoneller[i] = 0;
            Etiket("PompaPlaka", secilenPompa).Text = "-";
            Etiket("PompaPompaci", secilenPompa).Text = "-";

            GirisleriKilitle(false);
        }
        public void PersonelYenile()
        {
            timer2.Stop();
            timer2.Start();
        }

        public void DurumYenile()
        {
            VeriTabani.PompaArizaKontrol();

            for (int no = 1; no <= 6; no++)
            {
                if (satisAcik[no - 1]) continue;
                DurumYaz(no, VeriTabani.DurumGetir(no));
            }
        }
        private Label Etiket(string ad, int pompa)
        {
            return (Label)Controls.Find(ad + pompa, true)[0];
        }
        private Guna2Button Durum(int pompa)
        {
            return (Guna2Button)Controls.Find("btnDurum" + pompa, true)[0];
        }

        public bool AcikPompa()
        {
            for (int i = 0; i < 6; i++)
            {
                if (satisAcik[i] == true)
                {
                    return true;
                }
            }
            return false;
        }
    }
}