using MySql.Data.MySqlClient;

namespace stoktakipotomasyonu
{
    public class VeritabaniBaglantisi
    {
        private string baglantiAdresi = "Server=localhost;Database=stok_takip;Uid=root;Pwd=;";

        public MySqlConnection BaglantiGetir()
        {
            return new MySqlConnection(baglantiAdresi);
        }
    }
} 