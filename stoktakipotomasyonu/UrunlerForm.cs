using System;
using System.Data;
using System.Drawing;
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

        // Stoğu 5 ve altında olan satırları kırmızı renkle vurgular
        private void KritikStokBoyama()
        {
            foreach (DataGridViewRow satir in dgvUrunler.Rows)
            {
                if (satir.Cells["Stok"].Value != null && satir.Cells["Stok"].Value != DBNull.Value)
                {
                    int stok = Convert.ToInt32(satir.Cells["Stok"].Value);
                    if (stok <= 5)
                    {
                        satir.DefaultCellStyle.BackColor = Color.LightCoral;
                        satir.DefaultCellStyle.ForeColor = Color.White;
                    }
                    else
                    {
                        satir.DefaultCellStyle.BackColor = Color.White;
                        satir.DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
            }
        }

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

                KritikStokBoyama(); // <-- İpucunda bahsedilen satır tam olarak buraya eklendi
            }
            catch (Exception hata)
            {
                MessageBox.Show("Listeleme hatası: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KutulariTemizle()
        {
            lblSeciliId.Text = "0";
            txtBarkod.Clear();
            txtUrunAdi.Clear();
            txtKategori.Clear();
            txtStok.Clear();
            txtAlisFiyati.Clear();
            txtSatisFiyati.Clear();
        }

        private void UrunlerForm_Load(object sender, EventArgs e)
        {
            UrunleriListele();
        }

        // YENİ ÜRÜN EKLEME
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
                KutulariTemizle();
                UrunleriListele();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Ekleme hatası: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // TABLODAN SATIR SEÇİLDİĞİNDE BİLGİLERİ KUTULARA AKTARMA
        private void dgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvUrunler.Rows[e.RowIndex];

                lblSeciliId.Text = satir.Cells["ID"].Value.ToString();
                txtBarkod.Text = satir.Cells["Barkod"].Value.ToString();
                txtUrunAdi.Text = satir.Cells["Ürün Adı"].Value.ToString();
                txtKategori.Text = satir.Cells["Kategori"].Value.ToString();
                txtStok.Text = satir.Cells["Stok"].Value.ToString();
                txtAlisFiyati.Text = satir.Cells["Alış Fiyatı"].Value.ToString();
                txtSatisFiyati.Text = satir.Cells["Satış Fiyatı"].Value.ToString();
            }
        }

        // SEÇİLİ ÜRÜNÜ GÜNCELLEME
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (lblSeciliId.Text == "0")
            {
                MessageBox.Show("Lütfen önce tablodan güncellenecek bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                MySqlConnection baglanti = vb.BaglantiGetir();
                baglanti.Open();

                string sorgu = "UPDATE urunler SET barkod=@barkod, urun_adi=@ad, kategori=@kategori, stok_adedi=@stok, alis_fiyati=@alis, satis_fiyati=@satis WHERE id=@id";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@id", Convert.ToInt32(lblSeciliId.Text));
                komut.Parameters.AddWithValue("@barkod", txtBarkod.Text.Trim());
                komut.Parameters.AddWithValue("@ad", txtUrunAdi.Text.Trim());
                komut.Parameters.AddWithValue("@kategori", txtKategori.Text.Trim());
                komut.Parameters.AddWithValue("@stok", Convert.ToInt32(txtStok.Text));
                komut.Parameters.AddWithValue("@alis", Convert.ToDecimal(txtAlisFiyati.Text));
                komut.Parameters.AddWithValue("@satis", Convert.ToDecimal(txtSatisFiyati.Text));

                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Ürün bilgileri güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KutulariTemizle();
                UrunleriListele();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Güncelleme hatası: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // SEÇİLİ ÜRÜNÜ SİLME
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (lblSeciliId.Text == "0")
            {
                MessageBox.Show("Lütfen önce tablodan silinecek bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(txtUrunAdi.Text + " adlı ürünü silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    MySqlConnection baglanti = vb.BaglantiGetir();
                    baglanti.Open();

                    string sorgu = "DELETE FROM urunler WHERE id=@id";
                    MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@id", Convert.ToInt32(lblSeciliId.Text));

                    komut.ExecuteNonQuery();
                    baglanti.Close();

                    MessageBox.Show("Ürün silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    KutulariTemizle();
                    UrunleriListele();
                }
                catch (Exception hata)
                {
                    MessageBox.Show("Silme hatası: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // CANLI ARAMA VE FİLTRELEME
        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection baglanti = vb.BaglantiGetir();
                baglanti.Open();

                string sorgu = "SELECT id AS 'ID', barkod AS 'Barkod', urun_adi AS 'Ürün Adı', kategori AS 'Kategori', stok_adedi AS 'Stok', alis_fiyati AS 'Alış Fiyatı', satis_fiyati AS 'Satış Fiyatı' FROM urunler WHERE urun_adi LIKE @aranan OR barkod LIKE @aranan";

                MySqlDataAdapter adaptor = new MySqlDataAdapter(sorgu, baglanti);
                adaptor.SelectCommand.Parameters.AddWithValue("@aranan", "%" + txtAra.Text.Trim() + "%");

                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);

                dgvUrunler.DataSource = tablo;
                baglanti.Close();

                KritikStokBoyama(); // <-- Arama yapıldığında da renklerin korunması için eklendi
            }
            catch (Exception hata)
            {
                MessageBox.Show("Arama hatası: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}