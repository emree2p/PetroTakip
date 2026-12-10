namespace Projem
{
    partial class frmSifreDegistir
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSifreDegistir));
            FormArac = new Guna2BorderlessForm(components);
            lblUstYazi = new Label();
            txtMevcutSifre = new Guna2TextBox();
            txtYeniSifre = new Guna2TextBox();
            btnKaydet = new Guna2Button();
            txtYeniSifreTekrar = new Guna2TextBox();
            btnIptal = new Guna2Button();
            lblHata = new Label();
            sfrGoster = new Guna2CheckBox();
            pctGoz = new Guna2PictureBox();
            ((System.ComponentModel.ISupportInitialize)pctGoz).BeginInit();
            SuspendLayout();
            // 
            // FormArac
            // 
            FormArac.AnimateWindow = true;
            FormArac.AnimationInterval = 250;
            FormArac.BorderRadius = 16;
            FormArac.ContainerControl = this;
            FormArac.DockIndicatorTransparencyValue = 0.6D;
            FormArac.DragForm = false;
            FormArac.ResizeForm = false;
            FormArac.TransparentWhileDrag = true;
            // 
            // lblUstYazi
            // 
            lblUstYazi.AutoSize = true;
            lblUstYazi.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            lblUstYazi.ForeColor = Color.White;
            lblUstYazi.Location = new Point(127, 21);
            lblUstYazi.Name = "lblUstYazi";
            lblUstYazi.Size = new Size(127, 25);
            lblUstYazi.TabIndex = 0;
            lblUstYazi.Text = "Şifre Değiştir";
            lblUstYazi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtMevcutSifre
            // 
            txtMevcutSifre.BackColor = Color.Transparent;
            txtMevcutSifre.BorderColor = Color.FromArgb(42, 52, 68);
            txtMevcutSifre.BorderRadius = 12;
            txtMevcutSifre.CustomizableEdges = customizableEdges5;
            txtMevcutSifre.DefaultText = "";
            txtMevcutSifre.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtMevcutSifre.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtMevcutSifre.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtMevcutSifre.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtMevcutSifre.FillColor = Color.FromArgb(29, 37, 50);
            txtMevcutSifre.FocusedState.BorderColor = Color.FromArgb(59, 130, 246);
            txtMevcutSifre.FocusedState.PlaceholderForeColor = Color.FromArgb(138, 153, 174);
            txtMevcutSifre.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtMevcutSifre.ForeColor = Color.FromArgb(226, 232, 240);
            txtMevcutSifre.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtMevcutSifre.HoverState.PlaceholderForeColor = Color.FromArgb(138, 153, 174);
            txtMevcutSifre.IconLeft = Properties.Resources.ikon_kilit;
            txtMevcutSifre.IconLeftOffset = new Point(5, 0);
            txtMevcutSifre.IconLeftSize = new Size(28, 28);
            txtMevcutSifre.Location = new Point(24, 66);
            txtMevcutSifre.Margin = new Padding(4);
            txtMevcutSifre.Name = "txtMevcutSifre";
            txtMevcutSifre.PlaceholderForeColor = Color.FromArgb(138, 153, 174);
            txtMevcutSifre.PlaceholderText = "Mevcut Şifre";
            txtMevcutSifre.SelectedText = "";
            txtMevcutSifre.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtMevcutSifre.Size = new Size(332, 42);
            txtMevcutSifre.TabIndex = 0;
            txtMevcutSifre.UseSystemPasswordChar = true;
            // 
            // txtYeniSifre
            // 
            txtYeniSifre.BackColor = Color.Transparent;
            txtYeniSifre.BorderColor = Color.FromArgb(42, 52, 68);
            txtYeniSifre.BorderRadius = 12;
            txtYeniSifre.CustomizableEdges = customizableEdges9;
            txtYeniSifre.DefaultText = "";
            txtYeniSifre.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtYeniSifre.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtYeniSifre.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtYeniSifre.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtYeniSifre.FillColor = Color.FromArgb(29, 37, 50);
            txtYeniSifre.FocusedState.BorderColor = Color.FromArgb(59, 130, 246);
            txtYeniSifre.FocusedState.PlaceholderForeColor = Color.FromArgb(138, 153, 174);
            txtYeniSifre.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtYeniSifre.ForeColor = Color.FromArgb(226, 232, 240);
            txtYeniSifre.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtYeniSifre.HoverState.PlaceholderForeColor = Color.FromArgb(138, 153, 174);
            txtYeniSifre.IconLeft = Properties.Resources.ikon_kilit;
            txtYeniSifre.IconLeftOffset = new Point(5, 0);
            txtYeniSifre.IconLeftSize = new Size(28, 28);
            txtYeniSifre.Location = new Point(24, 120);
            txtYeniSifre.Margin = new Padding(4);
            txtYeniSifre.Name = "txtYeniSifre";
            txtYeniSifre.PlaceholderForeColor = Color.FromArgb(138, 153, 174);
            txtYeniSifre.PlaceholderText = "Yeni Şifre";
            txtYeniSifre.SelectedText = "";
            txtYeniSifre.ShadowDecoration.CustomizableEdges = customizableEdges10;
            txtYeniSifre.Size = new Size(332, 42);
            txtYeniSifre.TabIndex = 1;
            txtYeniSifre.UseSystemPasswordChar = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Animated = true;
            btnKaydet.BackColor = Color.Transparent;
            btnKaydet.BorderColor = Color.FromArgb(42, 52, 68);
            btnKaydet.BorderRadius = 8;
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.CustomizableEdges = customizableEdges1;
            btnKaydet.DisabledState.BorderColor = Color.DarkGray;
            btnKaydet.DisabledState.CustomBorderColor = Color.DarkGray;
            btnKaydet.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnKaydet.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnKaydet.FillColor = Color.FromArgb(37, 99, 235);
            btnKaydet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.HoverState.FillColor = Color.FromArgb(41, 109, 255);
            btnKaydet.Location = new Point(24, 286);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnKaydet.Size = new Size(155, 42);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "KAYDET";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // txtYeniSifreTekrar
            // 
            txtYeniSifreTekrar.BackColor = Color.Transparent;
            txtYeniSifreTekrar.BorderColor = Color.FromArgb(42, 52, 68);
            txtYeniSifreTekrar.BorderRadius = 12;
            txtYeniSifreTekrar.CustomizableEdges = customizableEdges7;
            txtYeniSifreTekrar.DefaultText = "";
            txtYeniSifreTekrar.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtYeniSifreTekrar.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtYeniSifreTekrar.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtYeniSifreTekrar.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtYeniSifreTekrar.FillColor = Color.FromArgb(29, 37, 50);
            txtYeniSifreTekrar.FocusedState.BorderColor = Color.FromArgb(59, 130, 246);
            txtYeniSifreTekrar.FocusedState.PlaceholderForeColor = Color.FromArgb(138, 153, 174);
            txtYeniSifreTekrar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtYeniSifreTekrar.ForeColor = Color.FromArgb(226, 232, 240);
            txtYeniSifreTekrar.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtYeniSifreTekrar.HoverState.PlaceholderForeColor = Color.FromArgb(138, 153, 174);
            txtYeniSifreTekrar.IconLeft = Properties.Resources.ikon_kilit;
            txtYeniSifreTekrar.IconLeftOffset = new Point(5, 0);
            txtYeniSifreTekrar.IconLeftSize = new Size(28, 28);
            txtYeniSifreTekrar.Location = new Point(24, 174);
            txtYeniSifreTekrar.Margin = new Padding(4);
            txtYeniSifreTekrar.Name = "txtYeniSifreTekrar";
            txtYeniSifreTekrar.PlaceholderForeColor = Color.FromArgb(138, 153, 174);
            txtYeniSifreTekrar.PlaceholderText = "Yeni Şifre Tekrar";
            txtYeniSifreTekrar.SelectedText = "";
            txtYeniSifreTekrar.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtYeniSifreTekrar.Size = new Size(332, 42);
            txtYeniSifreTekrar.TabIndex = 2;
            txtYeniSifreTekrar.UseSystemPasswordChar = true;
            // 
            // btnIptal
            // 
            btnIptal.Animated = true;
            btnIptal.BackColor = Color.Transparent;
            btnIptal.BorderColor = Color.FromArgb(42, 52, 68);
            btnIptal.BorderRadius = 8;
            btnIptal.BorderThickness = 2;
            btnIptal.Cursor = Cursors.Hand;
            btnIptal.CustomizableEdges = customizableEdges3;
            btnIptal.DisabledState.BorderColor = Color.DarkGray;
            btnIptal.DisabledState.CustomBorderColor = Color.DarkGray;
            btnIptal.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnIptal.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnIptal.FillColor = Color.Transparent;
            btnIptal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnIptal.ForeColor = Color.FromArgb(148, 163, 184);
            btnIptal.HoverState.FillColor = Color.FromArgb(29, 37, 50);
            btnIptal.Location = new Point(201, 286);
            btnIptal.Name = "btnIptal";
            btnIptal.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnIptal.Size = new Size(155, 42);
            btnIptal.TabIndex = 5;
            btnIptal.Text = "İPTAL";
            // 
            // lblHata
            // 
            lblHata.BackColor = Color.Transparent;
            lblHata.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHata.ForeColor = Color.FromArgb(248, 113, 113);
            lblHata.Location = new Point(0, 220);
            lblHata.Name = "lblHata";
            lblHata.Size = new Size(380, 38);
            lblHata.TabIndex = 3;
            lblHata.Text = "Yeni şifre mevcut şifreyle aynı olamaz.";
            lblHata.TextAlign = ContentAlignment.MiddleCenter;
            lblHata.Visible = false;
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
            sfrGoster.Location = new Point(245, 256);
            sfrGoster.Name = "sfrGoster";
            sfrGoster.RightToLeft = RightToLeft.Yes;
            sfrGoster.Size = new Size(111, 24);
            sfrGoster.TabIndex = 3;
            sfrGoster.Text = "Şifre Göster";
            sfrGoster.TextAlign = ContentAlignment.MiddleCenter;
            sfrGoster.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            sfrGoster.UncheckedState.BorderRadius = 0;
            sfrGoster.UncheckedState.BorderThickness = 0;
            sfrGoster.UncheckedState.FillColor = Color.FromArgb(125, 137, 149);
            sfrGoster.UseVisualStyleBackColor = false;
            sfrGoster.CheckedChanged += sfrGoster_CheckedChanged;
            // 
            // pctGoz
            // 
            pctGoz.BackColor = Color.Transparent;
            pctGoz.BackgroundImageLayout = ImageLayout.Zoom;
            pctGoz.CustomizableEdges = customizableEdges11;
            pctGoz.FillColor = Color.Transparent;
            pctGoz.Image = Properties.Resources.kapali_goz;
            pctGoz.ImageRotate = 0F;
            pctGoz.Location = new Point(223, 256);
            pctGoz.Name = "pctGoz";
            pctGoz.ShadowDecoration.CustomizableEdges = customizableEdges12;
            pctGoz.Size = new Size(24, 24);
            pctGoz.SizeMode = PictureBoxSizeMode.StretchImage;
            pctGoz.TabIndex = 6;
            pctGoz.TabStop = false;
            // 
            // frmSifreDegistir
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 31, 42);
            CancelButton = btnIptal;
            ClientSize = new Size(380, 340);
            Controls.Add(txtMevcutSifre);
            Controls.Add(txtYeniSifreTekrar);
            Controls.Add(txtYeniSifre);
            Controls.Add(pctGoz);
            Controls.Add(sfrGoster);
            Controls.Add(btnIptal);
            Controls.Add(lblHata);
            Controls.Add(btnKaydet);
            Controls.Add(lblUstYazi);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmSifreDegistir";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "frmSifreDegistir";
            Shown += frmSifreDegistir_Shown;
            ((System.ComponentModel.ISupportInitialize)pctGoz).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna2BorderlessForm FormArac;
        private Label lblUstYazi;
        private Guna2TextBox txtMevcutSifre;
        private Guna2TextBox txtYeniSifre;
        private Guna2Button btnKaydet;
        private Guna2Button btnIptal;
        private Guna2TextBox txtYeniSifreTekrar;
        private Label lblHata;
        private Guna2CheckBox sfrGoster;
        private Guna2PictureBox pctGoz;
    }
}