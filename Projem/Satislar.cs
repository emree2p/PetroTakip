 namespace Projem
{
    public partial class Satislar : UserControl
    {
        public Satislar()
        {
            InitializeComponent();

            cmbYakitBox.SelectedIndexChanged += cmbYakitBox_SelectedIndexChanged;
        }

        private void Satislar_Load(object sender, EventArgs e)
        {
            Yenile();
            cmbYakitBox.SelectedIndex = 0;
        }
        private void txtPlakaAra_TextChanged(object sender, EventArgs e)
        {
            Filtrele();
        }
        private void cmbYakitBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            Filtrele();
        }
        private void dgvSatis_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvSatis.ClearSelection();
            dgvSatis.CurrentCell = null;
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            Yenile();
        }
        private void Yenile()
        {
            DataTable yeni = VeriTabani.SatislariGetir();
            DataTable eski = dgvSatis.DataSource as DataTable;

            if (eski != null && eski.Rows.Count == yeni.Rows.Count) return;

            dgvSatis.DataSource = yeni;
            Filtrele();

            DataRow ozet = VeriTabani.OzetGetir().Rows[0];
            lblCiro.Text = ((decimal)ozet["Ciro"]).ToString("N2") + " ₺";
            lblLitre.Text = ((decimal)ozet["Litre"]).ToString("N2") + " L";
            lblOrtalama.Text = ((decimal)ozet["Ortalama"]).ToString("N2") + " ₺";
        }
        private void Filtrele()
        {
            DataTable tablo = dgvSatis.DataSource as DataTable;
            if (tablo == null) return;

            string filtrele = "";
            string plaka = txtPlakaAra.Text.Trim().Replace("'", "''");
            if (plaka != "")
            {
                filtrele = "Plaka LIKE '%" + plaka + "%'";
            }

            if (cmbYakitBox.SelectedIndex > 0)
            {
                if (filtrele != "")
                {
                    filtrele = filtrele + " AND ";
                }
                filtrele = filtrele + "[Yakıt] = '" + cmbYakitBox.Text + "'";
            }

            tablo.DefaultView.RowFilter = filtrele;
        }
    }
}
