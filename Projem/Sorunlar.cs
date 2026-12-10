namespace Projem
{
    public partial class Sorunlar : UserControl
    {
        public Sorunlar()
        {
            InitializeComponent();
            dgvSorun.AutoGenerateColumns = false;
            dgvSorun.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSorun.MultiSelect = false;
        }

        private void Sorunlar_Load(object sender, EventArgs e)
        {
            Yenile();
        }
        private void dgvSorun_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvSorun.ClearSelection();
            dgvSorun.CurrentCell = null;
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            Yenile();
        }
        private void Yenile()
        {
            string seciliKaynak = "";
            int seciliId = 0;
            if (dgvSorun.CurrentRow != null)
            {
                DataRowView secili = (DataRowView)dgvSorun.CurrentRow.DataBoundItem;
                seciliKaynak = secili["kaynak"].ToString();
                seciliId = (int)secili["Id"];
            }

            int ilk = dgvSorun.FirstDisplayedScrollingRowIndex;

            DataTable dt = VeriTabani.SorunlariGetir();
            dgvSorun.DataSource = dt;

            if (ilk > 0 && ilk < dgvSorun.Rows.Count)
                dgvSorun.FirstDisplayedScrollingRowIndex = ilk;

            foreach (DataGridViewRow satir in dgvSorun.Rows)
            {
                DataRowView v = (DataRowView)satir.DataBoundItem;
                satir.DefaultCellStyle.ForeColor = v["durum"].ToString() == "Sorunlu" ? Color.Firebrick : Color.Gray;

                if (seciliId != 0 && v["Kaynak"].ToString() == seciliKaynak && (int)v["Id"] == seciliId)
                {
                    dgvSorun.CurrentCell = satir.Cells[0];
                }
            }

            lblMevcutSorun.Text = dt.Select("durum = 'Sorunlu'").Length.ToString();
            lblPompaArizasi.Text = dt.Select("Durum = 'Sorunlu' AND [Tür] = 'Pompa Arızası'").Length.ToString();
            lblKritikStok.Text = dt.Select("Durum = 'Sorunlu' AND [Tür] = 'Kritik Stok'").Length.ToString();
            lblCozulen.Text = dt.Select("Durum = 'Çözüldü'").Length.ToString();
        }

        private void btnSorunBelirt_Click(object sender, EventArgs e)
        {
            using (frmSorunBelirt frm = new frmSorunBelirt())
            {
                if (frm.ShowDialog() != DialogResult.OK) return;

                VeriTabani.SorunBelirt(GirisLog.personelId, frm.Tur, frm.Nerede, frm.Mesaj);
            }
            Yenile();
        }

        private void btnSorunCoz_Click(object sender, EventArgs e)
        {
            if (dgvSorun.CurrentRow == null)
            {
                MessageBox.Show("Çözmek istediğiniz sorunu seçiniz.");
                return;
            }

            DataRowView satir = (DataRowView)dgvSorun.CurrentRow.DataBoundItem;

            if (satir["Durum"].ToString() == "Çözüldü")
            {
                MessageBox.Show("Seçili sorun zaten çözülmüş.");
                return;
            }

            string kaynak = satir["Kaynak"].ToString();

            if (kaynak == "S" && satir["Tür"].ToString() == "Kritik Stok")
            {
                MessageBox.Show("Kritik stok uyarısı, tank dolumu yapılınca çözülecektir.");
                return;
            }

            VeriTabani.SorunCoz(kaynak, (int)satir["Id"]);
            Yenile();
        }
    }
} 