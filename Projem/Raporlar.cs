namespace Projem
{
    public partial class Raporlar : UserControl
    {
        int seciliRapor = 0;
        public Raporlar()
        {
            InitializeComponent();
        }

        private void Raporlar_Load(object sender, EventArgs e)
        {
            dtpBaslangic.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpBitis.Value = DateTime.Today;
        }
        private void dgvRapor_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvRapor.ClearSelection();
            dgvRapor.CurrentCell = null;
        }
        private void pnlRaporKasa_Click(object sender, EventArgs e)
        {
            seciliRapor = 1;
            secilmisRapor();
        }
        private void pnlRaporSatis_Click(object sender, EventArgs e)
        {
            seciliRapor = 2;
            secilmisRapor();
        }
        private void pnlRaporStok_Click(object sender, EventArgs e)
        {
            seciliRapor = 3;
            secilmisRapor();
        }
        private void pnlRaporOturum_Click(object sender, EventArgs e)
        {
            seciliRapor = 4;
            secilmisRapor();
        }
        private void btnOlustur_Click(object sender, EventArgs e)
        {
            if (seciliRapor == 1)
            {
                RaporOlustur();
            }
            else if (seciliRapor == 2)
            {
                RaporOlustur();
            }
            else if (seciliRapor == 3)
            {
                RaporOlustur();
            }
            else if (seciliRapor == 4)
            {
                RaporOlustur();
            }
            else
            {
                MessageBox.Show("Lütfen bir rapor türü seçin.");
            }
        }
        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            DataTable dt = dgvRapor.DataSource as DataTable;

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Önce bir rapor oluşturun.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV Dosyası|*.csv";
            if (sfd.ShowDialog() != DialogResult.OK) return;

            StringBuilder sb = new StringBuilder();

            foreach (DataColumn kolon in dt.Columns)
            {
                sb.Append(kolon.ColumnName + ";");
            }
            sb.AppendLine();

            foreach (DataRow satir in dt.Rows)
            {
                foreach (object deger in satir.ItemArray)
                {
                    sb.Append(deger + ";");
                }
                sb.AppendLine();
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Rapor başarıyla dışa aktarıldı.");
        }
        private void RaporOlustur()
        {
            DateTime bas = dtpBaslangic.Value.Date;
            DateTime bit = dtpBitis.Value.Date;

            if (bas > bit)
            {
                MessageBox.Show("Başlangıç tarihi bitiş tarihinden sonra olamaz.");
                return;
            }

            dgvRapor.Columns.Clear();

            if (seciliRapor == 1)
                dgvRapor.DataSource = VeriTabani.KasaRaporuGetir(bas, bit);
            else if (seciliRapor == 2)
                dgvRapor.DataSource = VeriTabani.SatisRaporuGetir(bas, bit);
            else if (seciliRapor == 3)
                dgvRapor.DataSource = VeriTabani.StokRaporuGetir(bas, bit);
            else if (seciliRapor == 4)
                dgvRapor.DataSource = VeriTabani.OturumKayitlari(bas, bit);

            if (dgvRapor.Rows.Count > 0)
            {
                dgvRapor.FirstDisplayedScrollingRowIndex = 0;
                dgvScroll.Value = dgvScroll.Minimum;
            }

            foreach (DataGridViewColumn kolon in dgvRapor.Columns)
            {
                if (kolon.ValueType == typeof(decimal)) kolon.DefaultCellStyle.Format = "N2";
                else if (kolon.ValueType == typeof(DateTime)) kolon.DefaultCellStyle.Format = "dd.MM.yyyy";
            }

            lblOzet.Text = dgvRapor.Rows.Count + " kayıt listelendi.";
        }
        private void secilmisRapor()
        {
            if (seciliRapor == 1)
            {
                pnlRaporKasa.BackgroundImage = Properties.Resources.kart_rapor_kasa_secili;
            }
            else
            {
                pnlRaporKasa.BackgroundImage = Properties.Resources.kart_rapor_kasa;
            }
            if (seciliRapor == 2)
            {
                pnlRaporSatis.BackgroundImage = Properties.Resources.kart_rapor_satis_secili;
            }
            else
            {
                pnlRaporSatis.BackgroundImage = Properties.Resources.kart_rapor_satis;
            }
            if (seciliRapor == 3)
            {
                pnlRaporStok.BackgroundImage = Properties.Resources.kart_rapor_stok_secili;
            }
            else
            {
                pnlRaporStok.BackgroundImage = Properties.Resources.kart_rapor_stok;
            }
            if (seciliRapor == 4)
            {
                pnlRaporOturum.BackgroundImage = Properties.Resources.kart_rapor_oturum_secili;
            }
            else
            {
                pnlRaporOturum.BackgroundImage = Properties.Resources.kart_rapor_oturum;
            }
        }
    }
}