using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Projem
{
    public partial class frmProfil : Form
    {
        public frmProfil()
        {
            InitializeComponent();

            lblHarf.Text = GirisLog.Ad.Substring(0, 1).ToUpper();
            lblProfilAd.Text = GirisLog.AdSoyad;
            lblRolAd.Text = GirisLog.Rol;
            lblKullaniciAd.Text = GirisLog.KullaniciAdi;
            lblRol.Text = GirisLog.Rol;
            lblSaat.Text = GirisLog.GirisZamani.ToString("HH:mm");
        }
    }
}
