namespace Projem
{
    partial class frmGiris
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGiris));
            btnGiris = new Guna2Button();
            pnlSol = new Guna2GradientPanel();
            pctLogo = new PictureBox();
            txtKullaniciAd = new Guna2TextBox();
            GirisYap = new Label();
            FormArac = new Guna2BorderlessForm(components);
            pnlHata = new Guna2Panel();
            lblHata = new Label();
            txtSifre = new Guna2TextBox();
            btnCikis = new Guna2Button();
            pctGoz = new Guna2PictureBox();
            sfrGoster = new Guna2CheckBox();
            pnlSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pctLogo).BeginInit();
            pnlHata.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pctGoz).BeginInit();
            SuspendLayout();
            // 
            // btnGiris
            // 
            btnGiris.Animated = true;
            btnGiris.BorderRadius = 12;
            btnGiris.Cursor = Cursors.Hand;
            btnGiris.CustomizableEdges = customizableEdges1;
            btnGiris.DisabledState.BorderColor = Color.DarkGray;
            btnGiris.DisabledState.CustomBorderColor = Color.DarkGray;
            btnGiris.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnGiris.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnGiris.FillColor = Color.FromArgb(37, 99, 235);
            btnGiris.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGiris.ForeColor = Color.White;
            btnGiris.HoverState.FillColor = Color.FromArgb(41, 109, 255);
            btnGiris.Location = new Point(284, 282);
            btnGiris.Name = "btnGiris";
            btnGiris.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnGiris.Size = new Size(262, 42);
            btnGiris.TabIndex = 2;
            btnGiris.Text = "GİRİŞ";
            btnGiris.Click += btnGiris_Click;
            // 
            // pnlSol
            // 
            pnlSol.Controls.Add(pctLogo);
            pnlSol.CustomizableEdges = customizableEdges3;
            pnlSol.Dock = DockStyle.Left;
            pnlSol.FillColor = Color.FromArgb(16, 26, 44);
            pnlSol.FillColor2 = Color.FromArgb(11, 16, 24);
            pnlSol.GradientMode = LinearGradientMode.Vertical;
            pnlSol.Location = new Point(0, 0);
            pnlSol.Name = "pnlSol";
            pnlSol.ShadowDecoration.CustomizableEdges = customizableEdges4;
            pnlSol.Size = new Size(250, 380);
            pnlSol.TabIndex = 1;
            // 
            // pctLogo
            // 
            pctLogo.BackColor = Color.Transparent;
            pctLogo.Image = Properties.Resources.logo_giris;
            pctLogo.Location = new Point(20, 125);
            pctLogo.Name = "pctLogo";
            pctLogo.Size = new Size(210, 130);
            pctLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pctLogo.TabIndex = 0;
            pctLogo.TabStop = false;
            // 
            // txtKullaniciAd
            // 
            txtKullaniciAd.BackColor = Color.Transparent;
            txtKullaniciAd.BorderColor = Color.FromArgb(42, 52, 68);
            txtKullaniciAd.BorderRadius = 12;
            txtKullaniciAd.CustomizableEdges = customizableEdges5;
            txtKullaniciAd.DefaultText = "";
            txtKullaniciAd.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtKullaniciAd.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtKullaniciAd.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtKullaniciAd.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtKullaniciAd.FillColor = Color.FromArgb(29, 37, 50);
            txtKullaniciAd.FocusedState.BorderColor = Color.FromArgb(59, 130, 246);
            txtKullaniciAd.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtKullaniciAd.ForeColor = Color.FromArgb(226, 232, 240);
            txtKullaniciAd.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtKullaniciAd.IconLeft = Properties.Resources.ikon_kullanici;
            txtKullaniciAd.IconLeftOffset = new Point(5, 0);
            txtKullaniciAd.IconLeftSize = new Size(28, 28);
            txtKullaniciAd.Location = new Point(284, 149);
            txtKullaniciAd.Margin = new Padding(4);
            txtKullaniciAd.Name = "txtKullaniciAd";
            txtKullaniciAd.PlaceholderForeColor = Color.FromArgb(138, 153, 174);
            txtKullaniciAd.PlaceholderText = "Kullanıcı Adı";
            txtKullaniciAd.SelectedText = "";
            txtKullaniciAd.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtKullaniciAd.Size = new Size(382, 42);
            txtKullaniciAd.TabIndex = 0;
            txtKullaniciAd.TextOffset = new Point(0, 1);
            // 
            // GirisYap
            // 
            GirisYap.AutoSize = true;
            GirisYap.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            GirisYap.ForeColor = Color.White;
            GirisYap.Location = new Point(284, 119);
            GirisYap.Name = "GirisYap";
            GirisYap.Size = new Size(89, 25);
            GirisYap.TabIndex = 1;
            GirisYap.Text = "Giriş Yap";
            // 
            // FormArac
            // 
            FormArac.AnimateWindow = true;
            FormArac.AnimationType = Guna2BorderlessForm.AnimateWindowType.AW_CENTER;
            FormArac.BorderRadius = 14;
            FormArac.ContainerControl = this;
            FormArac.DockIndicatorTransparencyValue = 0.6D;
            FormArac.DragForm = false;
            FormArac.ResizeForm = false;
            FormArac.TransparentWhileDrag = true;
            // 
            // pnlHata
            // 
            pnlHata.BorderColor = Color.FromArgb(91, 42, 46);
            pnlHata.BorderRadius = 10;
            pnlHata.BorderThickness = 1;
            pnlHata.Controls.Add(lblHata);
            pnlHata.CustomizableEdges = customizableEdges13;
            pnlHata.FillColor = Color.FromArgb(42, 21, 23);
            pnlHata.Location = new Point(284, 77);
            pnlHata.Name = "pnlHata";
            pnlHata.ShadowDecoration.CustomizableEdges = customizableEdges14;
            pnlHata.Size = new Size(382, 34);
            pnlHata.TabIndex = 3;
            pnlHata.Visible = false;
            // 
            // lblHata
            // 
            lblHata.AutoSize = true;
            lblHata.BackColor = Color.Transparent;
            lblHata.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblHata.ForeColor = Color.FromArgb(248, 113, 113);
            lblHata.Location = new Point(86, 7);
            lblHata.Name = "lblHata";
            lblHata.Size = new Size(211, 20);
            lblHata.TabIndex = 2;
            lblHata.Text = "Kullanıcı adı veya şifre hatalı.";
            // 
            // txtSifre
            // 
            txtSifre.BackColor = Color.Transparent;
            txtSifre.BorderColor = Color.FromArgb(42, 52, 68);
            txtSifre.BorderRadius = 12;
            txtSifre.CustomizableEdges = customizableEdges11;
            txtSifre.DefaultText = "";
            txtSifre.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtSifre.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtSifre.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtSifre.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtSifre.FillColor = Color.FromArgb(29, 37, 50);
            txtSifre.FocusedState.BorderColor = Color.FromArgb(59, 130, 246);
            txtSifre.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtSifre.ForeColor = Color.FromArgb(226, 232, 240);
            txtSifre.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSifre.IconLeft = Properties.Resources.ikon_kilit;
            txtSifre.IconLeftOffset = new Point(5, 0);
            txtSifre.IconLeftSize = new Size(28, 28);
            txtSifre.Location = new Point(284, 203);
            txtSifre.Margin = new Padding(4);
            txtSifre.Name = "txtSifre";
            txtSifre.PlaceholderForeColor = Color.FromArgb(138, 153, 174);
            txtSifre.PlaceholderText = "Şifre";
            txtSifre.SelectedText = "";
            txtSifre.ShadowDecoration.CustomizableEdges = customizableEdges12;
            txtSifre.Size = new Size(382, 42);
            txtSifre.TabIndex = 1;
            txtSifre.TextOffset = new Point(0, 1);
            txtSifre.UseSystemPasswordChar = true;
            // 
            // btnCikis
            // 
            btnCikis.Animated = true;
            btnCikis.BackColor = Color.Transparent;
            btnCikis.BorderColor = Color.FromArgb(42, 52, 68);
            btnCikis.BorderRadius = 12;
            btnCikis.BorderThickness = 1;
            btnCikis.Cursor = Cursors.Hand;
            btnCikis.CustomizableEdges = customizableEdges9;
            btnCikis.DisabledState.BorderColor = Color.DarkGray;
            btnCikis.DisabledState.CustomBorderColor = Color.DarkGray;
            btnCikis.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnCikis.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnCikis.FillColor = Color.Transparent;
            btnCikis.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCikis.ForeColor = Color.FromArgb(148, 163, 184);
            btnCikis.HoverState.FillColor = Color.FromArgb(29, 37, 50);
            btnCikis.Location = new Point(556, 282);
            btnCikis.Name = "btnCikis";
            btnCikis.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnCikis.Size = new Size(110, 42);
            btnCikis.TabIndex = 3;
            btnCikis.Text = "Çıkış";
            btnCikis.Click += btnCikis_Click;
            // 
            // pctGoz
            // 
            pctGoz.BackColor = Color.Transparent;
            pctGoz.BackgroundImageLayout = ImageLayout.Zoom;
            pctGoz.CustomizableEdges = customizableEdges7;
            pctGoz.FillColor = Color.Transparent;
            pctGoz.Image = Properties.Resources.kapali_goz;
            pctGoz.ImageRotate = 0F;
            pctGoz.Location = new Point(533, 252);
            pctGoz.Name = "pctGoz";
            pctGoz.ShadowDecoration.CustomizableEdges = customizableEdges8;
            pctGoz.Size = new Size(24, 24);
            pctGoz.SizeMode = PictureBoxSizeMode.StretchImage;
            pctGoz.TabIndex = 8;
            pctGoz.TabStop = false;
            // 
            // sfrGoster
            // 
            sfrGoster.AutoSize = true;
            sfrGoster.CheckedState.BorderColor = Color.FromArgb(94, 148, 255);
            sfrGoster.CheckedState.BorderRadius = 0;
            sfrGoster.CheckedState.BorderThickness = 0;
            sfrGoster.CheckedState.FillColor = Color.FromArgb(94, 148, 255);
            sfrGoster.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            sfrGoster.ForeColor = Color.White;
            sfrGoster.Location = new Point(555, 252);
            sfrGoster.Name = "sfrGoster";
            sfrGoster.RightToLeft = RightToLeft.Yes;
            sfrGoster.Size = new Size(111, 24);
            sfrGoster.TabIndex = 7;
            sfrGoster.Text = "Şifre Göster";
            sfrGoster.TextAlign = ContentAlignment.MiddleCenter;
            sfrGoster.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            sfrGoster.UncheckedState.BorderRadius = 0;
            sfrGoster.UncheckedState.BorderThickness = 0;
            sfrGoster.UncheckedState.FillColor = Color.FromArgb(125, 137, 149);
            sfrGoster.UseVisualStyleBackColor = false;
            sfrGoster.CheckedChanged += sfrGoster_CheckedChanged;
            // 
            // frmGiris
            // 
            AcceptButton = btnGiris;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 31, 42);
            ClientSize = new Size(700, 380);
            Controls.Add(pctGoz);
            Controls.Add(sfrGoster);
            Controls.Add(btnCikis);
            Controls.Add(txtSifre);
            Controls.Add(pnlHata);
            Controls.Add(txtKullaniciAd);
            Controls.Add(btnGiris);
            Controls.Add(GirisYap);
            Controls.Add(pnlSol);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Giriş";
            pnlSol.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pctLogo).EndInit();
            pnlHata.ResumeLayout(false);
            pnlHata.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pctGoz).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna2Button btnGiris;
        private Guna2GradientPanel pnlSol;
        private PictureBox pctLogo;
        private Guna2TextBox txtKullaniciAd;
        private Label GirisYap;
        private Guna2BorderlessForm FormArac;
        private Guna2Panel pnlHata;
        private Guna2TextBox txtSifre;
        private Label lblHata;
        private Guna2Button btnCikis;
        private Guna2PictureBox pctGoz;
        private Guna2CheckBox sfrGoster;
    }
}