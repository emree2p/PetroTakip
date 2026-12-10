using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Projem
{
    public partial class frmSorunBelirt : Form
    {
        public string Tur = "";
        public string Nerede = "";
        public string Mesaj = "";

        public frmSorunBelirt()
        {
            InitializeComponent();

            lblPersonel.Text = GirisLog.AdSoyad;

            cmbNerede.Items.AddRange(new string[] { 
                "Pompa 1",
                "Pompa 2",
                "Pompa 3", 
                "Pompa 4", 
                "Pompa 5", 
                "Pompa 6" 
            });
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbNerede.SelectedIndex == -1)
            {
                MessageBox.Show("Sorunun Nerede Olduğunu Seçmelisiniz.");
                return;
            }

            if (txtMesaj.Text.Trim().Length < 3)
            {
                MessageBox.Show("Lütfen Sorunu Kısaca Açıklayınız.");
                return;
            }

            if (cmbNerede.SelectedIndex <= 5)
            {
                Tur = "Pompa Arızası";

            }
            else if (cmbNerede.SelectedIndex <= 11)
            {
                Tur = "Tank Sorunu";
            }
            else
            {
                Tur = "Diğer";
            }

            Nerede = cmbNerede.Text;
            Mesaj = txtMesaj.Text.Trim();
            DialogResult = DialogResult.OK;
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
