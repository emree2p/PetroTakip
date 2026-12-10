namespace Projem
{
    public partial class Kasa : UserControl
    {
        public Kasa()
        {
            InitializeComponent();
        }

        private void Kasa_Load(object sender, EventArgs e)
        {
            Yenile();
        }
        private void dgvKasa_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvKasa.ClearSelection();
            dgvKasa.CurrentCell = null;
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            Yenile();
        }
        private void Yenile()
        {
            int ilk = dgvKasa.FirstDisplayedScrollingRowIndex;

            dgvKasa.DataSource = VeriTabani.KasaGetir();

            if (ilk > 0 && ilk < dgvKasa.Rows.Count)
                dgvKasa.FirstDisplayedScrollingRowIndex = ilk;

            DataRow ozet = VeriTabani.OzetGetir().Rows[0];

            lblAy.Text = Convert.ToDecimal(VeriTabani.KasaAyBasi().Rows[0]["ToplamAyBasi"]).ToString("N2") + " ₺";
            lblGiren.Text = Convert.ToDecimal(VeriTabani.KasaGiren().Rows[0]["ToplamGiren"]).ToString("N2") + " ₺";
            lblCikan.Text = Convert.ToDecimal(VeriTabani.KasaCikan().Rows[0]["ToplamCikan"]).ToString("N2") + " ₺";
            decimal KarZarar = Convert.ToDecimal(VeriTabani.KasaKarZarar().Rows[0]["KarZarar"]);
            lblKarZarar.Text = KarZarar.ToString("N2") + " ₺";
            lblCiro1.Text = ((decimal)ozet["Ciro"]).ToString("N2") + " ₺";
            lblLitre1.Text = ((decimal)ozet["Litre"]).ToString("N2") + " L";
            lblOrtalama1.Text = ((decimal)ozet["Ortalama"]).ToString("N2") + " ₺";

            if (KarZarar < 0)
            {
                pnlKarZarar.BackgroundImage = Properties.Resources.kart_kasa_zarar;
                lblKarZarar.ForeColor = Color.FromArgb(255, 119, 119);
            }
            else
            {
                pnlKarZarar.BackgroundImage = Properties.Resources.kart_kasa_kar;
                lblKarZarar.ForeColor = Color.FromArgb(75, 225, 130);
            }
        }
    }
}
