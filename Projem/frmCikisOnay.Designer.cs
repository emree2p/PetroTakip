namespace Projem
{
    partial class frmCikisOnay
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCikisOnay));
            FormArac = new Guna2BorderlessForm(components);
            lblUstYazi = new Label();
            lblAltYazi = new Label();
            btnEvet = new Guna2Button();
            btnVazgec = new Guna2Button();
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
            lblUstYazi.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblUstYazi.ForeColor = Color.White;
            lblUstYazi.Location = new Point(24, 9);
            lblUstYazi.Name = "lblUstYazi";
            lblUstYazi.Size = new Size(316, 38);
            lblUstYazi.TabIndex = 0;
            lblUstYazi.Text = "Çıkış Yapılsın Mı?";
            lblUstYazi.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAltYazi
            // 
            lblAltYazi.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAltYazi.ForeColor = Color.FromArgb(148, 163, 184);
            lblAltYazi.Location = new Point(24, 56);
            lblAltYazi.Name = "lblAltYazi";
            lblAltYazi.Size = new Size(332, 62);
            lblAltYazi.TabIndex = 1;
            lblAltYazi.Text = "Oturumunuz kapatılacak ve giriş ekranına döneceksiniz.";
            lblAltYazi.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnEvet
            // 
            btnEvet.BorderRadius = 12;
            btnEvet.CustomizableEdges = customizableEdges1;
            btnEvet.DialogResult = DialogResult.Yes;
            btnEvet.DisabledState.BorderColor = Color.DarkGray;
            btnEvet.DisabledState.CustomBorderColor = Color.DarkGray;
            btnEvet.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnEvet.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnEvet.FillColor = Color.FromArgb(220, 38, 38);
            btnEvet.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnEvet.ForeColor = Color.White;
            btnEvet.HoverState.FillColor = Color.FromArgb(239, 68, 68);
            btnEvet.Location = new Point(24, 134);
            btnEvet.Name = "btnEvet";
            btnEvet.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnEvet.Size = new Size(212, 42);
            btnEvet.TabIndex = 2;
            btnEvet.Text = "ÇIKIŞ YAP";
            // 
            // btnVazgec
            // 
            btnVazgec.BorderColor = Color.FromArgb(42, 52, 68);
            btnVazgec.BorderRadius = 12;
            btnVazgec.BorderThickness = 1;
            btnVazgec.CustomizableEdges = customizableEdges3;
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.DisabledState.BorderColor = Color.DarkGray;
            btnVazgec.DisabledState.CustomBorderColor = Color.DarkGray;
            btnVazgec.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnVazgec.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnVazgec.FillColor = Color.Transparent;
            btnVazgec.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnVazgec.ForeColor = Color.White;
            btnVazgec.HoverState.FillColor = Color.Transparent;
            btnVazgec.Location = new Point(246, 134);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnVazgec.Size = new Size(110, 42);
            btnVazgec.TabIndex = 3;
            btnVazgec.Text = "VAZGEÇ";
            // 
            // frmCikisOnay
            // 
            AcceptButton = btnEvet;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 31, 42);
            CancelButton = btnVazgec;
            ClientSize = new Size(380, 200);
            Controls.Add(btnVazgec);
            Controls.Add(btnEvet);
            Controls.Add(lblAltYazi);
            Controls.Add(lblUstYazi);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmCikisOnay";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "frmCikisOnay";
            ResumeLayout(false);
        }

        #endregion

        private Guna2BorderlessForm FormArac;
        private Label lblAltYazi;
        private Label lblUstYazi;
        private Guna2Button btnVazgec;
        private Guna2Button btnEvet;
    }
}