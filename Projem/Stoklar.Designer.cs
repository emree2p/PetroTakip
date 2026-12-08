namespace Projem
{
    partial class Stoklar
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle19 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle20 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
            panel1 = new Panel();
            lblToplamStok1 = new Label();
            panel3 = new Panel();
            lblToplamStok2 = new Label();
            panel2 = new Panel();
            lblToplamStok3 = new Label();
            lblHareket = new Label();
            lblYakit = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            cmbHareket = new Guna2ComboBox();
            cmbYakit = new Guna2ComboBox();
            btnFiltrele = new Guna2Button();
            pnlData = new Guna2Panel();
            dgvScroll = new Guna2VScrollBar();
            dgvStok = new Guna2DataGridView();
            colTarih1 = new DataGridViewTextBoxColumn();
            colTank1 = new DataGridViewTextBoxColumn();
            colYakit1 = new DataGridViewTextBoxColumn();
            colHareket1 = new DataGridViewTextBoxColumn();
            colLitre1 = new DataGridViewTextBoxColumn();
            colTedarikci1 = new DataGridViewTextBoxColumn();
            baslikAlt = new Guna2HtmlLabel();
            baslik = new Guna2HtmlLabel();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            pnlData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStok).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.BackgroundImage = Properties.Resources.kart_stok_motorin;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(lblToplamStok1);
            panel1.Location = new Point(24, 88);
            panel1.Margin = new Padding(10);
            panel1.Name = "panel1";
            panel1.Size = new Size(333, 104);
            panel1.TabIndex = 0;
            // 
            // lblToplamStok1
            // 
            lblToplamStok1.AutoSize = true;
            lblToplamStok1.Font = new Font("Consolas", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplamStok1.ForeColor = Color.FromArgb(251, 191, 36);
            lblToplamStok1.Location = new Point(80, 36);
            lblToplamStok1.Name = "lblToplamStok1";
            lblToplamStok1.Size = new Size(59, 32);
            lblToplamStok1.TabIndex = 1;
            lblToplamStok1.Text = "0 L";
            lblToplamStok1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Transparent;
            panel3.BackgroundImage = Properties.Resources.kart_stok_benzin;
            panel3.BackgroundImageLayout = ImageLayout.Stretch;
            panel3.Controls.Add(lblToplamStok2);
            panel3.Location = new Point(370, 88);
            panel3.Margin = new Padding(10);
            panel3.Name = "panel3";
            panel3.Size = new Size(333, 104);
            panel3.TabIndex = 2;
            // 
            // lblToplamStok2
            // 
            lblToplamStok2.AutoSize = true;
            lblToplamStok2.Font = new Font("Consolas", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplamStok2.ForeColor = Color.FromArgb(74, 222, 128);
            lblToplamStok2.Location = new Point(80, 36);
            lblToplamStok2.Name = "lblToplamStok2";
            lblToplamStok2.Size = new Size(59, 32);
            lblToplamStok2.TabIndex = 4;
            lblToplamStok2.Text = "0 L";
            lblToplamStok2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.BackgroundImage = Properties.Resources.kart_stok_lpg;
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Controls.Add(lblToplamStok3);
            panel2.Location = new Point(716, 88);
            panel2.Margin = new Padding(10);
            panel2.Name = "panel2";
            panel2.Size = new Size(333, 104);
            panel2.TabIndex = 1;
            // 
            // lblToplamStok3
            // 
            lblToplamStok3.AutoSize = true;
            lblToplamStok3.Font = new Font("Consolas", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplamStok3.ForeColor = Color.FromArgb(96, 165, 250);
            lblToplamStok3.Location = new Point(80, 36);
            lblToplamStok3.Name = "lblToplamStok3";
            lblToplamStok3.Size = new Size(59, 32);
            lblToplamStok3.TabIndex = 4;
            lblToplamStok3.Text = "0 L";
            lblToplamStok3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHareket
            // 
            lblHareket.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblHareket.BackColor = Color.Transparent;
            lblHareket.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblHareket.ForeColor = Color.FromArgb(148, 163, 184);
            lblHareket.Location = new Point(24, 208);
            lblHareket.Name = "lblHareket";
            lblHareket.Size = new Size(100, 20);
            lblHareket.TabIndex = 1;
            lblHareket.Text = "Hareket";
            lblHareket.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblYakit
            // 
            lblYakit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblYakit.BackColor = Color.Transparent;
            lblYakit.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblYakit.ForeColor = Color.FromArgb(148, 163, 184);
            lblYakit.Location = new Point(218, 208);
            lblYakit.Name = "lblYakit";
            lblYakit.Size = new Size(100, 20);
            lblYakit.TabIndex = 3;
            lblYakit.Text = "Yakıt";
            lblYakit.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 5000;
            timer1.Tick += timer1_Tick;
            // 
            // cmbHareket
            // 
            cmbHareket.BackColor = Color.Transparent;
            cmbHareket.BorderColor = Color.FromArgb(42, 52, 68);
            cmbHareket.BorderRadius = 8;
            cmbHareket.CustomizableEdges = customizableEdges9;
            cmbHareket.DrawMode = DrawMode.OwnerDrawFixed;
            cmbHareket.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHareket.FillColor = Color.FromArgb(24, 31, 42);
            cmbHareket.FocusedColor = Color.FromArgb(94, 148, 255);
            cmbHareket.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            cmbHareket.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            cmbHareket.ForeColor = Color.FromArgb(226, 232, 240);
            cmbHareket.ItemHeight = 30;
            cmbHareket.Items.AddRange(new object[] { "Tümü", "Giriş", "Çıkış" });
            cmbHareket.Location = new Point(24, 230);
            cmbHareket.Name = "cmbHareket";
            cmbHareket.ShadowDecoration.CustomizableEdges = customizableEdges10;
            cmbHareket.Size = new Size(170, 36);
            cmbHareket.StartIndex = 0;
            cmbHareket.TabIndex = 7;
            // 
            // cmbYakit
            // 
            cmbYakit.BackColor = Color.Transparent;
            cmbYakit.BorderColor = Color.FromArgb(42, 52, 68);
            cmbYakit.BorderRadius = 8;
            cmbYakit.CustomizableEdges = customizableEdges11;
            cmbYakit.DrawMode = DrawMode.OwnerDrawFixed;
            cmbYakit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYakit.FillColor = Color.FromArgb(24, 31, 42);
            cmbYakit.FocusedColor = Color.FromArgb(94, 148, 255);
            cmbYakit.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            cmbYakit.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            cmbYakit.ForeColor = Color.FromArgb(226, 232, 240);
            cmbYakit.ItemHeight = 30;
            cmbYakit.Items.AddRange(new object[] { "Tümü", "Motorin", "Benzin 95", "LPG" });
            cmbYakit.Location = new Point(218, 230);
            cmbYakit.Name = "cmbYakit";
            cmbYakit.ShadowDecoration.CustomizableEdges = customizableEdges12;
            cmbYakit.Size = new Size(170, 36);
            cmbYakit.StartIndex = 0;
            cmbYakit.TabIndex = 8;
            // 
            // btnFiltrele
            // 
            btnFiltrele.Animated = true;
            btnFiltrele.BorderRadius = 8;
            btnFiltrele.Cursor = Cursors.Hand;
            btnFiltrele.CustomizableEdges = customizableEdges13;
            btnFiltrele.DisabledState.BorderColor = Color.DarkGray;
            btnFiltrele.DisabledState.CustomBorderColor = Color.DarkGray;
            btnFiltrele.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnFiltrele.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnFiltrele.FillColor = Color.FromArgb(37, 99, 235);
            btnFiltrele.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnFiltrele.ForeColor = Color.White;
            btnFiltrele.Location = new Point(412, 230);
            btnFiltrele.Name = "btnFiltrele";
            btnFiltrele.ShadowDecoration.CustomizableEdges = customizableEdges14;
            btnFiltrele.Size = new Size(110, 36);
            btnFiltrele.TabIndex = 9;
            btnFiltrele.Text = "Filtrele";
            btnFiltrele.Click += btnFiltrele_Click;
            // 
            // pnlData
            // 
            pnlData.BackColor = Color.Transparent;
            pnlData.BorderColor = Color.FromArgb(42, 52, 68);
            pnlData.BorderRadius = 12;
            pnlData.BorderThickness = 1;
            pnlData.Controls.Add(dgvScroll);
            pnlData.Controls.Add(dgvStok);
            pnlData.CustomizableEdges = customizableEdges15;
            pnlData.FillColor = Color.FromArgb(24, 31, 42);
            pnlData.Location = new Point(24, 296);
            pnlData.Name = "pnlData";
            pnlData.Padding = new Padding(8);
            pnlData.ShadowDecoration.CustomizableEdges = customizableEdges16;
            pnlData.Size = new Size(1025, 512);
            pnlData.TabIndex = 40;
            // 
            // dgvScroll
            // 
            dgvScroll.AutoScroll = true;
            dgvScroll.BindingContainer = dgvStok;
            dgvScroll.BorderRadius = 5;
            dgvScroll.FillColor = Color.Transparent;
            dgvScroll.HoverState.FillColor = Color.FromArgb(24, 31, 42);
            dgvScroll.HoverState.ThumbColor = SystemColors.WindowFrame;
            dgvScroll.InUpdate = false;
            dgvScroll.LargeChange = 10;
            dgvScroll.Location = new Point(991, 11);
            dgvScroll.Minimum = 1;
            dgvScroll.Name = "dgvScroll";
            dgvScroll.ScrollbarSize = 18;
            dgvScroll.Size = new Size(18, 484);
            dgvScroll.TabIndex = 37;
            dgvScroll.ThumbColor = SystemColors.WindowFrame;
            dgvScroll.Value = 1;
            // 
            // dgvStok
            // 
            dgvStok.AllowUserToAddRows = false;
            dgvStok.AllowUserToDeleteRows = false;
            dgvStok.AllowUserToResizeColumns = false;
            dgvStok.AllowUserToResizeRows = false;
            dataGridViewCellStyle11.BackColor = Color.FromArgb(29, 37, 50);
            dataGridViewCellStyle11.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle11.ForeColor = Color.FromArgb(226, 232, 240);
            dataGridViewCellStyle11.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle11.SelectionForeColor = Color.White;
            dgvStok.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle11;
            dgvStok.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStok.BackgroundColor = Color.FromArgb(24, 31, 42);
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle12.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle12.ForeColor = Color.FromArgb(148, 163, 184);
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle12.SelectionForeColor = Color.FromArgb(148, 163, 184);
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.True;
            dgvStok.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
            dgvStok.ColumnHeadersHeight = 42;
            dgvStok.Columns.AddRange(new DataGridViewColumn[] { colTarih1, colTank1, colYakit1, colHareket1, colLitre1, colTedarikci1 });
            dataGridViewCellStyle19.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle19.BackColor = Color.FromArgb(24, 31, 42);
            dataGridViewCellStyle19.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle19.ForeColor = Color.FromArgb(226, 232, 240);
            dataGridViewCellStyle19.Padding = new Padding(12, 0, 12, 0);
            dataGridViewCellStyle19.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle19.SelectionForeColor = Color.White;
            dataGridViewCellStyle19.WrapMode = DataGridViewTriState.False;
            dgvStok.DefaultCellStyle = dataGridViewCellStyle19;
            dgvStok.GridColor = Color.FromArgb(42, 52, 68);
            dgvStok.Location = new Point(21, 11);
            dgvStok.MultiSelect = false;
            dgvStok.Name = "dgvStok";
            dgvStok.ReadOnly = true;
            dgvStok.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle20.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle20.BackColor = Color.FromArgb(24, 31, 42);
            dataGridViewCellStyle20.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle20.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle20.SelectionBackColor = Color.FromArgb(24, 31, 42);
            dataGridViewCellStyle20.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle20.WrapMode = DataGridViewTriState.True;
            dgvStok.RowHeadersDefaultCellStyle = dataGridViewCellStyle20;
            dgvStok.RowHeadersVisible = false;
            dgvStok.RowTemplate.Height = 40;
            dgvStok.ScrollBars = ScrollBars.Vertical;
            dgvStok.Size = new Size(988, 484);
            dgvStok.TabIndex = 36;
            dgvStok.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(29, 37, 50);
            dgvStok.ThemeStyle.AlternatingRowsStyle.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dgvStok.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.FromArgb(226, 232, 240);
            dgvStok.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dgvStok.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.White;
            dgvStok.ThemeStyle.BackColor = Color.FromArgb(24, 31, 42);
            dgvStok.ThemeStyle.GridColor = Color.FromArgb(42, 52, 68);
            dgvStok.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvStok.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dgvStok.ThemeStyle.HeaderStyle.ForeColor = Color.FromArgb(148, 163, 184);
            dgvStok.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvStok.ThemeStyle.HeaderStyle.Height = 42;
            dgvStok.ThemeStyle.ReadOnly = true;
            dgvStok.ThemeStyle.RowsStyle.BackColor = Color.FromArgb(24, 31, 42);
            dgvStok.ThemeStyle.RowsStyle.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dgvStok.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(226, 232, 240);
            dgvStok.ThemeStyle.RowsStyle.Height = 40;
            dgvStok.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dgvStok.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            dgvStok.DataBindingComplete += dgvStok_DataBindingComplete;
            // 
            // colTarih1
            // 
            colTarih1.DataPropertyName = "Tarih";
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle13.Format = "g";
            dataGridViewCellStyle13.NullValue = null;
            colTarih1.DefaultCellStyle = dataGridViewCellStyle13;
            colTarih1.FillWeight = 110F;
            colTarih1.HeaderText = "Tarih";
            colTarih1.Name = "colTarih1";
            colTarih1.ReadOnly = true;
            // 
            // colTank1
            // 
            colTank1.DataPropertyName = "Tank";
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTank1.DefaultCellStyle = dataGridViewCellStyle14;
            colTank1.FillWeight = 70F;
            colTank1.HeaderText = "Tank";
            colTank1.Name = "colTank1";
            colTank1.ReadOnly = true;
            // 
            // colYakit1
            // 
            colYakit1.DataPropertyName = "Yakıt";
            dataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle15.NullValue = null;
            colYakit1.DefaultCellStyle = dataGridViewCellStyle15;
            colYakit1.FillWeight = 80F;
            colYakit1.HeaderText = "Yakıt";
            colYakit1.Name = "colYakit1";
            colYakit1.ReadOnly = true;
            // 
            // colHareket1
            // 
            colHareket1.DataPropertyName = "Hareket";
            dataGridViewCellStyle16.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle16.NullValue = null;
            colHareket1.DefaultCellStyle = dataGridViewCellStyle16;
            colHareket1.FillWeight = 80F;
            colHareket1.HeaderText = "Hareket";
            colHareket1.Name = "colHareket1";
            colHareket1.ReadOnly = true;
            // 
            // colLitre1
            // 
            colLitre1.DataPropertyName = "Litre";
            dataGridViewCellStyle17.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle17.Format = "N2";
            dataGridViewCellStyle17.NullValue = null;
            colLitre1.DefaultCellStyle = dataGridViewCellStyle17;
            colLitre1.FillWeight = 80F;
            colLitre1.HeaderText = "Litre";
            colLitre1.Name = "colLitre1";
            colLitre1.ReadOnly = true;
            // 
            // colTedarikci1
            // 
            colTedarikci1.DataPropertyName = "Tedarikçi";
            dataGridViewCellStyle18.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTedarikci1.DefaultCellStyle = dataGridViewCellStyle18;
            colTedarikci1.FillWeight = 110F;
            colTedarikci1.HeaderText = "Tedarikçi";
            colTedarikci1.Name = "colTedarikci1";
            colTedarikci1.ReadOnly = true;
            // 
            // baslikAlt
            // 
            baslikAlt.BackColor = Color.Transparent;
            baslikAlt.Enabled = false;
            baslikAlt.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            baslikAlt.ForeColor = Color.FromArgb(148, 163, 184);
            baslikAlt.Location = new Point(24, 52);
            baslikAlt.Name = "baslikAlt";
            baslikAlt.Size = new Size(283, 19);
            baslikAlt.TabIndex = 42;
            baslikAlt.Text = "Tank Stoklarını ve Yakıt Hareketlerini Takip Etme.";
            // 
            // baslik
            // 
            baslik.BackColor = Color.Transparent;
            baslik.Enabled = false;
            baslik.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            baslik.ForeColor = Color.White;
            baslik.Location = new Point(24, 14);
            baslik.Name = "baslik";
            baslik.Size = new Size(83, 34);
            baslik.TabIndex = 41;
            baslik.Text = "Stoklar";
            // 
            // Stoklar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 20, 28);
            Controls.Add(baslikAlt);
            Controls.Add(baslik);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(pnlData);
            Controls.Add(btnFiltrele);
            Controls.Add(cmbYakit);
            Controls.Add(cmbHareket);
            Controls.Add(lblHareket);
            Controls.Add(lblYakit);
            Name = "Stoklar";
            Size = new Size(1073, 832);
            Load += Stoklar_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            pnlData.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStok).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panel1;
        private Panel panel3;
        private Panel panel2;
        private Label lblToplamStok1;
        private Label lblToplamStok2;
        private Label lblToplamStok3;
        private Label lblHareket;
        private Label lblYakit;
        private System.Windows.Forms.Timer timer1;
        private Guna.UI2.WinForms.Guna2ComboBox cmbHareket;
        private Guna.UI2.WinForms.Guna2ComboBox cmbYakit;
        private Guna.UI2.WinForms.Guna2Button btnFiltrele;
        private Guna.UI2.WinForms.Guna2Panel pnlData;
        private Guna.UI2.WinForms.Guna2DataGridView dgvStok;
        private DataGridViewTextBoxColumn colTarih1;
        private DataGridViewTextBoxColumn colTank1;
        private DataGridViewTextBoxColumn colYakit1;
        private DataGridViewTextBoxColumn colHareket1;
        private DataGridViewTextBoxColumn colLitre1;
        private DataGridViewTextBoxColumn colTedarikci1;
        private Guna.UI2.WinForms.Guna2HtmlLabel baslikAlt;
        private Guna.UI2.WinForms.Guna2HtmlLabel baslik;
        private Guna.UI2.WinForms.Guna2VScrollBar dgvScroll;
    }
}
