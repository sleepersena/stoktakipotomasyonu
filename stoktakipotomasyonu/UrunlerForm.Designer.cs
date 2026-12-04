namespace stoktakipotomasyonu
{
    partial class UrunlerForm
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtBarkod = new TextBox();
            txtUrunAdi = new TextBox();
            txtKategori = new TextBox();
            txtStok = new TextBox();
            txtAlisFiyati = new TextBox();
            txtSatisFiyati = new TextBox();
            btnEkle = new Button();
            dgvUrunler = new DataGridView();
            btnGuncelle = new Button();
            btnSil = new Button();
            lblSeciliId = new Label();
            label7 = new Label();
            txtAra = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 58);
            label1.Name = "label1";
            label1.Size = new Size(72, 25);
            label1.TabIndex = 0;
            label1.Text = "Barkod:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 95);
            label2.Name = "label2";
            label2.Size = new Size(91, 25);
            label2.TabIndex = 1;
            label2.Text = "Ürün Adi :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 139);
            label3.Name = "label3";
            label3.Size = new Size(87, 25);
            label3.TabIndex = 2;
            label3.Text = "Kategori :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 181);
            label4.Name = "label4";
            label4.Size = new Size(108, 25);
            label4.TabIndex = 3;
            label4.Text = "Stok Adedi :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 222);
            label5.Name = "label5";
            label5.Size = new Size(95, 25);
            label5.TabIndex = 4;
            label5.Text = "Alış Fiyatı :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 265);
            label6.Name = "label6";
            label6.Size = new Size(104, 25);
            label6.TabIndex = 5;
            label6.Text = "Satış Fiyatı :";
            // 
            // txtBarkod
            // 
            txtBarkod.Location = new Point(112, 58);
            txtBarkod.Name = "txtBarkod";
            txtBarkod.Size = new Size(150, 31);
            txtBarkod.TabIndex = 6;
            // 
            // txtUrunAdi
            // 
            txtUrunAdi.Location = new Point(112, 95);
            txtUrunAdi.Name = "txtUrunAdi";
            txtUrunAdi.Size = new Size(150, 31);
            txtUrunAdi.TabIndex = 7;
            // 
            // txtKategori
            // 
            txtKategori.Location = new Point(112, 136);
            txtKategori.Name = "txtKategori";
            txtKategori.Size = new Size(150, 31);
            txtKategori.TabIndex = 8;
            // 
            // txtStok
            // 
            txtStok.Location = new Point(112, 181);
            txtStok.Name = "txtStok";
            txtStok.Size = new Size(150, 31);
            txtStok.TabIndex = 9;
            // 
            // txtAlisFiyati
            // 
            txtAlisFiyati.Location = new Point(112, 222);
            txtAlisFiyati.Name = "txtAlisFiyati";
            txtAlisFiyati.Size = new Size(150, 31);
            txtAlisFiyati.TabIndex = 10;
            // 
            // txtSatisFiyati
            // 
            txtSatisFiyati.Location = new Point(112, 265);
            txtSatisFiyati.Name = "txtSatisFiyati";
            txtSatisFiyati.Size = new Size(150, 31);
            txtSatisFiyati.TabIndex = 11;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(4, 355);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(112, 34);
            btnEkle.TabIndex = 12;
            btnEkle.Text = "Ürün Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // dgvUrunler
            // 
            dgvUrunler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUrunler.Location = new Point(450, 58);
            dgvUrunler.Name = "dgvUrunler";
            dgvUrunler.RowHeadersWidth = 62;
            dgvUrunler.Size = new Size(536, 517);
            dgvUrunler.TabIndex = 13;
            dgvUrunler.CellClick += dgvUrunler_CellClick;
            dgvUrunler.CellContentClick += dgvUrunler_CellContentClick;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(485, 500);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 14;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(616, 500);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(100, 34);
            btnSil.TabIndex = 15;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // lblSeciliId
            // 
            lblSeciliId.AutoSize = true;
            lblSeciliId.Location = new Point(743, 505);
            lblSeciliId.Name = "lblSeciliId";
            lblSeciliId.Size = new Size(22, 25);
            lblSeciliId.TabIndex = 16;
            lblSeciliId.Text = "0";
            lblSeciliId.Visible = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(485, 457);
            label7.Name = "label7";
            label7.Size = new Size(231, 25);
            label7.TabIndex = 17;
            label7.Text = "Ürün Ara (Ad veya Barkod) :";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(743, 451);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 18;
            txtAra.TextChanged += txtAra_TextChanged;
            // 
            // UrunlerForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1061, 660);
            Controls.Add(txtAra);
            Controls.Add(label7);
            Controls.Add(lblSeciliId);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(dgvUrunler);
            Controls.Add(btnEkle);
            Controls.Add(txtSatisFiyati);
            Controls.Add(txtAlisFiyati);
            Controls.Add(txtStok);
            Controls.Add(txtKategori);
            Controls.Add(txtUrunAdi);
            Controls.Add(txtBarkod);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "UrunlerForm";
            Text = "UrunlerForm";
            Load += UrunlerForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtBarkod;
        private TextBox txtUrunAdi;
        private TextBox txtKategori;
        private TextBox txtStok;
        private TextBox txtAlisFiyati;
        private TextBox txtSatisFiyati;
        private Button btnEkle;
        private DataGridView dgvUrunler;
        private Button btnGuncelle;
        private Button btnSil;
        private Label lblSeciliId;
        private Label label7;
        private TextBox txtAra;
    }
}