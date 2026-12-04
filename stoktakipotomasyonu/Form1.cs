using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace stoktakipotomasyonu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        VeritabaniBaglantisi vb = new VeritabaniBaglantisi();

        private void btnGiris_Click(object sender, EventArgs e)
        {
            // 1. Kutuların boş bırakılıp bırakılmadığını kontrol et
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre alanlarını doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                MySqlConnection baglanti = vb.BaglantiGetir();
                baglanti.Open();

                // 2. Veritabanında bu kullanıcı adı ve şifreye sahip biri var mı sorgula
                string sorgu = "SELECT * FROM kullanicilar WHERE kullanici_adi = @kadi AND sifre = @sifre";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@kadi", txtKullaniciAdi.Text.Trim());
                komut.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());

                MySqlDataReader okuyucu = komut.ExecuteReader();

                if (okuyucu.Read())
                {
                    // Giriş başarılıysa AnaMenuForm'u aç ve giriş ekranını gizle
                    AnaMenuForm anaMenu = new AnaMenuForm();
                    anaMenu.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                baglanti.Close();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Bir hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}