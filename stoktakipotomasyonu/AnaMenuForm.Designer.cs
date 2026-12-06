namespace stoktakipotomasyonu
{
    partial class AnaMenuForm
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
            btnUrunler = new Button();
            btnStokHareket = new Button();
            btnCikis = new Button();
            label2 = new Label();
            lblToplamCesit = new Label();
            label3 = new Label();
            lblToplamStok = new Label();
            label4 = new Label();
            lblKritikStok = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 29);
            label1.Name = "label1";
            label1.Size = new Size(339, 25);
            label1.TabIndex = 0;
            label1.Text = "STOK TAKİP OTOMASYONU - ANA MENÜ";
            // 
            // btnUrunler
            // 
            btnUrunler.Location = new Point(34, 77);
            btnUrunler.Name = "btnUrunler";
            btnUrunler.Size = new Size(158, 34);
            btnUrunler.TabIndex = 1;
            btnUrunler.Text = "Ürün İşlemleri";
            btnUrunler.UseVisualStyleBackColor = true;
            btnUrunler.Click += btnUrunler_Click;
            // 
            // btnStokHareket
            // 
            btnStokHareket.Location = new Point(232, 77);
            btnStokHareket.Name = "btnStokHareket";
            btnStokHareket.Size = new Size(158, 34);
            btnStokHareket.TabIndex = 2;
            btnStokHareket.Text = "Stok Giriş / Çıkış";
            btnStokHareket.UseVisualStyleBackColor = true;
            btnStokHareket.Click += btnStokHareket_Click;
            // 
            // btnCikis
            // 
            btnCikis.Location = new Point(415, 77);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(158, 34);
            btnCikis.TabIndex = 3;
            btnCikis.Text = "Çıkış Yap";
            btnCikis.UseVisualStyleBackColor = true;
            btnCikis.Click += btnCikis_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 166);
            label2.Name = "label2";
            label2.Size = new Size(174, 25);
            label2.TabIndex = 4;
            label2.Text = "Toplam Ürün Çeşidi :";
            // 
            // lblToplamCesit
            // 
            lblToplamCesit.AutoSize = true;
            lblToplamCesit.Location = new Point(225, 168);
            lblToplamCesit.Name = "lblToplamCesit";
            lblToplamCesit.Size = new Size(22, 25);
            lblToplamCesit.TabIndex = 5;
            lblToplamCesit.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 219);
            label3.Name = "label3";
            label3.Size = new Size(204, 25);
            label3.TabIndex = 6;
            label3.Text = "Depodaki Toplam Ürün :";
            // 
            // lblToplamStok
            // 
            lblToplamStok.AutoSize = true;
            lblToplamStok.Location = new Point(255, 219);
            lblToplamStok.Name = "lblToplamStok";
            lblToplamStok.Size = new Size(22, 25);
            lblToplamStok.TabIndex = 7;
            lblToplamStok.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 271);
            label4.Name = "label4";
            label4.Size = new Size(149, 25);
            label4.TabIndex = 8;
            label4.Text = "Kritik Stok (<=5) :";
            // 
            // lblKritikStok
            // 
            lblKritikStok.AutoSize = true;
            lblKritikStok.Location = new Point(194, 274);
            lblKritikStok.Name = "lblKritikStok";
            lblKritikStok.Size = new Size(22, 25);
            lblKritikStok.TabIndex = 9;
            lblKritikStok.Text = "0";
            // 
            // AnaMenuForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblKritikStok);
            Controls.Add(label4);
            Controls.Add(lblToplamStok);
            Controls.Add(label3);
            Controls.Add(lblToplamCesit);
            Controls.Add(label2);
            Controls.Add(btnCikis);
            Controls.Add(btnStokHareket);
            Controls.Add(btnUrunler);
            Controls.Add(label1);
            Name = "AnaMenuForm";
            Text = "AnaMenuForm";
            Load += AnaMenuForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnUrunler;
        private Button btnStokHareket;
        private Button btnCikis;
        private Label label2;
        private Label lblToplamCesit;
        private Label label3;
        private Label lblToplamStok;
        private Label label4;
        private Label lblKritikStok;
    }
}