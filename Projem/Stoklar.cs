namespace Projem
{
    public partial class Stoklar : UserControl
    {
        public Stoklar()
        {
            InitializeComponent();
        }

        private void Stoklar_Load(object sender, EventArgs e)
        {
            Yenile();
        }
        private void dgvStok_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvStok.ClearSelection();
            dgvStok.CurrentCell = null;
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            Yenile();
        }
        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            string hareket = cmbHareket.Text == "Tümü" ? "" : cmbHareket.Text;
            string yakit = cmbYakit.Text == "Tümü" ? "" : cmbYakit.Text;

            DataTable dt = (DataTable)dgvStok.DataSource;
            dt.DefaultView.RowFilter = "Hareket LIKE '%" + hareket + "%' AND [Yakıt] LIKE '%" + yakit + "%'";

            if (dgvStok.Rows.Count > 0)
            {
                dgvStok.FirstDisplayedScrollingRowIndex = 0;
                dgvScroll.Value = dgvScroll.Minimum;
            }
        }
        private void Filtrele()
        {
            string hareket = cmbHareket.Text == "Tümü" ? "" : cmbHareket.Text;
            string yakit = cmbYakit.Text == "Tümü" ? "" : cmbYakit.Text;

            DataTable dt = (DataTable)dgvStok.DataSource;
            dt.DefaultView.RowFilter = "Hareket LIKE '%" + hareket + "%' AND [Yakıt] LIKE '%" + yakit + "%'";
        }
        private void Yenile()
        {
            int ilk = dgvStok.FirstDisplayedScrollingRowIndex;
            dgvStok.DataSource = VeriTabani.StokHarketleriGetir();
            Filtrele();

            if (ilk > 0 && ilk < dgvStok.Rows.Count)
                dgvStok.FirstDisplayedScrollingRowIndex = ilk;

            lblToplamStok1.Text = VeriTabani.ToplamStokGetir("Motorin").ToString("N0") + " L";
            lblToplamStok2.Text = VeriTabani.ToplamStokGetir("Benzin 95").ToString("N0") + " L";
            lblToplamStok3.Text = VeriTabani.ToplamStokGetir("LPG").ToString("N0") + " L";
        }
    }
}
