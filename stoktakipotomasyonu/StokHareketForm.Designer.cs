namespace stoktakipotomasyonu
{
    partial class StokHareketForm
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
            label1 = new Label();
            cmbUrunler = new ComboBox();
            label2 = new Label();
            lblMevcutStok = new Label();
            label4 = new Label();
            label3 = new Label();
            cmbIslemTuru = new ComboBox();
            txtMiktar = new TextBox();
            btnKaydet = new Button();
            dgvHareketler = new DataGridView();
            label5 = new Label();
            dtpBaslangic = new DateTimePicker();
            label6 = new Label();
            dtpBitis = new DateTimePicker();
            btnFiltrele = new Button();
            btnExcelAktar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHareketler).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 53);
            label1.Name = "label1";
            label1.Size = new Size(105, 25);
            label1.TabIndex = 0;
            label1.Text = "Ürün Seçin :";
            // 
            // cmbUrunler
            // 
            cmbUrunler.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUrunler.FormattingEnabled = true;
            cmbUrunler.Location = new Point(236, 50);
            cmbUrunler.Name = "cmbUrunler";
            cmbUrunler.Size = new Size(182, 33);
            cmbUrunler.TabIndex = 1;
            cmbUrunler.SelectedIndexChanged += cmbUrunler_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 100);
            label2.Name = "label2";
            label2.Size = new Size(124, 25);
            label2.TabIndex = 2;
            label2.Text = "Mevcut Stok : ";
            // 
            // lblMevcutStok
            // 
            lblMevcutStok.AutoSize = true;
            lblMevcutStok.Location = new Point(236, 100);
            lblMevcutStok.Name = "lblMevcutStok";
            lblMevcutStok.Size = new Size(22, 25);
            lblMevcutStok.TabIndex = 3;
            lblMevcutStok.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 147);
            label4.Name = "label4";
            label4.Size = new Size(103, 25);
            label4.TabIndex = 4;
            label4.Text = "İşlem Türü :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 198);
            label3.Name = "label3";
            label3.Size = new Size(71, 25);
            label3.TabIndex = 5;
            label3.Text = "Miktar :";
            // 
            // cmbIslemTuru
            // 
            cmbIslemTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIslemTuru.FormattingEnabled = true;
            cmbIslemTuru.Items.AddRange(new object[] { "Giriş", "Çıkış" });
            cmbIslemTuru.Location = new Point(236, 139);
            cmbIslemTuru.Name = "cmbIslemTuru";
            cmbIslemTuru.Size = new Size(182, 33);
            cmbIslemTuru.TabIndex = 6;
            // 
            // txtMiktar
            // 
            txtMiktar.Location = new Point(236, 192);
            txtMiktar.Name = "txtMiktar";
            txtMiktar.Size = new Size(182, 31);
            txtMiktar.TabIndex = 7;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(28, 247);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(166, 37);
            btnKaydet.TabIndex = 8;
            btnKaydet.Text = "İşlemi Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // dgvHareketler
            // 
            dgvHareketler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHareketler.Location = new Point(476, 139);
            dgvHareketler.Name = "dgvHareketler";
            dgvHareketler.RowHeadersWidth = 62;
            dgvHareketler.Size = new Size(560, 385);
            dgvHareketler.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(479, 51);
            label5.Name = "label5";
            label5.Size = new Size(94, 25);
            label5.TabIndex = 10;
            label5.Text = "Başlangıç :";
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.Format = DateTimePickerFormat.Short;
            dtpBaslangic.Location = new Point(596, 47);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(150, 31);
            dtpBaslangic.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(479, 100);
            label6.Name = "label6";
            label6.Size = new Size(53, 25);
            label6.TabIndex = 12;
            label6.Text = "Bitiş :";
            // 
            // dtpBitis
            // 
            dtpBitis.Format = DateTimePickerFormat.Short;
            dtpBitis.Location = new Point(596, 102);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(150, 31);
            dtpBitis.TabIndex = 13;
            // 
            // btnFiltrele
            // 
            btnFiltrele.Location = new Point(878, 46);
            btnFiltrele.Name = "btnFiltrele";
            btnFiltrele.Size = new Size(158, 34);
            btnFiltrele.TabIndex = 14;
            btnFiltrele.Text = "Filtrele";
            btnFiltrele.UseVisualStyleBackColor = true;
            btnFiltrele.Click += btnFiltrele_Click;
            // 
            // btnExcelAktar
            // 
            btnExcelAktar.Location = new Point(878, 100);
            btnExcelAktar.Name = "btnExcelAktar";
            btnExcelAktar.Size = new Size(158, 34);
            btnExcelAktar.TabIndex = 15;
            btnExcelAktar.Text = "Excel'e Aktar";
            btnExcelAktar.UseVisualStyleBackColor = true;
            btnExcelAktar.Click += btnExcelAktar_Click;
            // 
            // StokHareketForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1288, 638);
            Controls.Add(btnExcelAktar);
            Controls.Add(btnFiltrele);
            Controls.Add(dtpBitis);
            Controls.Add(label6);
            Controls.Add(dtpBaslangic);
            Controls.Add(label5);
            Controls.Add(dgvHareketler);
            Controls.Add(btnKaydet);
            Controls.Add(txtMiktar);
            Controls.Add(cmbIslemTuru);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(lblMevcutStok);
            Controls.Add(label2);
            Controls.Add(cmbUrunler);
            Controls.Add(label1);
            Name = "StokHareketForm";
            Text = "StokHareketForm";
            Load += StokHareketForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHareketler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbUrunler;
        private Label label2;
        private Label lblMevcutStok;
        private Label label4;
        private Label label3;
        private ComboBox cmbIslemTuru;
        private TextBox txtMiktar;
        private Button btnKaydet;
        private DataGridView dgvHareketler;
        private Label label5;
        private DateTimePicker dtpBaslangic;
        private Label label6;
        private DateTimePicker dtpBitis;
        private Button btnFiltrele;
        private Button btnExcelAktar;
    }
}