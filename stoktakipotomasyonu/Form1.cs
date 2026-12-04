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

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection baglanti = vb.BaglantiGetir();
                baglanti.Open();
                MessageBox.Show("MySQL veritabanına başarıyla bağlanıldı!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                baglanti.Close();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Bağlantı hatası: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}