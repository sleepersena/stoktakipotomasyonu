using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace stoktakipotomasyonu
{
    public partial class AnaMenuForm : Form
    {
        public AnaMenuForm()
        {
            InitializeComponent();
        }

        VeritabaniBaglantisi vb = new VeritabaniBaglantisi();

        // Veritabanından özet istatistikleri çekip etiketlere yazar
        private void IstatistikleriGuncelle()
        {
            try
            {
                MySqlConnection baglanti = vb.BaglantiGetir();
                baglanti.Open();

                // 1. Toplam ürün çeşidi sayısı
                MySqlCommand komut1 = new MySqlCommand("SELECT COUNT(*) FROM urunler", baglanti);
                lblToplamCesit.Text = komut1.ExecuteScalar().ToString();

                // 2. Depodaki toplam ürün adedi (Hiç ürün yoksa 0 döner)
                MySqlCommand komut2 = new MySqlCommand("SELECT IFNULL(SUM(stok_adedi), 0) FROM urunler", baglanti);
                lblToplamStok.Text = komut2.ExecuteScalar().ToString();

                // 3. Stoğu 5 ve altında olan kritik ürün sayısı
                MySqlCommand komut3 = new MySqlCommand("SELECT COUNT(*) FROM urunler WHERE stok_adedi <= 5", baglanti);
                lblKritikStok.Text = komut3.ExecuteScalar().ToString();

                baglanti.Close();
            }
            catch (Exception hata)
            {
                MessageBox.Show("İstatistik hatası: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AnaMenuForm_Load(object sender, EventArgs e)
        {
            IstatistikleriGuncelle();
        }

        private void btnUrunler_Click(object sender, EventArgs e)
        {
            UrunlerForm urunForm = new UrunlerForm();
            urunForm.ShowDialog();
            IstatistikleriGuncelle(); // Ürünler penceresi kapanınca sayıları yenile
        }

        private void btnStokHareket_Click(object sender, EventArgs e)
        {
            StokHareketForm stokForm = new StokHareketForm();
            stokForm.ShowDialog();
            IstatistikleriGuncelle(); // Stok hareketi penceresi kapanınca sayıları yenile
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show("Programdan çıkmak istediğinize emin misiniz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void AnaMenuForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}