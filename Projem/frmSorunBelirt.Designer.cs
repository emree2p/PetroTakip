namespace Projem
{
    partial class frmSorunBelirt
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            FormArac = new Guna2BorderlessForm(components);
            lblUstYazi = new Label();
            lblBelirtenYazi = new Label();
            cmbNerede = new Guna2ComboBox();
            lblPersonel = new Label();
            lblNeredeYazi = new Label();
            lblMesajYazi = new Label();
            txtMesaj = new Guna2TextBox();
            btnKaydet = new Guna2Button();
            btnIptal = new Guna2Button();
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
            lblUstYazi.Location = new Point(130, 20);
            lblUstYazi.Name = "lblUstYazi";
            lblUstYazi.Size = new Size(120, 25);
            lblUstYazi.TabIndex = 1;
            lblUstYazi.Text = "Sorun Belirt";
            lblUstYazi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBelirtenYazi
            // 
            lblBelirtenYazi.AutoSize = true;
            lblBelirtenYazi.Font = new Font("Segoe UI", 9.7F, FontStyle.Bold);
            lblBelirtenYazi.ForeColor = Color.FromArgb(138, 153, 174);
            lblBelirtenYazi.Location = new Point(24, 64);
            lblBelirtenYazi.Name = "lblBelirtenYazi";
            lblBelirtenYazi.Size = new Size(108, 17);
            lblBelirtenYazi.TabIndex = 2;
            lblBelirtenYazi.Text = "Sorunu Belirten:";
            lblBelirtenYazi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbNerede
            // 
            cmbNerede.BackColor = Color.Transparent;
            cmbNerede.BorderColor = Color.FromArgb(42, 52, 68);
            cmbNerede.BorderRadius = 12;
            cmbNerede.BorderThickness = 0;
            cmbNerede.CustomizableEdges = customizableEdges15;
            cmbNerede.DrawMode = DrawMode.OwnerDrawFixed;
            cmbNerede.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNerede.FillColor = Color.FromArgb(29, 37, 50);
            cmbNerede.FocusedColor = Color.FromArgb(94, 148, 255);
            cmbNerede.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            cmbNerede.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            cmbNerede.ForeColor = Color.FromArgb(226, 232, 240);
            cmbNerede.ItemHeight = 30;
            cmbNerede.Location = new Point(24, 144);
            cmbNerede.Name = "cmbNerede";
            cmbNerede.ShadowDecoration.CustomizableEdges = customizableEdges16;
            cmbNerede.Size = new Size(332, 36);
            cmbNerede.TabIndex = 3;
            // 
            // lblPersonel
            // 
            lblPersonel.AutoSize = true;
            lblPersonel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPersonel.ForeColor = Color.FromArgb(226, 232, 240);
            lblPersonel.Location = new Point(24, 84);
            lblPersonel.Name = "lblPersonel";
            lblPersonel.Size = new Size(84, 25);
            lblPersonel.TabIndex = 4;
            lblPersonel.Text = "Personel";
            lblPersonel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNeredeYazi
            // 
            lblNeredeYazi.AutoSize = true;
            lblNeredeYazi.Font = new Font("Segoe UI", 9.7F, FontStyle.Bold);
            lblNeredeYazi.ForeColor = Color.FromArgb(138, 153, 174);
            lblNeredeYazi.Location = new Point(24, 122);
            lblNeredeYazi.Name = "lblNeredeYazi";
            lblNeredeYazi.Size = new Size(96, 17);
            lblNeredeYazi.TabIndex = 5;
            lblNeredeYazi.Text = "Sorun Nerede:";
            lblNeredeYazi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMesajYazi
            // 
            lblMesajYazi.AutoSize = true;
            lblMesajYazi.Font = new Font("Segoe UI", 9.7F, FontStyle.Bold);
            lblMesajYazi.ForeColor = Color.FromArgb(138, 153, 174);
            lblMesajYazi.Location = new Point(24, 198);
            lblMesajYazi.Name = "lblMesajYazi";
            lblMesajYazi.Size = new Size(92, 17);
            lblMesajYazi.TabIndex = 6;
            lblMesajYazi.Text = "Sorun Mesajı:";
            lblMesajYazi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtMesaj
            // 
            txtMesaj.BorderColor = Color.FromArgb(42, 52, 68);
            txtMesaj.CustomizableEdges = customizableEdges13;
            txtMesaj.DefaultText = "";
            txtMesaj.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtMesaj.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtMesaj.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtMesaj.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtMesaj.FillColor = Color.FromArgb(29, 37, 50);
            txtMesaj.FocusedState.BorderColor = Color.FromArgb(59, 130, 246);
            txtMesaj.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            txtMesaj.ForeColor = Color.FromArgb(226, 232, 240);
            txtMesaj.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtMesaj.Location = new Point(24, 220);
            txtMesaj.Margin = new Padding(4, 4, 4, 4);
            txtMesaj.MaxLength = 200;
            txtMesaj.Multiline = true;
            txtMesaj.Name = "txtMesaj";
            txtMesaj.PlaceholderForeColor = Color.FromArgb(138, 153, 174);
            txtMesaj.PlaceholderText = "Sorunu Kısaca Yazınız.";
            txtMesaj.SelectedText = "";
            txtMesaj.ShadowDecoration.CustomizableEdges = customizableEdges14;
            txtMesaj.Size = new Size(332, 100);
            txtMesaj.TabIndex = 7;
            // 
            // btnKaydet
            // 
            btnKaydet.Animated = true;
            btnKaydet.BorderRadius = 8;
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.CustomizableEdges = customizableEdges11;
            btnKaydet.DisabledState.BorderColor = Color.DarkGray;
            btnKaydet.DisabledState.CustomBorderColor = Color.DarkGray;
            btnKaydet.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnKaydet.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnKaydet.FillColor = Color.FromArgb(37, 99, 235);
            btnKaydet.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(24, 346);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.ShadowDecoration.CustomizableEdges = customizableEdges12;
            btnKaydet.Size = new Size(155, 42);
            btnKaydet.TabIndex = 8;
            btnKaydet.Text = "KAYDET";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnIptal
            // 
            btnIptal.Animated = true;
            btnIptal.BackColor = Color.Transparent;
            btnIptal.BorderColor = Color.FromArgb(42, 52, 68);
            btnIptal.BorderRadius = 8;
            btnIptal.BorderThickness = 2;
            btnIptal.Cursor = Cursors.Hand;
            btnIptal.CustomizableEdges = customizableEdges9;
            btnIptal.DisabledState.BorderColor = Color.DarkGray;
            btnIptal.DisabledState.CustomBorderColor = Color.DarkGray;
            btnIptal.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnIptal.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnIptal.FillColor = Color.Transparent;
            btnIptal.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnIptal.ForeColor = Color.FromArgb(148, 163, 184);
            btnIptal.HoverState.FillColor = Color.FromArgb(29, 37, 50);
            btnIptal.Location = new Point(201, 346);
            btnIptal.Name = "btnIptal";
            btnIptal.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnIptal.Size = new Size(155, 42);
            btnIptal.TabIndex = 9;
            btnIptal.Text = "İPTAL";
            btnIptal.Click += btnIptal_Click;
            // 
            // frmSorunBelirt
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 31, 42);
            CancelButton = btnIptal;
            ClientSize = new Size(380, 410);
            Controls.Add(btnIptal);
            Controls.Add(btnKaydet);
            Controls.Add(txtMesaj);
            Controls.Add(lblMesajYazi);
            Controls.Add(lblNeredeYazi);
            Controls.Add(lblPersonel);
            Controls.Add(cmbNerede);
            Controls.Add(lblBelirtenYazi);
            Controls.Add(lblUstYazi);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmSorunBelirt";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sorun Belirt";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna2BorderlessForm FormArac;
        private Label lblBelirtenYazi;
        private Label lblUstYazi;
        private Guna2ComboBox cmbNerede;
        private Label lblMesajYazi;
        private Label lblNeredeYazi;
        private Label lblPersonel;
        private Guna2TextBox txtMesaj;
        private Guna2Button btnIptal;
        private Guna2Button btnKaydet;
    }
}