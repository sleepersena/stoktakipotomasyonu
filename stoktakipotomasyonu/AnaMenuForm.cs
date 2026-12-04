using System;
using System.Windows.Forms;

namespace stoktakipotomasyonu
{
    public partial class AnaMenuForm : Form
    {
        public AnaMenuForm()
        {
            InitializeComponent();
        }

        // 1. Ürün İşlemleri Formunu Açar
        private void btnUrunler_Click(object sender, EventArgs e)
        {
            UrunlerForm urunForm = new UrunlerForm();
            urunForm.ShowDialog(); // ShowDialog, alt pencere kapanmadan ana menüye tıklanmasını engeller
        }

        // 2. Stok Hareketleri Formunu Açar
        private void btnStokHareket_Click(object sender, EventArgs e)
        {
            StokHareketForm stokForm = new StokHareketForm();
            stokForm.ShowDialog();
        }

        // 3. Uygulamayı Tamamen Kapatır
        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show("Programdan çıkmak istediğinize emin misiniz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Sağ üstteki X (Kapat) tuşuna basılırsa arka planda gizli kalan Form1'i de kapatır
        private void AnaMenuForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}