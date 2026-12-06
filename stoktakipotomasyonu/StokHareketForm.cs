using System;
using System.Data;
using System.IO;
using System.Text;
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

            bool girisMi = islemTuru.StartsWith("G", StringComparison.OrdinalIgnoreCase);

            if (!girisMi && miktar > mevcutStok)
            {
                MessageBox.Show("Yetersiz stok! Mevcut stoktan fazla çıkış yapılamaz.", "Stok Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                MySqlConnection baglanti = vb.BaglantiGetir();
                baglanti.Open();

                string hareketSorgu = "INSERT INTO stok_hareketleri (urun_id, urun_adi, islem_turu, miktar) VALUES (@uid, @uad, @tur, @miktar)";
                MySqlCommand hareketKomut = new MySqlCommand(hareketSorgu, baglanti);
                hareketKomut.Parameters.AddWithValue("@uid", urunId);
                hareketKomut.Parameters.AddWithValue("@uad", urunAdi);
                hareketKomut.Parameters.AddWithValue("@tur", islemTuru);
                hareketKomut.Parameters.AddWithValue("@miktar", miktar);
                hareketKomut.ExecuteNonQuery();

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

        // 5. İKİ TARİH ARASI FİLTRELEME
        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection baglanti = vb.BaglantiGetir();
                baglanti.Open();

                string sorgu = "SELECT id AS 'ID', urun_adi AS 'Ürün Adı', islem_turu AS 'İşlem', miktar AS 'Miktar', tarih AS 'Tarih' FROM stok_hareketleri WHERE tarih BETWEEN @baslangic AND @bitis ORDER BY id DESC";
                MySqlDataAdapter adaptor = new MySqlDataAdapter(sorgu, baglanti);

                // Başlangıç gününün 00:00:00 anından, bitiş gününün 23:59:59 anına kadar kapsar
                adaptor.SelectCommand.Parameters.AddWithValue("@baslangic", dtpBaslangic.Value.Date);
                adaptor.SelectCommand.Parameters.AddWithValue("@bitis", dtpBitis.Value.Date.AddDays(1).AddSeconds(-1));

                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);

                dgvHareketler.DataSource = tablo;
                baglanti.Close();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Filtreleme hatası: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 6. TABLOYU EXCEL (CSV) DOSYASI OLARAK DIŞA AKTARMA
        private void btnExcelAktar_Click(object sender, EventArgs e)
        {
            if (dgvHareketler.Rows.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak kayıt bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog kaydetPenceresi = new SaveFileDialog();
            kaydetPenceresi.Filter = "Excel Dosyası (*.csv)|*.csv";
            kaydetPenceresi.FileName = "Stok_Hareket_Raporu_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";

            if (kaydetPenceresi.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();

                    // Sütun başlıklarını yaz (Türkiye Excel uyumu için noktalı virgül ';' kullanılır)
                    for (int i = 0; i < dgvHareketler.Columns.Count; i++)
                    {
                        sb.Append(dgvHareketler.Columns[i].HeaderText);
                        if (i < dgvHareketler.Columns.Count - 1)
                            sb.Append(";");
                    }
                    sb.AppendLine();

                    // Satır verilerini yaz
                    foreach (DataGridViewRow satir in dgvHareketler.Rows)
                    {
                        if (!satir.IsNewRow)
                        {
                            for (int i = 0; i < dgvHareketler.Columns.Count; i++)
                            {
                                sb.Append(satir.Cells[i].Value?.ToString());
                                if (i < dgvHareketler.Columns.Count - 1)
                                    sb.Append(";");
                            }
                            sb.AppendLine();
                        }
                    }

                    // Türkçe karakterlerin (ş, ğ, ü, ö, ç, İ) Excel'de bozulmaması için UTF8 BOM ile kaydet
                    File.WriteAllText(kaydetPenceresi.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Rapor başarıyla Excel dosyası olarak kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception hata)
                {
                    MessageBox.Show("Dışa aktarma hatası: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}