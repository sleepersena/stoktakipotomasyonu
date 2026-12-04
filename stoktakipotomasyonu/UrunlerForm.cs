using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace stoktakipotomasyonu
{
    public partial class UrunlerForm : Form
    {
        public UrunlerForm()
        {
            InitializeComponent();
        }

        VeritabaniBaglantisi vb = new VeritabaniBaglantisi();

        // Veritabanındaki tüm ürünleri DataGridView içine çeken metot
        private void UrunleriListele()
        {
            try
            {
                MySqlConnection baglanti = vb.BaglantiGetir();
                baglanti.Open();

                string sorgu = "SELECT id AS 'ID', barkod AS 'Barkod', urun_adi AS 'Ürün Adı', kategori AS 'Kategori', stok_adedi AS 'Stok', alis_fiyati AS 'Alış Fiyatı', satis_fiyati AS 'Satış Fiyatı' FROM urunler";
                MySqlDataAdapter adaptor = new MySqlDataAdapter(sorgu, baglanti);
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);

                dgvUrunler.DataSource = tablo;
                baglanti.Close();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Listeleme hatası: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Form ilk açıldığında ürünleri otomatik listele
        private void UrunlerForm_Load(object sender, EventArgs e)
        {
            UrunleriListele();
        }

        // Yeni ürün kaydetme butonu
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBarkod.Text) || string.IsNullOrWhiteSpace(txtUrunAdi.Text))
            {
                MessageBox.Show("Barkod ve Ürün Adı alanları boş bırakılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                MySqlConnection baglanti = vb.BaglantiGetir();
                baglanti.Open();

                string sorgu = "INSERT INTO urunler (barkod, urun_adi, kategori, stok_adedi, alis_fiyati, satis_fiyati) VALUES (@barkod, @ad, @kategori, @stok, @alis, @satis)";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@barkod", txtBarkod.Text.Trim());
                komut.Parameters.AddWithValue("@ad", txtUrunAdi.Text.Trim());
                komut.Parameters.AddWithValue("@kategori", txtKategori.Text.Trim());
                komut.Parameters.AddWithValue("@stok", Convert.ToInt32(txtStok.Text));
                komut.Parameters.AddWithValue("@alis", Convert.ToDecimal(txtAlisFiyati.Text));
                komut.Parameters.AddWithValue("@satis", Convert.ToDecimal(txtSatisFiyati.Text));

                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Ürün başarıyla eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Kutucukları temizle ve tabloyu yenile
                txtBarkod.Clear();
                txtUrunAdi.Clear();
                txtKategori.Clear();
                txtStok.Clear();
                txtAlisFiyati.Clear();
                txtSatisFiyati.Clear();
                UrunleriListele();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Ekleme hatası: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}