using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace otomasyon
{
    public static class Veritabani
    {
        private static readonly string DosyaYolu =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tora.db");

        private static readonly string BaglantiMetni =
            "Data Source=" + DosyaYolu + ";Version=3;";

        public static SQLiteConnection BaglantiAc()
        {
            var baglanti = new SQLiteConnection(BaglantiMetni);
            baglanti.Open();
            return baglanti;
        }

        public static void Hazirla()
        {
            if (!File.Exists(DosyaYolu))
                SQLiteConnection.CreateFile(DosyaYolu);

            Calistir(@"CREATE TABLE IF NOT EXISTS Uyeler (
                UyeId INTEGER PRIMARY KEY AUTOINCREMENT,
                AdSoyad TEXT NOT NULL,
                Telefon TEXT,
                DogumTarihi TEXT NOT NULL,
                Cinsiyet TEXT,
                AylikTutar REAL,
                Zamanlama TEXT
            );");

            Calistir(@"CREATE TABLE IF NOT EXISTS Kullanicilar (
                KullaniciId INTEGER PRIMARY KEY AUTOINCREMENT,
                KullaniciAdi TEXT NOT NULL UNIQUE,
                SifreHash TEXT NOT NULL,
                Rol TEXT NOT NULL
            );");

            Calistir(@"CREATE TABLE IF NOT EXISTS Odemeler (
                OdemeId INTEGER PRIMARY KEY AUTOINCREMENT,
                UyeId INTEGER NOT NULL,
                Tarih TEXT NOT NULL,
                Tutar REAL NOT NULL,
                FOREIGN KEY (UyeId) REFERENCES Uyeler(UyeId)
            );");

            var sayi = Sorgula("SELECT COUNT(*) FROM Kullanicilar");
            if (Convert.ToInt32(sayi.Rows[0][0]) == 0)
            {
                Calistir("INSERT INTO Kullanicilar (KullaniciAdi, SifreHash, Rol) VALUES (@k, @s, @r)",
                    new SQLiteParameter("@k", "admin"),
                    new SQLiteParameter("@s", Hashle("admin123")),
                    new SQLiteParameter("@r", "Admin"));
            }
        }

        public static int Calistir(string sql, params SQLiteParameter[] parametreler)
        {
            using (var baglanti = BaglantiAc())
            using (var komut = new SQLiteCommand(sql, baglanti))
            {
                komut.Parameters.AddRange(parametreler);
                return komut.ExecuteNonQuery();
            }
        }

        public static DataTable Sorgula(string sql, params SQLiteParameter[] parametreler)
        {
            using (var baglanti = BaglantiAc())
            using (var komut = new SQLiteCommand(sql, baglanti))
            {
                komut.Parameters.AddRange(parametreler);
                var tablo = new DataTable();
                using (var adaptor = new SQLiteDataAdapter(komut))
                {
                    adaptor.Fill(tablo);
                }
                return tablo;
            }
        }

        public static string Hashle(string metin)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var bayt = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(metin));
                return BitConverter.ToString(bayt).Replace("-", "");
            }
        }
    }
}