namespace Projem
{
    partial class Sorunlar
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
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlMevcutSorun = new Panel();
            lblMevcutSorun = new Label();
            pnlPompaAriza = new Panel();
            lblPompaArizasi = new Label();
            pnlKritikSorun = new Panel();
            lblKritikStok = new Label();
            pnlCozulenSorun = new Panel();
            lblCozulen = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            dgvSorun = new Guna2DataGridView();
            colTarih1 = new DataGridViewTextBoxColumn();
            colBildiren = new DataGridViewTextBoxColumn();
            colTur1 = new DataGridViewTextBoxColumn();
            colNerede1 = new DataGridViewTextBoxColumn();
            colMesaj1 = new DataGridViewTextBoxColumn();
            colDurum1 = new DataGridViewTextBoxColumn();
            baslikAlt = new Guna2HtmlLabel();
            baslik = new Guna2HtmlLabel();
            pnlData = new Guna2Panel();
            dgvScroll = new Guna2VScrollBar();
            btnSorunBelirt = new Guna2Button();
            btnSorunCoz = new Guna2Button();
            pnlMevcutSorun.SuspendLayout();
            pnlPompaAriza.SuspendLayout();
            pnlKritikSorun.SuspendLayout();
            pnlCozulenSorun.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSorun).BeginInit();
            pnlData.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMevcutSorun
            // 
            pnlMevcutSorun.BackColor = Color.Transparent;
            pnlMevcutSorun.BackgroundImage = Properties.Resources.kart_sorun_mevcut;
            pnlMevcutSorun.BackgroundImageLayout = ImageLayout.Stretch;
            pnlMevcutSorun.Controls.Add(lblMevcutSorun);
            pnlMevcutSorun.Location = new Point(24, 88);
            pnlMevcutSorun.Margin = new Padding(8, 3, 3, 3);
            pnlMevcutSorun.Name = "pnlMevcutSorun";
            pnlMevcutSorun.Size = new Size(244, 100);
            pnlMevcutSorun.TabIndex = 0;
            // 
            // lblMevcutSorun
            // 
            lblMevcutSorun.AutoSize = true;
            lblMevcutSorun.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblMevcutSorun.ForeColor = Color.FromArgb(246, 112, 112);
            lblMevcutSorun.ImageAlign = ContentAlignment.MiddleRight;
            lblMevcutSorun.Location = new Point(78, 42);
            lblMevcutSorun.Name = "lblMevcutSorun";
            lblMevcutSorun.Size = new Size(30, 36);
            lblMevcutSorun.TabIndex = 0;
            lblMevcutSorun.Text = "1";
            lblMevcutSorun.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlPompaAriza
            // 
            pnlPompaAriza.BackColor = Color.Transparent;
            pnlPompaAriza.BackgroundImage = Properties.Resources.kart_sorun_pompa;
            pnlPompaAriza.BackgroundImageLayout = ImageLayout.Stretch;
            pnlPompaAriza.Controls.Add(lblPompaArizasi);
            pnlPompaAriza.Location = new Point(284, 88);
            pnlPompaAriza.Margin = new Padding(8, 3, 3, 3);
            pnlPompaAriza.Name = "pnlPompaAriza";
            pnlPompaAriza.Size = new Size(244, 100);
            pnlPompaAriza.TabIndex = 1;
            // 
            // lblPompaArizasi
            // 
            lblPompaArizasi.AutoSize = true;
            lblPompaArizasi.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblPompaArizasi.ForeColor = Color.FromArgb(249, 189, 36);
            lblPompaArizasi.ImageAlign = ContentAlignment.MiddleRight;
            lblPompaArizasi.Location = new Point(78, 42);
            lblPompaArizasi.Name = "lblPompaArizasi";
            lblPompaArizasi.Size = new Size(30, 36);
            lblPompaArizasi.TabIndex = 1;
            lblPompaArizasi.Text = "5";
            lblPompaArizasi.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlKritikSorun
            // 
            pnlKritikSorun.BackColor = Color.Transparent;
            pnlKritikSorun.BackgroundImage = Properties.Resources.kart_sorun_stok;
            pnlKritikSorun.BackgroundImageLayout = ImageLayout.Stretch;
            pnlKritikSorun.Controls.Add(lblKritikStok);
            pnlKritikSorun.Location = new Point(544, 88);
            pnlKritikSorun.Margin = new Padding(8, 3, 3, 3);
            pnlKritikSorun.Name = "pnlKritikSorun";
            pnlKritikSorun.Size = new Size(244, 100);
            pnlKritikSorun.TabIndex = 2;
            // 
            // lblKritikStok
            // 
            lblKritikStok.AutoSize = true;
            lblKritikStok.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblKritikStok.ForeColor = Color.FromArgb(101, 173, 255);
            lblKritikStok.ImageAlign = ContentAlignment.MiddleRight;
            lblKritikStok.Location = new Point(78, 42);
            lblKritikStok.Name = "lblKritikStok";
            lblKritikStok.Size = new Size(30, 36);
            lblKritikStok.TabIndex = 1;
            lblKritikStok.Text = "5";
            lblKritikStok.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCozulenSorun
            // 
            pnlCozulenSorun.BackColor = Color.Transparent;
            pnlCozulenSorun.BackgroundImage = Properties.Resources.kart_sorun_cozulen;
            pnlCozulenSorun.BackgroundImageLayout = ImageLayout.Stretch;
            pnlCozulenSorun.Controls.Add(lblCozulen);
            pnlCozulenSorun.Location = new Point(805, 88);
            pnlCozulenSorun.Margin = new Padding(8, 3, 3, 3);
            pnlCozulenSorun.Name = "pnlCozulenSorun";
            pnlCozulenSorun.Size = new Size(244, 100);
            pnlCozulenSorun.TabIndex = 3;
            // 
            // lblCozulen
            // 
            lblCozulen.AutoSize = true;
            lblCozulen.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblCozulen.ForeColor = Color.FromArgb(79, 238, 136);
            lblCozulen.ImageAlign = ContentAlignment.MiddleRight;
            lblCozulen.Location = new Point(78, 42);
            lblCozulen.Name = "lblCozulen";
            lblCozulen.Size = new Size(30, 36);
            lblCozulen.TabIndex = 1;
            lblCozulen.Text = "5";
            lblCozulen.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 3000;
            timer1.Tick += timer1_Tick;
            // 
            // dgvSorun
            // 
            dgvSorun.AllowUserToAddRows = false;
            dgvSorun.AllowUserToDeleteRows = false;
            dgvSorun.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(29, 37, 50);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dgvSorun.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvSorun.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSorun.BackgroundColor = Color.FromArgb(24, 31, 42);
            dgvSorun.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(148, 163, 184);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(148, 163, 184);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvSorun.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvSorun.ColumnHeadersHeight = 42;
            dgvSorun.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvSorun.Columns.AddRange(new DataGridViewColumn[] { colTarih1, colBildiren, colTur1, colNerede1, colMesaj1, colDurum1 });
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(24, 31, 42);
            dataGridViewCellStyle9.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle9.ForeColor = Color.White;
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle9.SelectionForeColor = Color.White;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgvSorun.DefaultCellStyle = dataGridViewCellStyle9;
            dgvSorun.GridColor = Color.FromArgb(42, 52, 68);
            dgvSorun.Location = new Point(10, 11);
            dgvSorun.Name = "dgvSorun";
            dgvSorun.ReadOnly = true;
            dgvSorun.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = Color.FromArgb(24, 31, 42);
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle10.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(24, 31, 42);
            dataGridViewCellStyle10.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.True;
            dgvSorun.RowHeadersDefaultCellStyle = dataGridViewCellStyle10;
            dgvSorun.RowHeadersVisible = false;
            dgvSorun.RowTemplate.Height = 40;
            dgvSorun.ScrollBars = ScrollBars.Vertical;
            dgvSorun.Size = new Size(1004, 517);
            dgvSorun.TabIndex = 28;
            dgvSorun.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(29, 37, 50);
            dgvSorun.ThemeStyle.AlternatingRowsStyle.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dgvSorun.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.White;
            dgvSorun.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dgvSorun.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.White;
            dgvSorun.ThemeStyle.BackColor = Color.FromArgb(24, 31, 42);
            dgvSorun.ThemeStyle.GridColor = Color.FromArgb(42, 52, 68);
            dgvSorun.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvSorun.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dgvSorun.ThemeStyle.HeaderStyle.ForeColor = Color.FromArgb(148, 163, 184);
            dgvSorun.ThemeStyle.HeaderStyle.Height = 42;
            dgvSorun.ThemeStyle.ReadOnly = true;
            dgvSorun.ThemeStyle.RowsStyle.BackColor = Color.FromArgb(24, 31, 42);
            dgvSorun.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.None;
            dgvSorun.ThemeStyle.RowsStyle.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dgvSorun.ThemeStyle.RowsStyle.ForeColor = Color.White;
            dgvSorun.ThemeStyle.RowsStyle.Height = 40;
            dgvSorun.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dgvSorun.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            dgvSorun.DataBindingComplete += dgvSorun_DataBindingComplete;
            // 
            // colTarih1
            // 
            colTarih1.DataPropertyName = "Tarih";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "g";
            dataGridViewCellStyle3.NullValue = null;
            colTarih1.DefaultCellStyle = dataGridViewCellStyle3;
            colTarih1.HeaderText = "Tarih";
            colTarih1.Name = "colTarih1";
            colTarih1.ReadOnly = true;
            // 
            // colBildiren
            // 
            colBildiren.DataPropertyName = "Bildiren";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colBildiren.DefaultCellStyle = dataGridViewCellStyle4;
            colBildiren.HeaderText = "Bildiren";
            colBildiren.Name = "colBildiren";
            colBildiren.ReadOnly = true;
            // 
            // colTur1
            // 
            colTur1.DataPropertyName = "Tür";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTur1.DefaultCellStyle = dataGridViewCellStyle5;
            colTur1.HeaderText = "Tür";
            colTur1.Name = "colTur1";
            colTur1.ReadOnly = true;
            // 
            // colNerede1
            // 
            colNerede1.DataPropertyName = "Nerede";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colNerede1.DefaultCellStyle = dataGridViewCellStyle6;
            colNerede1.FillWeight = 50F;
            colNerede1.HeaderText = "Nerede";
            colNerede1.Name = "colNerede1";
            colNerede1.ReadOnly = true;
            // 
            // colMesaj1
            // 
            colMesaj1.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colMesaj1.DataPropertyName = "Mesaj";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colMesaj1.DefaultCellStyle = dataGridViewCellStyle7;
            colMesaj1.HeaderText = "Mesaj";
            colMesaj1.MinimumWidth = 15;
            colMesaj1.Name = "colMesaj1";
            colMesaj1.ReadOnly = true;
            colMesaj1.Width = 62;
            // 
            // colDurum1
            // 
            colDurum1.DataPropertyName = "Durum";
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDurum1.DefaultCellStyle = dataGridViewCellStyle8;
            colDurum1.FillWeight = 50F;
            colDurum1.HeaderText = "Durum";
            colDurum1.Name = "colDurum1";
            colDurum1.ReadOnly = true;
            // 
            // baslikAlt
            // 
            baslikAlt.BackColor = Color.Transparent;
            baslikAlt.Enabled = false;
            baslikAlt.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            baslikAlt.ForeColor = Color.FromArgb(148, 163, 184);
            baslikAlt.Location = new Point(24, 52);
            baslikAlt.Name = "baslikAlt";
            baslikAlt.Size = new Size(191, 19);
            baslikAlt.TabIndex = 33;
            baslikAlt.Text = "Pompa ve Stokları Kontrol Etme.";
            // 
            // baslik
            // 
            baslik.BackColor = Color.Transparent;
            baslik.Enabled = false;
            baslik.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            baslik.ForeColor = Color.White;
            baslik.Location = new Point(24, 14);
            baslik.Name = "baslik";
            baslik.Size = new Size(101, 34);
            baslik.TabIndex = 32;
            baslik.Text = "Sorunlar";
            // 
            // pnlData
            // 
            pnlData.AutoScroll = true;
            pnlData.BackColor = Color.Transparent;
            pnlData.BorderColor = Color.FromArgb(42, 52, 68);
            pnlData.BorderRadius = 12;
            pnlData.BorderThickness = 1;
            pnlData.Controls.Add(dgvScroll);
            pnlData.Controls.Add(dgvSorun);
            pnlData.CustomizableEdges = customizableEdges1;
            pnlData.FillColor = Color.FromArgb(24, 31, 42);
            pnlData.Location = new Point(24, 269);
            pnlData.Name = "pnlData";
            pnlData.Padding = new Padding(8);
            pnlData.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pnlData.Size = new Size(1025, 539);
            pnlData.TabIndex = 41;
            // 
            // dgvScroll
            // 
            dgvScroll.BindingContainer = dgvSorun;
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
            dgvScroll.Size = new Size(18, 517);
            dgvScroll.TabIndex = 29;
            dgvScroll.ThumbColor = SystemColors.WindowFrame;
            dgvScroll.Value = 1;
            // 
            // btnSorunBelirt
            // 
            btnSorunBelirt.Animated = true;
            btnSorunBelirt.BackColor = Color.Transparent;
            btnSorunBelirt.BorderRadius = 8;
            btnSorunBelirt.Cursor = Cursors.Hand;
            btnSorunBelirt.CustomizableEdges = customizableEdges3;
            btnSorunBelirt.DisabledState.BorderColor = Color.DarkGray;
            btnSorunBelirt.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSorunBelirt.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSorunBelirt.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSorunBelirt.FillColor = Color.FromArgb(37, 99, 235);
            btnSorunBelirt.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSorunBelirt.ForeColor = Color.White;
            btnSorunBelirt.HoverState.FillColor = Color.FromArgb(41, 109, 255);
            btnSorunBelirt.Location = new Point(24, 207);
            btnSorunBelirt.Name = "btnSorunBelirt";
            btnSorunBelirt.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnSorunBelirt.Size = new Size(160, 40);
            btnSorunBelirt.TabIndex = 42;
            btnSorunBelirt.Text = "SORUN BELİRT";
            btnSorunBelirt.Click += btnSorunBelirt_Click;
            // 
            // btnSorunCoz
            // 
            btnSorunCoz.Animated = true;
            btnSorunCoz.BackColor = Color.Transparent;
            btnSorunCoz.BorderRadius = 8;
            btnSorunCoz.Cursor = Cursors.Hand;
            btnSorunCoz.CustomizableEdges = customizableEdges5;
            btnSorunCoz.DisabledState.BorderColor = Color.DarkGray;
            btnSorunCoz.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSorunCoz.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSorunCoz.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSorunCoz.FillColor = Color.FromArgb(22, 163, 74);
            btnSorunCoz.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSorunCoz.ForeColor = Color.White;
            btnSorunCoz.HoverState.FillColor = Color.FromArgb(34, 197, 94);
            btnSorunCoz.Location = new Point(208, 207);
            btnSorunCoz.Name = "btnSorunCoz";
            btnSorunCoz.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnSorunCoz.Size = new Size(160, 40);
            btnSorunCoz.TabIndex = 43;
            btnSorunCoz.Text = "SORUN ÇÖZ";
            btnSorunCoz.Click += btnSorunCoz_Click;
            // 
            // Sorunlar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 20, 28);
            Controls.Add(btnSorunCoz);
            Controls.Add(btnSorunBelirt);
            Controls.Add(pnlData);
            Controls.Add(baslikAlt);
            Controls.Add(baslik);
            Controls.Add(pnlCozulenSorun);
            Controls.Add(pnlKritikSorun);
            Controls.Add(pnlPompaAriza);
            Controls.Add(pnlMevcutSorun);
            Name = "Sorunlar";
            Size = new Size(1073, 832);
            Load += Sorunlar_Load;
            pnlMevcutSorun.ResumeLayout(false);
            pnlMevcutSorun.PerformLayout();
            pnlPompaAriza.ResumeLayout(false);
            pnlPompaAriza.PerformLayout();
            pnlKritikSorun.ResumeLayout(false);
            pnlKritikSorun.PerformLayout();
            pnlCozulenSorun.ResumeLayout(false);
            pnlCozulenSorun.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSorun).EndInit();
            pnlData.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel pnlMevcutSorun;
        private Label lblMevcutSorun;
        private Panel pnlPompaAriza;
        private Panel pnlKritikSorun;
        private Panel pnlCozulenSorun;
        private Label lblPompaArizasi;
        private Label lblKritikStok;
        private Label lblCozulen;
        private System.Windows.Forms.Timer timer1;
        private Guna.UI2.WinForms.Guna2DataGridView dgvSorun;
        private Guna.UI2.WinForms.Guna2HtmlLabel baslikAlt;
        private Guna.UI2.WinForms.Guna2HtmlLabel baslik;
        private Guna.UI2.WinForms.Guna2Panel pnlData;
        private Guna.UI2.WinForms.Guna2VScrollBar dgvScroll;
        private Guna2Button btnSorunBelirt;
        private Guna2Button btnSorunCoz;
        private DataGridViewTextBoxColumn colTarih1;
        private DataGridViewTextBoxColumn colBildiren;
        private DataGridViewTextBoxColumn colTur1;
        private DataGridViewTextBoxColumn colNerede1;
        private DataGridViewTextBoxColumn colMesaj1;
        private DataGridViewTextBoxColumn colDurum1;
    }
}
