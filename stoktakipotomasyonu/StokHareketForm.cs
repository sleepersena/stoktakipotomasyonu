using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace stoktakipotomasyonu
{
    public partial class StokHareketForm : Form
    {
        public StokHareketForm()
        {
            InitializeComponent();
        }

        VeritabaniBaglantisi vb = new VeritabaniBaglantisi();

        // 1. Ürünleri ComboBox içine yükler
        private void UrunleriYukle()
        {
            try
            {
                MySqlConnection baglanti = vb.BaglantiGetir();
                baglanti.Open();

                string sorgu = "SELECT id, urun_adi FROM urunler";
                MySqlDataAdapter adaptor = new MySqlDataAdapter(sorgu, baglanti);
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);

                cmbUrunler.DisplayMember = "urun_adi";
                cmbUrunler.ValueMember = "id";
                cmbUrunler.DataSource = tablo;

                baglanti.Close();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Ürünler yüklenirken hata: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2. Yapılan tüm stok giriş/çıkış hareketlerini sağdaki tabloda listeler
        private void HareketleriListele()
        {
            try
            {
                MySqlConnection baglanti = vb.BaglantiGetir();
                baglanti.Open();

                string sorgu = "SELECT id AS 'ID', urun_adi AS 'Ürün Adı', islem_turu AS 'İşlem', miktar AS 'Miktar', tarih AS 'Tarih' FROM stok_hareketleri ORDER BY id DESC";
                MySqlDataAdapter adaptor = new MySqlDataAdapter(sorgu, baglanti);
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);

                dgvHareketler.DataSource = tablo;
                baglanti.Close();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hareketler listelenirken hata: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3. Seçilen ürünün güncel stoğunu ekrana yazar
        private void MevcutStokGetir()
        {
            if (cmbUrunler.SelectedValue == null || cmbUrunler.SelectedValue is DataRowView)
                return;

            try
            {
                MySqlConnection baglanti = vb.BaglantiGetir();
                baglanti.Open();

                string sorgu = "SELECT stok_adedi FROM urunler WHERE id = @id";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@id", Convert.ToInt32(cmbUrunler.SelectedValue));

                object sonuc = komut.ExecuteScalar();
                if (sonuc != null)
                {
                    lblMevcutStok.Text = sonuc.ToString();
                }

                baglanti.Close();
            }
            catch { }
        }

        private void StokHareketForm_Load(object sender, EventArgs e)
        {
            UrunleriYukle();
            HareketleriListele();
            if (cmbIslemTuru.Items.Count > 0)
                cmbIslemTuru.SelectedIndex = 0;
            MevcutStokGetir();
        }

        private void cmbUrunler_SelectedIndexChanged(object sender, EventArgs e)
        {
            MevcutStokGetir();
        }

        // 4. STOK GİRİŞ / ÇIKIŞ KAYDETME
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbUrunler.SelectedValue == null || string.IsNullOrWhiteSpace(txtMiktar.Text))
            {
                MessageBox.Show("Lütfen ürün seçin ve miktar girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtMiktar.Text, out int miktar) || miktar <= 0)
            {
                MessageBox.Show("Lütfen 0'dan büyük geçerli bir sayı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int urunId = Convert.ToInt32(cmbUrunler.SelectedValue);
            string urunAdi = cmbUrunler.Text;
            string islemTuru = cmbIslemTuru.Text.Trim();
            int mevcutStok = Convert.ToInt32(lblMevcutStok.Text);

            // Büyük/küçük harfe veya Türkçe karakter farkına takılmadan Giriş/Çıkış kontrolü
            bool girisMi = islemTuru.StartsWith("G", StringComparison.OrdinalIgnoreCase);

            // Eksi stoğa düşmeyi engelle
            if (!girisMi && miktar > mevcutStok)
            {
                MessageBox.Show("Yetersiz stok! Mevcut stoktan fazla çıkış yapılamaz.", "Stok Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                MySqlConnection baglanti = vb.BaglantiGetir();
                baglanti.Open();

                // A) Hareket geçmişi tablosuna kaydet
                string hareketSorgu = "INSERT INTO stok_hareketleri (urun_id, urun_adi, islem_turu, miktar) VALUES (@uid, @uad, @tur, @miktar)";
                MySqlCommand hareketKomut = new MySqlCommand(hareketSorgu, baglanti);
                hareketKomut.Parameters.AddWithValue("@uid", urunId);
                hareketKomut.Parameters.AddWithValue("@uad", urunAdi);
                hareketKomut.Parameters.AddWithValue("@tur", islemTuru);
                hareketKomut.Parameters.AddWithValue("@miktar", miktar);
                hareketKomut.ExecuteNonQuery();

                // B) Ana ürünler tablosundaki stok adedini güncelle
                string stokSorgu = girisMi
                    ? "UPDATE urunler SET stok_adedi = stok_adedi + @miktar WHERE id = @uid"
                    : "UPDATE urunler SET stok_adedi = stok_adedi - @miktar WHERE id = @uid";

                MySqlCommand stokKomut = new MySqlCommand(stokSorgu, baglanti);
                stokKomut.Parameters.AddWithValue("@miktar", miktar);
                stokKomut.Parameters.AddWithValue("@uid", urunId);
                stokKomut.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Stok hareketi başarıyla kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtMiktar.Clear();
                MevcutStokGetir();
                HareketleriListele();
            }
            catch (Exception hata)
            {
                MessageBox.Show("İşlem hatası: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}