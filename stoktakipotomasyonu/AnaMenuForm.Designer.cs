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
            btnStokHareket.Location = new Point(34, 131);
            btnStokHareket.Name = "btnStokHareket";
            btnStokHareket.Size = new Size(158, 34);
            btnStokHareket.TabIndex = 2;
            btnStokHareket.Text = "Stok Giriş / Çıkış";
            btnStokHareket.UseVisualStyleBackColor = true;
            btnStokHareket.Click += btnStokHareket_Click;
            // 
            // btnCikis
            // 
            btnCikis.Location = new Point(34, 183);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(158, 34);
            btnCikis.TabIndex = 3;
            btnCikis.Text = "Çıkış Yap";
            btnCikis.UseVisualStyleBackColor = true;
            btnCikis.Click += btnCikis_Click;
            // 
            // AnaMenuForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCikis);
            Controls.Add(btnStokHareket);
            Controls.Add(btnUrunler);
            Controls.Add(label1);
            Name = "AnaMenuForm";
            Text = "AnaMenuForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnUrunler;
        private Button btnStokHareket;
        private Button btnCikis;
    }
}