namespace Projem
{
    public partial class frmGiris : Form
    {
        public frmGiris()
        {
            InitializeComponent();

        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            pnlHata.Visible = false;
            string kadi = txtKullaniciAd.Text.Trim();
            string sifre = txtSifre.Text;

            if (kadi == "" || sifre == "")
            {
                HataGoster("Kullanıcı adı ve şifre boş olamaz.");
                return;
            }

            bool basarili;
            try
            {
                basarili = VeriTabani.GirisYap(kadi, sifre);

            }
            catch (Exception ex)
            {
                HataGoster("Veritabanına Bağlanılmadı.");
                return;
            }

            if (basarili)
            {
                kntPanel knt = new kntPanel();
                this.Hide();
                knt.ShowDialog();

                GirisLog.Kapat();
                txtKullaniciAd.Clear();
                txtSifre.Clear();
                this.Show();
            }
            else
            {
                HataGoster("Kullanıcı adı veya şifre hatalı.");
                txtSifre.Clear();
                txtSifre.Focus();
            }
        }
        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void HataGoster(string mesaj)
        {
            pnlHata.Visible = true;
            lblHata.Text = mesaj;
        }

        private void sfrGoster_CheckedChanged(object sender, EventArgs e)
        {
            if (sfrGoster.Checked)
            {
                pctGoz.Image = Properties.Resources.goz;
                txtSifre.UseSystemPasswordChar = false;
            }
            else
            {
                pctGoz.Image = Properties.Resources.kapali_goz;
                txtSifre.UseSystemPasswordChar = true;
            }
        }
    }
}
