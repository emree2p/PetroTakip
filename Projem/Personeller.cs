namespace Projem
{
    public partial class Personeller : UserControl
    {
        public Personeller()
        {
            InitializeComponent();
        }

        private void Personeller_Load(object sender, EventArgs e)
        {
            Yenile();
        }
        private void dgvPersonel_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvPersonel.ClearSelection();
            dgvPersonel.CurrentCell = null;
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            Yenile();
        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();
            string kadi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if(ad == "" || soyad == "" || cmbRol.SelectedIndex == -1 || kadi == "" || sifre == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (kadi.Contains(" "))
            {
                MessageBox.Show("Kullanıcı adı boşluk içeremez.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (kadi.Length < 3)
            {
                MessageBox.Show("Kullanıcı adı en az 3 karakter olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(sifre.Length < 4)
            {
                MessageBox.Show("Şifre en az 4 karakter olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (sifre.Contains(" "))
            {
                MessageBox.Show("Şifre boşluk içeremez.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (VeriTabani.KullaniciAdiKontrol(kadi))
            {
                MessageBox.Show("Bu kullanıcı adı zaten kullanılıyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

                VeriTabani.PersonelEkle(ad, soyad, cmbRol.Text, kadi, sifre);
                txtAd.Clear();
                txtSoyad.Clear();
                cmbRol.SelectedIndex = -1;
                txtKullaniciAdi.Clear();
                txtSifre.Clear();

            Yenile();
        }
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvPersonel.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz personeli seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            int id = Convert.ToInt32(dgvPersonel.SelectedRows[0].Cells["colId"].Value);
            string rol = dgvPersonel.SelectedRows[0].Cells["colRol"].Value.ToString();

            if(id == GirisLog.personelId)
            {
                MessageBox.Show("Kendi profilinizi silemezsiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if(rol == "Yönetici" && VeriTabani.PersonelSayisiGetir("Yönetici") <= 1)
            {
                MessageBox.Show("En az bir yönetici olmak zorundadır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili personel silinsin mi?",
                    "Personel İşlemi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    VeriTabani.PersonelSil(id);
                    Yenile();

                    MessageBox.Show("Personel başarıyla silindi.");
                }
        }
        private void Yenile()
        {
            int ilk = dgvPersonel.FirstDisplayedScrollingRowIndex;

            dgvPersonel.DataSource = VeriTabani.PersonelGetir();

            if (ilk > 0 && ilk < dgvPersonel.Rows.Count)
                dgvPersonel.FirstDisplayedScrollingRowIndex = ilk;

            lblToplam.Text = VeriTabani.PersonelSayisiGetir("").ToString();
            lblYonetici.Text = VeriTabani.PersonelSayisiGetir("Yönetici").ToString();
            lblPompaci.Text = VeriTabani.PersonelSayisiGetir("Pompacı").ToString();
            lblKasiyer.Text = VeriTabani.PersonelSayisiGetir("Kasiyer").ToString();
        }
    }
}