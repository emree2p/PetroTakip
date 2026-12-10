namespace Projem
{
    partial class Kasa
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            pnlGiren = new Panel();
            lblGiren = new Label();
            pnlCikan = new Panel();
            lblCikan = new Label();
            pnlKarZarar = new Panel();
            lblKarZarar = new Label();
            pnlAy = new Panel();
            lblAy = new Label();
            pnlCiro1 = new Panel();
            lblCiro1 = new Label();
            pnlLitre2 = new Panel();
            lblLitre1 = new Label();
            pnlOrtalama = new Panel();
            lblOrtalama1 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            pnlData = new Guna2Panel();
            dgvScroll = new Guna2VScrollBar();
            dgvKasa = new Guna2DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            colIslem1 = new DataGridViewTextBoxColumn();
            colGelir1 = new DataGridViewTextBoxColumn();
            colGider1 = new DataGridViewTextBoxColumn();
            colLitre1 = new DataGridViewTextBoxColumn();
            baslikAlt = new Guna2HtmlLabel();
            baslik = new Guna2HtmlLabel();
            pnlGiren.SuspendLayout();
            pnlCikan.SuspendLayout();
            pnlKarZarar.SuspendLayout();
            pnlAy.SuspendLayout();
            pnlCiro1.SuspendLayout();
            pnlLitre2.SuspendLayout();
            pnlOrtalama.SuspendLayout();
            pnlData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKasa).BeginInit();
            SuspendLayout();
            // 
            // pnlGiren
            // 
            pnlGiren.BackColor = Color.Transparent;
            pnlGiren.BackgroundImage = Properties.Resources.kart_kasa_giren;
            pnlGiren.Controls.Add(lblGiren);
            pnlGiren.Location = new Point(24, 88);
            pnlGiren.Margin = new Padding(8, 3, 3, 3);
            pnlGiren.Name = "pnlGiren";
            pnlGiren.Size = new Size(244, 100);
            pnlGiren.TabIndex = 0;
            // 
            // lblGiren
            // 
            lblGiren.AutoSize = true;
            lblGiren.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblGiren.ForeColor = Color.FromArgb(82, 247, 141);
            lblGiren.Location = new Point(64, 44);
            lblGiren.Name = "lblGiren";
            lblGiren.Size = new Size(28, 32);
            lblGiren.TabIndex = 1;
            lblGiren.Text = "₺";
            // 
            // pnlCikan
            // 
            pnlCikan.BackColor = Color.Transparent;
            pnlCikan.BackgroundImage = Properties.Resources.kart_kasa_cikan;
            pnlCikan.BackgroundImageLayout = ImageLayout.Stretch;
            pnlCikan.Controls.Add(lblCikan);
            pnlCikan.Location = new Point(284, 88);
            pnlCikan.Margin = new Padding(8, 3, 3, 3);
            pnlCikan.Name = "pnlCikan";
            pnlCikan.Size = new Size(244, 100);
            pnlCikan.TabIndex = 1;
            // 
            // lblCikan
            // 
            lblCikan.AutoSize = true;
            lblCikan.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblCikan.ForeColor = Color.FromArgb(106, 182, 255);
            lblCikan.Location = new Point(64, 44);
            lblCikan.Name = "lblCikan";
            lblCikan.Size = new Size(28, 32);
            lblCikan.TabIndex = 2;
            lblCikan.Text = "₺";
            // 
            // pnlKarZarar
            // 
            pnlKarZarar.BackColor = Color.Transparent;
            pnlKarZarar.BackgroundImage = Properties.Resources.kart_kasa_zarar;
            pnlKarZarar.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKarZarar.Controls.Add(lblKarZarar);
            pnlKarZarar.Location = new Point(544, 88);
            pnlKarZarar.Margin = new Padding(8, 3, 3, 3);
            pnlKarZarar.Name = "pnlKarZarar";
            pnlKarZarar.Size = new Size(244, 100);
            pnlKarZarar.TabIndex = 2;
            // 
            // lblKarZarar
            // 
            lblKarZarar.AutoSize = true;
            lblKarZarar.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKarZarar.ForeColor = Color.FromArgb(255, 119, 119);
            lblKarZarar.Location = new Point(64, 44);
            lblKarZarar.Name = "lblKarZarar";
            lblKarZarar.Size = new Size(28, 32);
            lblKarZarar.TabIndex = 2;
            lblKarZarar.Text = "₺";
            // 
            // pnlAy
            // 
            pnlAy.BackColor = Color.Transparent;
            pnlAy.BackgroundImage = Properties.Resources.kart_kasa_ay;
            pnlAy.BackgroundImageLayout = ImageLayout.Stretch;
            pnlAy.Controls.Add(lblAy);
            pnlAy.Location = new Point(805, 88);
            pnlAy.Margin = new Padding(8, 3, 3, 3);
            pnlAy.Name = "pnlAy";
            pnlAy.Size = new Size(244, 100);
            pnlAy.TabIndex = 3;
            // 
            // lblAy
            // 
            lblAy.AutoSize = true;
            lblAy.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblAy.ForeColor = Color.FromArgb(255, 194, 36);
            lblAy.Location = new Point(64, 44);
            lblAy.Name = "lblAy";
            lblAy.Size = new Size(28, 32);
            lblAy.TabIndex = 2;
            lblAy.Text = "₺";
            // 
            // pnlCiro1
            // 
            pnlCiro1.BackColor = Color.Transparent;
            pnlCiro1.BackgroundImage = Properties.Resources.kart_satis_ciro;
            pnlCiro1.BackgroundImageLayout = ImageLayout.Stretch;
            pnlCiro1.Controls.Add(lblCiro1);
            pnlCiro1.Location = new Point(24, 204);
            pnlCiro1.Margin = new Padding(22, 3, 3, 3);
            pnlCiro1.Name = "pnlCiro1";
            pnlCiro1.Size = new Size(331, 100);
            pnlCiro1.TabIndex = 0;
            // 
            // lblCiro1
            // 
            lblCiro1.AutoSize = true;
            lblCiro1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblCiro1.ForeColor = Color.FromArgb(249, 189, 36);
            lblCiro1.Location = new Point(78, 44);
            lblCiro1.Name = "lblCiro1";
            lblCiro1.Size = new Size(28, 32);
            lblCiro1.TabIndex = 0;
            lblCiro1.Text = "₺";
            // 
            // pnlLitre2
            // 
            pnlLitre2.BackColor = Color.Transparent;
            pnlLitre2.BackgroundImage = Properties.Resources.kart_satis_litre;
            pnlLitre2.BackgroundImageLayout = ImageLayout.Stretch;
            pnlLitre2.Controls.Add(lblLitre1);
            pnlLitre2.Location = new Point(371, 204);
            pnlLitre2.Margin = new Padding(10, 3, 3, 3);
            pnlLitre2.Name = "pnlLitre2";
            pnlLitre2.Size = new Size(331, 100);
            pnlLitre2.TabIndex = 1;
            // 
            // lblLitre1
            // 
            lblLitre1.AutoSize = true;
            lblLitre1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblLitre1.ForeColor = Color.FromArgb(93, 160, 243);
            lblLitre1.Location = new Point(78, 44);
            lblLitre1.Name = "lblLitre1";
            lblLitre1.Size = new Size(28, 32);
            lblLitre1.TabIndex = 2;
            lblLitre1.Text = "₺";
            // 
            // pnlOrtalama
            // 
            pnlOrtalama.BackColor = Color.Transparent;
            pnlOrtalama.BackgroundImage = Properties.Resources.kart_satis_ortalama;
            pnlOrtalama.BackgroundImageLayout = ImageLayout.Stretch;
            pnlOrtalama.Controls.Add(lblOrtalama1);
            pnlOrtalama.Location = new Point(718, 204);
            pnlOrtalama.Margin = new Padding(10, 3, 3, 3);
            pnlOrtalama.Name = "pnlOrtalama";
            pnlOrtalama.Size = new Size(331, 100);
            pnlOrtalama.TabIndex = 2;
            // 
            // lblOrtalama1
            // 
            lblOrtalama1.AutoSize = true;
            lblOrtalama1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblOrtalama1.ForeColor = Color.FromArgb(73, 220, 127);
            lblOrtalama1.Location = new Point(78, 44);
            lblOrtalama1.Name = "lblOrtalama1";
            lblOrtalama1.Size = new Size(28, 32);
            lblOrtalama1.TabIndex = 2;
            lblOrtalama1.Text = "₺";
            lblOrtalama1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 15000;
            timer1.Tick += timer1_Tick;
            // 
            // pnlData
            // 
            pnlData.BackColor = Color.Transparent;
            pnlData.BorderColor = Color.FromArgb(42, 52, 68);
            pnlData.BorderRadius = 12;
            pnlData.BorderThickness = 1;
            pnlData.Controls.Add(dgvScroll);
            pnlData.Controls.Add(dgvKasa);
            pnlData.CustomizableEdges = customizableEdges1;
            pnlData.FillColor = Color.FromArgb(24, 31, 42);
            pnlData.Location = new Point(24, 320);
            pnlData.Name = "pnlData";
            pnlData.Padding = new Padding(8);
            pnlData.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pnlData.Size = new Size(1025, 488);
            pnlData.TabIndex = 38;
            // 
            // dgvScroll
            // 
            dgvScroll.BindingContainer = dgvKasa;
            dgvScroll.BorderRadius = 5;
            dgvScroll.FillColor = Color.Transparent;
            dgvScroll.HoverState.FillColor = Color.FromArgb(24, 31, 42);
            dgvScroll.HoverState.ThumbColor = SystemColors.WindowFrame;
            dgvScroll.InUpdate = false;
            dgvScroll.LargeChange = 10;
            dgvScroll.Location = new Point(994, 11);
            dgvScroll.Minimum = 1;
            dgvScroll.Name = "dgvScroll";
            dgvScroll.ScrollbarSize = 18;
            dgvScroll.Size = new Size(18, 466);
            dgvScroll.TabIndex = 37;
            dgvScroll.ThumbColor = SystemColors.WindowFrame;
            dgvScroll.Value = 1;
            // 
            // dgvKasa
            // 
            dgvKasa.AllowUserToAddRows = false;
            dgvKasa.AllowUserToDeleteRows = false;
            dgvKasa.AllowUserToResizeColumns = false;
            dgvKasa.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(29, 37, 50);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(226, 232, 240);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dgvKasa.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvKasa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKasa.BackgroundColor = Color.FromArgb(24, 31, 42);
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(148, 163, 184);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(148, 163, 184);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvKasa.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvKasa.ColumnHeadersHeight = 42;
            dgvKasa.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, colIslem1, colGelir1, colGider1, colLitre1 });
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(24, 31, 42);
            dataGridViewCellStyle8.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(226, 232, 240);
            dataGridViewCellStyle8.Padding = new Padding(12, 0, 12, 0);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle8.SelectionForeColor = Color.White;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvKasa.DefaultCellStyle = dataGridViewCellStyle8;
            dgvKasa.GridColor = Color.FromArgb(42, 52, 68);
            dgvKasa.Location = new Point(11, 11);
            dgvKasa.MultiSelect = false;
            dgvKasa.Name = "dgvKasa";
            dgvKasa.ReadOnly = true;
            dgvKasa.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(24, 31, 42);
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(24, 31, 42);
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            dgvKasa.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dgvKasa.RowHeadersVisible = false;
            dgvKasa.RowTemplate.Height = 40;
            dgvKasa.ScrollBars = ScrollBars.Vertical;
            dgvKasa.Size = new Size(1001, 466);
            dgvKasa.TabIndex = 36;
            dgvKasa.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(29, 37, 50);
            dgvKasa.ThemeStyle.AlternatingRowsStyle.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dgvKasa.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.FromArgb(226, 232, 240);
            dgvKasa.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dgvKasa.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.White;
            dgvKasa.ThemeStyle.BackColor = Color.FromArgb(24, 31, 42);
            dgvKasa.ThemeStyle.GridColor = Color.FromArgb(42, 52, 68);
            dgvKasa.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvKasa.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dgvKasa.ThemeStyle.HeaderStyle.ForeColor = Color.FromArgb(148, 163, 184);
            dgvKasa.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKasa.ThemeStyle.HeaderStyle.Height = 42;
            dgvKasa.ThemeStyle.ReadOnly = true;
            dgvKasa.ThemeStyle.RowsStyle.BackColor = Color.FromArgb(24, 31, 42);
            dgvKasa.ThemeStyle.RowsStyle.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dgvKasa.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(226, 232, 240);
            dgvKasa.ThemeStyle.RowsStyle.Height = 40;
            dgvKasa.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dgvKasa.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            dgvKasa.DataBindingComplete += dgvKasa_DataBindingComplete;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.DataPropertyName = "Tarih";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "g";
            dataGridViewCellStyle3.NullValue = null;
            dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewTextBoxColumn1.HeaderText = "Tarih";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // colIslem1
            // 
            colIslem1.DataPropertyName = "Islem";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colIslem1.DefaultCellStyle = dataGridViewCellStyle4;
            colIslem1.FillWeight = 140F;
            colIslem1.HeaderText = "İşlem";
            colIslem1.Name = "colIslem1";
            colIslem1.ReadOnly = true;
            // 
            // colGelir1
            // 
            colGelir1.DataPropertyName = "Gelir";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Format = "N2";
            dataGridViewCellStyle5.NullValue = null;
            colGelir1.DefaultCellStyle = dataGridViewCellStyle5;
            colGelir1.FillWeight = 90F;
            colGelir1.HeaderText = "Gelir";
            colGelir1.Name = "colGelir1";
            colGelir1.ReadOnly = true;
            // 
            // colGider1
            // 
            colGider1.DataPropertyName = "Gider";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Format = "N2";
            dataGridViewCellStyle6.NullValue = null;
            colGider1.DefaultCellStyle = dataGridViewCellStyle6;
            colGider1.FillWeight = 90F;
            colGider1.HeaderText = "Gider";
            colGider1.Name = "colGider1";
            colGider1.ReadOnly = true;
            // 
            // colLitre1
            // 
            colLitre1.DataPropertyName = "Litre";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.Format = "N2";
            dataGridViewCellStyle7.NullValue = null;
            colLitre1.DefaultCellStyle = dataGridViewCellStyle7;
            colLitre1.FillWeight = 80F;
            colLitre1.HeaderText = "Litre";
            colLitre1.Name = "colLitre1";
            colLitre1.ReadOnly = true;
            // 
            // baslikAlt
            // 
            baslikAlt.BackColor = Color.Transparent;
            baslikAlt.Enabled = false;
            baslikAlt.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            baslikAlt.ForeColor = Color.FromArgb(148, 163, 184);
            baslikAlt.Location = new Point(24, 52);
            baslikAlt.Name = "baslikAlt";
            baslikAlt.Size = new Size(275, 19);
            baslikAlt.TabIndex = 40;
            baslikAlt.Text = "Gelir, Gider ve Günlük Satış Özetini Takip Etme.";
            // 
            // baslik
            // 
            baslik.BackColor = Color.Transparent;
            baslik.Enabled = false;
            baslik.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            baslik.ForeColor = Color.White;
            baslik.Location = new Point(24, 14);
            baslik.Name = "baslik";
            baslik.Size = new Size(56, 34);
            baslik.TabIndex = 39;
            baslik.Text = "Kasa";
            // 
            // Kasa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 20, 28);
            BackgroundImageLayout = ImageLayout.Stretch;
            Controls.Add(baslikAlt);
            Controls.Add(baslik);
            Controls.Add(pnlAy);
            Controls.Add(pnlKarZarar);
            Controls.Add(pnlCikan);
            Controls.Add(pnlGiren);
            Controls.Add(pnlOrtalama);
            Controls.Add(pnlData);
            Controls.Add(pnlLitre2);
            Controls.Add(pnlCiro1);
            Name = "Kasa";
            Size = new Size(1073, 832);
            Load += Kasa_Load;
            pnlGiren.ResumeLayout(false);
            pnlGiren.PerformLayout();
            pnlCikan.ResumeLayout(false);
            pnlCikan.PerformLayout();
            pnlKarZarar.ResumeLayout(false);
            pnlKarZarar.PerformLayout();
            pnlAy.ResumeLayout(false);
            pnlAy.PerformLayout();
            pnlCiro1.ResumeLayout(false);
            pnlCiro1.PerformLayout();
            pnlLitre2.ResumeLayout(false);
            pnlLitre2.PerformLayout();
            pnlOrtalama.ResumeLayout(false);
            pnlOrtalama.PerformLayout();
            pnlData.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKasa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel pnlGiren;
        private Panel pnlCikan;
        private Panel pnlKarZarar;
        private Panel pnlAy;
        private Label lblGiren;
        private Label lblCikan;
        private Label lblKarZarar;
        private Label lblAy;
        private Panel pnlCiro1;
        private Label lblCiro1;
        private Panel pnlLitre2;
        private Label lblLitre1;
        private Panel pnlOrtalama;
        private Label lblOrtalama1;
        private System.Windows.Forms.Timer timer1;
        private Guna.UI2.WinForms.Guna2Panel pnlData;
        private Guna.UI2.WinForms.Guna2DataGridView dgvKasa;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn colIslem1;
        private DataGridViewTextBoxColumn colGelir1;
        private DataGridViewTextBoxColumn colGider1;
        private DataGridViewTextBoxColumn colLitre1;
        private Guna.UI2.WinForms.Guna2HtmlLabel baslikAlt;
        private Guna.UI2.WinForms.Guna2HtmlLabel baslik;
        private Guna.UI2.WinForms.Guna2VScrollBar dgvScroll;
    }
}
