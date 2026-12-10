using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Projem
{
    public partial class frmSifreDegistir : Form
    {
        public frmSifreDegistir()
        {
            InitializeComponent();
        }

        private void frmSifreDegistir_Shown(object sender, EventArgs e)
        {
            txtMevcutSifre.UseSystemPasswordChar = false;
            txtYeniSifre.UseSystemPasswordChar = false;
            txtYeniSifreTekrar.UseSystemPasswordChar = false;

            txtMevcutSifre.UseSystemPasswordChar = true;
            txtYeniSifre.UseSystemPasswordChar = true;
            txtYeniSifreTekrar.UseSystemPasswordChar = true;
        }

        private void sfrGoster_CheckedChanged(object sender, EventArgs e)
        {
            if (sfrGoster.Checked)
            {
                pctGoz.Image = Properties.Resources.goz;
                txtMevcutSifre.UseSystemPasswordChar = false;
                txtYeniSifre.UseSystemPasswordChar = false;
                txtYeniSifreTekrar.UseSystemPasswordChar = false;
            }
            else
            {
                pctGoz.Image = Properties.Resources.kapali_goz;
                txtMevcutSifre.UseSystemPasswordChar = true;
                txtYeniSifre.UseSystemPasswordChar = true;
                txtYeniSifreTekrar.UseSystemPasswordChar = true;
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string eski = txtMevcutSifre.Text;
            string yeni = txtYeniSifre.Text;
            string tekrar = txtYeniSifreTekrar.Text;

            if (eski == "" || yeni == "" || tekrar == "")
            {
                lblHata.Visible = true;
                lblHata.Text = "Lütfen tüm alanları doldurunuz.";
            }
            else if (yeni.Length < 4)
            {
                lblHata.Visible = true;
                lblHata.Text = "Yeni şifre en az 4 karakter olmalıdır.";
            }
            else if (yeni.Contains(" "))
            {
                lblHata.Visible = true;
                lblHata.Text = "Yeni şifre boşluk içeremez.";
            }
            else if (yeni != tekrar)
            {
                lblHata.Visible = true;
                lblHata.Text = "Yeni şifreler uyuşmuyor.";
            }
            else if (yeni == eski)
            {
                lblHata.Visible = true;
                lblHata.Text = "Yeni şifre mevcut şifreyle aynı olamaz.";
            }
            else if (!VeriTabani.SifreDegistir(GirisLog.personelId, eski, yeni))
            {
                lblHata.Visible = true;
                lblHata.Text = "Mevcut şifre yanlış.";
            }
            else
            {
                lblHata.Visible = false;
                MessageBox.Show("Şifre başarıyla değiştirildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
        }
    }
}