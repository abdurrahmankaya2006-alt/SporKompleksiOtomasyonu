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

            Calistir(@"CREATE TABLE IF NOT EXISTS Paketler (
                PaketId INTEGER PRIMARY KEY AUTOINCREMENT,
                Ad TEXT NOT NULL UNIQUE,
                SureAy INTEGER NOT NULL,
                Fiyat REAL NOT NULL
            );");

            Calistir(@"CREATE TABLE IF NOT EXISTS Uyelikler (
                UyelikId INTEGER PRIMARY KEY AUTOINCREMENT,
                UyeId INTEGER NOT NULL,
                PaketId INTEGER NOT NULL,
                Baslangic TEXT NOT NULL,
                Bitis TEXT NOT NULL,
                FOREIGN KEY (UyeId) REFERENCES Uyeler(UyeId),
                FOREIGN KEY (PaketId) REFERENCES Paketler(PaketId)
            );");

            Calistir(@"CREATE TABLE IF NOT EXISTS Yoklamalar (
                YoklamaId INTEGER PRIMARY KEY AUTOINCREMENT,
                UyeId INTEGER NOT NULL,
                GirisZamani TEXT NOT NULL,
                FOREIGN KEY (UyeId) REFERENCES Uyeler(UyeId)
            );");

            Calistir(@"CREATE TABLE IF NOT EXISTS Urunler (
                UrunId INTEGER PRIMARY KEY AUTOINCREMENT,
                Ad TEXT NOT NULL UNIQUE,
                Kategori TEXT NOT NULL,
                Fiyat REAL NOT NULL,
                Stok INTEGER NOT NULL
            );");

            Calistir(@"CREATE TABLE IF NOT EXISTS Satislar (
                SatisId INTEGER PRIMARY KEY AUTOINCREMENT,
                UrunId INTEGER NOT NULL,
                Adet INTEGER NOT NULL,
                BirimFiyat REAL NOT NULL,
                Toplam REAL NOT NULL,
                OdemeTuru TEXT,
                Tarih TEXT NOT NULL,
                FOREIGN KEY (UrunId) REFERENCES Urunler(UrunId)
            );");

            Calistir(@"CREATE TABLE IF NOT EXISTS Olcumler (
                OlcumId INTEGER PRIMARY KEY AUTOINCREMENT,
                UyeId INTEGER NOT NULL,
                Tarih TEXT NOT NULL,
                BoyCm REAL NOT NULL,
                KiloKg REAL NOT NULL,
                YagOrani REAL,
                Bmi REAL NOT NULL,
                Aciklama TEXT,
                FOREIGN KEY (UyeId) REFERENCES Uyeler(UyeId)
            );");

            Calistir(@"CREATE TABLE IF NOT EXISTS Antrenorler (
                AntrenorId INTEGER PRIMARY KEY AUTOINCREMENT,
                AdSoyad TEXT NOT NULL,
                Telefon TEXT,
                Uzmanlik TEXT,
                Ucret REAL
            );");

            Calistir(@"CREATE TABLE IF NOT EXISTS UyeAntrenorler (
                UyeId INTEGER PRIMARY KEY,
                AntrenorId INTEGER NOT NULL,
                FOREIGN KEY (UyeId) REFERENCES Uyeler(UyeId),
                FOREIGN KEY (AntrenorId) REFERENCES Antrenorler(AntrenorId)
            );");

            Calistir(@"CREATE TABLE IF NOT EXISTS AntrenmanProgramlari (
                ProgramId INTEGER PRIMARY KEY AUTOINCREMENT,
                UyeId INTEGER NOT NULL,
                AntrenorId INTEGER,
                Gun TEXT NOT NULL,
                Hareket TEXT NOT NULL,
                SetSayisi INTEGER NOT NULL,
                Tekrar INTEGER NOT NULL,
                FOREIGN KEY (UyeId) REFERENCES Uyeler(UyeId),
                FOREIGN KEY (AntrenorId) REFERENCES Antrenorler(AntrenorId)
            );");

            Calistir(@"CREATE TABLE IF NOT EXISTS Dersler (
                DersId INTEGER PRIMARY KEY AUTOINCREMENT,
                Ad TEXT NOT NULL,
                AntrenorId INTEGER,
                Gun TEXT NOT NULL,
                Saat TEXT NOT NULL,
                Kontenjan INTEGER NOT NULL,
                FOREIGN KEY (AntrenorId) REFERENCES Antrenorler(AntrenorId)
            );");

            Calistir(@"CREATE TABLE IF NOT EXISTS Rezervasyonlar (
                RezervasyonId INTEGER PRIMARY KEY AUTOINCREMENT,
                DersId INTEGER NOT NULL,
                UyeId INTEGER NOT NULL,
                Tarih TEXT NOT NULL,
                UNIQUE (DersId, UyeId, Tarih),
                FOREIGN KEY (DersId) REFERENCES Dersler(DersId),
                FOREIGN KEY (UyeId) REFERENCES Uyeler(UyeId)
            );");

            // Odemeler tablosu eski kurulumdaysa yeni sütunları ekler (veri silinmez).
            SutunYoksaEkle("Odemeler", "PaketAd", "TEXT");
            SutunYoksaEkle("Odemeler", "OdemeTuru", "TEXT");
            SutunYoksaEkle("Odemeler", "IndirimYuzde", "REAL");
            SutunYoksaEkle("Paketler", "Aktif", "INTEGER NOT NULL DEFAULT 1");
            SutunYoksaEkle("Satislar", "FisNo", "INTEGER");
            SutunYoksaEkle("Kullanicilar", "AntrenorId", "INTEGER");
            SutunYoksaEkle("Yoklamalar", "CikisZamani", "TEXT");

            // Üyelere kart numarası: kart okutunca yoklama otomatik girer / çıkar.
            bool kartSutunuYeni = SutunYoksaEkle("Uyeler", "KartNo", "TEXT");
            Calistir("CREATE UNIQUE INDEX IF NOT EXISTS ux_uyeler_kartno ON Uyeler(KartNo) WHERE KartNo IS NOT NULL");
            if (kartSutunuYeni)
            {
                // Sütun yeni eklendiyse mevcut üyelere örnek kart numarası verilir (TG0001, TG0002 ...)
                Calistir("UPDATE Uyeler SET KartNo = 'TG' || substr('0000' || UyeId, -4) WHERE KartNo IS NULL");
            }

            // Hazır paketler (tablo boşsa eklenir)
            var paketSayisi = Sorgula("SELECT COUNT(*) FROM Paketler");
            if (Convert.ToInt32(paketSayisi.Rows[0][0]) == 0)
            {
                PaketEkle("Aylık", 1, 1500);
                PaketEkle("3 Aylık", 3, 4000);
                PaketEkle("6 Aylık", 6, 7500);
                PaketEkle("Yıllık", 12, 13000);
            }

            // Örnek ürünler (tablo boşsa eklenir)
            var urunSayisi = Sorgula("SELECT COUNT(*) FROM Urunler");
            if (Convert.ToInt32(urunSayisi.Rows[0][0]) == 0)
            {
                UrunEkle("Su 0,5 L", "İçecek", 15, 50);
                UrunEkle("Enerji İçeceği", "İçecek", 60, 30);
                UrunEkle("Protein Bar", "Yiyecek", 75, 40);
                UrunEkle("Whey Protein 900 g", "Takviye", 1450, 10);
                UrunEkle("Kreatin 300 g", "Takviye", 800, 8);
                UrunEkle("BCAA 400 g", "Takviye", 650, 4);
                UrunEkle("Spor Havlusu", "Aksesuar", 150, 12);
                UrunEkle("Shaker", "Aksesuar", 120, 15);
            }

            KullaniciYoksaEkle("admin", "admin123", "Admin");
            KullaniciYoksaEkle("resepsiyon", "resepsiyon123", "Resepsiyon");
            AntrenorKullanicisiHazirla();
        }

        // Hiç antrenör hesabı yoksa demo hesap: antrenor / antrenor123, ilk antrenöre bağlanır (antrenör kaydı varsa).
        private static void AntrenorKullanicisiHazirla()
        {
            var mevcut = Sorgula("SELECT COUNT(*) FROM Kullanicilar WHERE Rol='Antrenor'");
            if (Convert.ToInt32(mevcut.Rows[0][0]) > 0) return;
            var ilk = Sorgula("SELECT AntrenorId FROM Antrenorler ORDER BY AntrenorId LIMIT 1");
            if (ilk.Rows.Count == 0) return;
            Calistir("INSERT INTO Kullanicilar (KullaniciAdi, SifreHash, Rol, AntrenorId) VALUES ('antrenor', @s, 'Antrenor', @a)",
                new SQLiteParameter("@s", Hashle("antrenor123")),
                new SQLiteParameter("@a", Convert.ToInt32(ilk.Rows[0][0])));
        }

        private static void UrunEkle(string ad, string kategori, double fiyat, int stok)
        {
            Calistir("INSERT INTO Urunler (Ad, Kategori, Fiyat, Stok) VALUES (@a, @k, @f, @s)",
                new SQLiteParameter("@a", ad),
                new SQLiteParameter("@k", kategori),
                new SQLiteParameter("@f", fiyat),
                new SQLiteParameter("@s", stok));
        }

        private static void PaketEkle(string ad, int sureAy, double fiyat)
        {
            Calistir("INSERT INTO Paketler (Ad, SureAy, Fiyat) VALUES (@a, @s, @f)",
                new SQLiteParameter("@a", ad),
                new SQLiteParameter("@s", sureAy),
                new SQLiteParameter("@f", fiyat));
        }

        private static void KullaniciYoksaEkle(string kadi, string sifre, string rol)
        {
            var sonuc = Sorgula("SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi=@k",
                new SQLiteParameter("@k", kadi));
            if (Convert.ToInt32(sonuc.Rows[0][0]) == 0)
            {
                Calistir("INSERT INTO Kullanicilar (KullaniciAdi, SifreHash, Rol) VALUES (@k, @s, @r)",
                    new SQLiteParameter("@k", kadi),
                    new SQLiteParameter("@s", Hashle(sifre)),
                    new SQLiteParameter("@r", rol));
            }
        }

        private static bool SutunYoksaEkle(string tablo, string sutun, string tur)
        {
            DataTable bilgi = Sorgula("PRAGMA table_info(" + tablo + ")");
            foreach (DataRow satir in bilgi.Rows)
            {
                if (string.Equals(Convert.ToString(satir["name"]), sutun, StringComparison.OrdinalIgnoreCase))
                    return false;
            }
            Calistir("ALTER TABLE " + tablo + " ADD COLUMN " + sutun + " " + tur);
            return true;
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
