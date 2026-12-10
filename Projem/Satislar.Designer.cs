namespace Projem
{
    partial class Satislar
    {
        /// <summary> 
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Bileşen Tasarımcısı üretimi kod

        /// <summary> 
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            panel1 = new Panel();
            lblCiro = new Label();
            panel2 = new Panel();
            lblLitre = new Label();
            panel3 = new Panel();
            lblOrtalama = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            baslikAlt = new Guna2HtmlLabel();
            baslik = new Guna2HtmlLabel();
            dgvSatis = new Guna2DataGridView();
            pnlData = new Guna2Panel();
            dgvScroll = new Guna2VScrollBar();
            txtPlakaAra = new Guna2TextBox();
            cmbYakitBox = new Guna2ComboBox();
            colTarih = new DataGridViewTextBoxColumn();
            colPompa = new DataGridViewTextBoxColumn();
            colYakit = new DataGridViewTextBoxColumn();
            colPompaci = new DataGridViewTextBoxColumn();
            colPlaka = new DataGridViewTextBoxColumn();
            colLitre = new DataGridViewTextBoxColumn();
            colBirimFiyat = new DataGridViewTextBoxColumn();
            colTutar = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSatis).BeginInit();
            pnlData.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.BackgroundImage = Properties.Resources.kart_satis_ciro;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(lblCiro);
            panel1.Location = new Point(24, 88);
            panel1.Margin = new Padding(20, 3, 3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(331, 100);
            panel1.TabIndex = 0;
            // 
            // lblCiro
            // 
            lblCiro.AutoSize = true;
            lblCiro.Cursor = Cursors.No;
            lblCiro.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblCiro.ForeColor = Color.FromArgb(249, 189, 36);
            lblCiro.Location = new Point(78, 41);
            lblCiro.Name = "lblCiro";
            lblCiro.Size = new Size(33, 37);
            lblCiro.TabIndex = 0;
            lblCiro.Text = "₺";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.BackgroundImage = Properties.Resources.kart_satis_litre;
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Controls.Add(lblLitre);
            panel2.Location = new Point(371, 88);
            panel2.Margin = new Padding(10, 3, 3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(331, 100);
            panel2.TabIndex = 1;
            // 
            // lblLitre
            // 
            lblLitre.AutoSize = true;
            lblLitre.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblLitre.ForeColor = Color.FromArgb(93, 160, 243);
            lblLitre.Location = new Point(78, 41);
            lblLitre.Name = "lblLitre";
            lblLitre.Size = new Size(31, 37);
            lblLitre.TabIndex = 1;
            lblLitre.Text = "L";
            // 
            // panel3
            // 
            panel3.BackColor = Color.Transparent;
            panel3.BackgroundImage = Properties.Resources.kart_satis_ortalama;
            panel3.BackgroundImageLayout = ImageLayout.Stretch;
            panel3.Controls.Add(lblOrtalama);
            panel3.Location = new Point(718, 88);
            panel3.Margin = new Padding(10, 3, 3, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(331, 100);
            panel3.TabIndex = 2;
            // 
            // lblOrtalama
            // 
            lblOrtalama.AutoSize = true;
            lblOrtalama.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblOrtalama.ForeColor = Color.FromArgb(73, 220, 127);
            lblOrtalama.Location = new Point(78, 41);
            lblOrtalama.Name = "lblOrtalama";
            lblOrtalama.Size = new Size(33, 37);
            lblOrtalama.TabIndex = 1;
            lblOrtalama.Text = "₺";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 3000;
            timer1.Tick += timer1_Tick;
            // 
            // baslikAlt
            // 
            baslikAlt.BackColor = Color.Transparent;
            baslikAlt.Enabled = false;
            baslikAlt.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            baslikAlt.ForeColor = Color.FromArgb(148, 163, 184);
            baslikAlt.Location = new Point(24, 52);
            baslikAlt.Name = "baslikAlt";
            baslikAlt.Size = new Size(267, 19);
            baslikAlt.TabIndex = 35;
            baslikAlt.Text = "Pompa Satışlarını Görüntüleme ve Takip Etme";
            // 
            // baslik
            // 
            baslik.BackColor = Color.Transparent;
            baslik.Enabled = false;
            baslik.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            baslik.ForeColor = Color.White;
            baslik.Location = new Point(24, 14);
            baslik.Name = "baslik";
            baslik.Size = new Size(86, 34);
            baslik.TabIndex = 34;
            baslik.Text = "Satışlar";
            // 
            // dgvSatis
            // 
            dgvSatis.AllowUserToAddRows = false;
            dgvSatis.AllowUserToDeleteRows = false;
            dgvSatis.AllowUserToResizeColumns = false;
            dgvSatis.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(29, 37, 50);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(226, 232, 240);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dgvSatis.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvSatis.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSatis.BackgroundColor = Color.FromArgb(24, 31, 42);
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(148, 163, 184);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(148, 163, 184);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvSatis.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvSatis.ColumnHeadersHeight = 42;
            dgvSatis.Columns.AddRange(new DataGridViewColumn[] { colTarih, colPompa, colYakit, colPompaci, colPlaka, colLitre, colBirimFiyat, colTutar });
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.BackColor = Color.FromArgb(24, 31, 42);
            dataGridViewCellStyle11.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle11.ForeColor = Color.FromArgb(226, 232, 240);
            dataGridViewCellStyle11.Padding = new Padding(12, 0, 12, 0);
            dataGridViewCellStyle11.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle11.SelectionForeColor = Color.White;
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.False;
            dgvSatis.DefaultCellStyle = dataGridViewCellStyle11;
            dgvSatis.GridColor = Color.FromArgb(42, 52, 68);
            dgvSatis.Location = new Point(11, 11);
            dgvSatis.MultiSelect = false;
            dgvSatis.Name = "dgvSatis";
            dgvSatis.ReadOnly = true;
            dgvSatis.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = Color.FromArgb(24, 31, 42);
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle12.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(24, 31, 42);
            dataGridViewCellStyle12.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.True;
            dgvSatis.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            dgvSatis.RowHeadersVisible = false;
            dgvSatis.RowTemplate.Height = 40;
            dgvSatis.ScrollBars = ScrollBars.Vertical;
            dgvSatis.Size = new Size(1003, 503);
            dgvSatis.TabIndex = 36;
            dgvSatis.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(29, 37, 50);
            dgvSatis.ThemeStyle.AlternatingRowsStyle.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dgvSatis.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.FromArgb(226, 232, 240);
            dgvSatis.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dgvSatis.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.White;
            dgvSatis.ThemeStyle.BackColor = Color.FromArgb(24, 31, 42);
            dgvSatis.ThemeStyle.GridColor = Color.FromArgb(42, 52, 68);
            dgvSatis.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvSatis.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dgvSatis.ThemeStyle.HeaderStyle.ForeColor = Color.FromArgb(148, 163, 184);
            dgvSatis.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSatis.ThemeStyle.HeaderStyle.Height = 42;
            dgvSatis.ThemeStyle.ReadOnly = true;
            dgvSatis.ThemeStyle.RowsStyle.BackColor = Color.FromArgb(24, 31, 42);
            dgvSatis.ThemeStyle.RowsStyle.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dgvSatis.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(226, 232, 240);
            dgvSatis.ThemeStyle.RowsStyle.Height = 40;
            dgvSatis.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dgvSatis.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            dgvSatis.DataBindingComplete += dgvSatis_DataBindingComplete;
            // 
            // pnlData
            // 
            pnlData.BackColor = Color.Transparent;
            pnlData.BorderColor = Color.FromArgb(42, 52, 68);
            pnlData.BorderRadius = 12;
            pnlData.BorderThickness = 1;
            pnlData.Controls.Add(dgvScroll);
            pnlData.Controls.Add(dgvSatis);
            pnlData.CustomizableEdges = customizableEdges1;
            pnlData.FillColor = Color.FromArgb(24, 31, 42);
            pnlData.Location = new Point(24, 272);
            pnlData.Name = "pnlData";
            pnlData.Padding = new Padding(8);
            pnlData.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pnlData.Size = new Size(1025, 536);
            pnlData.TabIndex = 37;
            // 
            // dgvScroll
            // 
            dgvScroll.BindingContainer = dgvSatis;
            dgvScroll.BorderRadius = 5;
            dgvScroll.FillColor = Color.Transparent;
            dgvScroll.HoverState.FillColor = Color.FromArgb(24, 31, 42);
            dgvScroll.HoverState.ThumbColor = SystemColors.WindowFrame;
            dgvScroll.InUpdate = false;
            dgvScroll.LargeChange = 10;
            dgvScroll.Location = new Point(996, 11);
            dgvScroll.Minimum = 1;
            dgvScroll.Name = "dgvScroll";
            dgvScroll.ScrollbarSize = 18;
            dgvScroll.Size = new Size(18, 514);
            dgvScroll.TabIndex = 37;
            dgvScroll.ThumbColor = SystemColors.WindowFrame;
            dgvScroll.Value = 1;
            // 
            // txtPlakaAra
            // 
            txtPlakaAra.BorderColor = Color.FromArgb(42, 52, 68);
            txtPlakaAra.BorderRadius = 8;
            txtPlakaAra.CustomizableEdges = customizableEdges3;
            txtPlakaAra.DefaultText = "";
            txtPlakaAra.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtPlakaAra.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtPlakaAra.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtPlakaAra.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtPlakaAra.FillColor = Color.FromArgb(24, 31, 42);
            txtPlakaAra.FocusedState.BorderColor = Color.FromArgb(59, 130, 246);
            txtPlakaAra.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtPlakaAra.ForeColor = Color.White;
            txtPlakaAra.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtPlakaAra.IconLeft = Properties.Resources.arama;
            txtPlakaAra.IconLeftOffset = new Point(3, 0);
            txtPlakaAra.Location = new Point(24, 212);
            txtPlakaAra.Name = "txtPlakaAra";
            txtPlakaAra.PlaceholderForeColor = Color.FromArgb(148, 163, 184);
            txtPlakaAra.PlaceholderText = "Plaka arama.";
            txtPlakaAra.SelectedText = "";
            txtPlakaAra.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtPlakaAra.Size = new Size(200, 36);
            txtPlakaAra.TabIndex = 38;
            txtPlakaAra.TextChanged += txtPlakaAra_TextChanged;
            // 
            // cmbYakitBox
            // 
            cmbYakitBox.BackColor = Color.Transparent;
            cmbYakitBox.BorderColor = Color.FromArgb(42, 52, 68);
            cmbYakitBox.BorderRadius = 8;
            cmbYakitBox.CustomizableEdges = customizableEdges5;
            cmbYakitBox.DrawMode = DrawMode.OwnerDrawFixed;
            cmbYakitBox.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYakitBox.FillColor = Color.FromArgb(24, 31, 42);
            cmbYakitBox.FocusedColor = Color.FromArgb(59, 130, 246);
            cmbYakitBox.FocusedState.BorderColor = Color.FromArgb(59, 130, 246);
            cmbYakitBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            cmbYakitBox.ForeColor = Color.FromArgb(226, 232, 240);
            cmbYakitBox.HoverState.BorderColor = Color.FromArgb(59, 130, 246);
            cmbYakitBox.ItemHeight = 30;
            cmbYakitBox.Items.AddRange(new object[] { "Tüm Yakıtlar", "Motorin", "Benzin 95", "LPG" });
            cmbYakitBox.Location = new Point(240, 212);
            cmbYakitBox.Name = "cmbYakitBox";
            cmbYakitBox.ShadowDecoration.CustomizableEdges = customizableEdges6;
            cmbYakitBox.Size = new Size(145, 36);
            cmbYakitBox.StartIndex = 0;
            cmbYakitBox.TabIndex = 39;
            cmbYakitBox.TextOffset = new Point(10, 0);
            // 
            // colTarih
            // 
            colTarih.DataPropertyName = "Tarih";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "g";
            dataGridViewCellStyle3.NullValue = null;
            colTarih.DefaultCellStyle = dataGridViewCellStyle3;
            colTarih.FillWeight = 110F;
            colTarih.HeaderText = "Tarih";
            colTarih.Name = "colTarih";
            colTarih.ReadOnly = true;
            // 
            // colPompa
            // 
            colPompa.DataPropertyName = "Pompa";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colPompa.DefaultCellStyle = dataGridViewCellStyle4;
            colPompa.FillWeight = 70F;
            colPompa.HeaderText = "Pompa";
            colPompa.Name = "colPompa";
            colPompa.ReadOnly = true;
            // 
            // colYakit
            // 
            colYakit.DataPropertyName = "Yakıt";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colYakit.DefaultCellStyle = dataGridViewCellStyle5;
            colYakit.FillWeight = 80F;
            colYakit.HeaderText = "Yakıt";
            colYakit.Name = "colYakit";
            colYakit.ReadOnly = true;
            // 
            // colPompaci
            // 
            colPompaci.DataPropertyName = "Pompacı";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colPompaci.DefaultCellStyle = dataGridViewCellStyle6;
            colPompaci.FillWeight = 120F;
            colPompaci.HeaderText = "Pompacı";
            colPompaci.Name = "colPompaci";
            colPompaci.ReadOnly = true;
            // 
            // colPlaka
            // 
            colPlaka.DataPropertyName = "Plaka";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colPlaka.DefaultCellStyle = dataGridViewCellStyle7;
            colPlaka.FillWeight = 90F;
            colPlaka.HeaderText = "Plaka";
            colPlaka.Name = "colPlaka";
            colPlaka.ReadOnly = true;
            // 
            // colLitre
            // 
            colLitre.DataPropertyName = "Litre";
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle8.Format = "N2";
            dataGridViewCellStyle8.NullValue = null;
            colLitre.DefaultCellStyle = dataGridViewCellStyle8;
            colLitre.FillWeight = 70F;
            colLitre.HeaderText = "Litre";
            colLitre.Name = "colLitre";
            colLitre.ReadOnly = true;
            // 
            // colBirimFiyat
            // 
            colBirimFiyat.DataPropertyName = "BirimFiyat";
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle9.Format = "N2";
            dataGridViewCellStyle9.NullValue = null;
            colBirimFiyat.DefaultCellStyle = dataGridViewCellStyle9;
            colBirimFiyat.FillWeight = 90F;
            colBirimFiyat.HeaderText = "Birim Fiyat";
            colBirimFiyat.Name = "colBirimFiyat";
            colBirimFiyat.ReadOnly = true;
            // 
            // colTutar
            // 
            colTutar.DataPropertyName = "Tutar";
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle10.Format = "N2";
            dataGridViewCellStyle10.NullValue = null;
            colTutar.DefaultCellStyle = dataGridViewCellStyle10;
            colTutar.FillWeight = 90F;
            colTutar.HeaderText = "Tutar";
            colTutar.Name = "colTutar";
            colTutar.ReadOnly = true;
            // 
            // Satislar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 20, 28);
            Controls.Add(cmbYakitBox);
            Controls.Add(txtPlakaAra);
            Controls.Add(pnlData);
            Controls.Add(baslikAlt);
            Controls.Add(baslik);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Satislar";
            Size = new Size(1073, 832);
            Load += Satislar_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSatis).EndInit();
            pnlData.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Label lblLitre;
        private Label lblOrtalama;
        private System.Windows.Forms.Timer timer1;
        private Label lblCiro;
        private Guna.UI2.WinForms.Guna2HtmlLabel baslikAlt;
        private Guna.UI2.WinForms.Guna2HtmlLabel baslik;
        private Guna.UI2.WinForms.Guna2DataGridView dgvSatis;
        private Guna.UI2.WinForms.Guna2Panel pnlData;
        private Guna.UI2.WinForms.Guna2TextBox txtPlakaAra;
        private Guna.UI2.WinForms.Guna2ComboBox cmbYakitBox;
        private Guna.UI2.WinForms.Guna2VScrollBar dgvScroll;
        private DataGridViewTextBoxColumn colTarih;
        private DataGridViewTextBoxColumn colPompa;
        private DataGridViewTextBoxColumn colYakit;
        private DataGridViewTextBoxColumn colPompaci;
        private DataGridViewTextBoxColumn colPlaka;
        private DataGridViewTextBoxColumn colLitre;
        private DataGridViewTextBoxColumn colBirimFiyat;
        private DataGridViewTextBoxColumn colTutar;
    }
}
