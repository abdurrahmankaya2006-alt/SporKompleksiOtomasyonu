namespace otomasyon
{
    // Giriş yapan kullanıcının bilgisi. Giriş ekranı doldurur, diğer ekranlar okur.
    public static class Oturum
    {
        public static string KullaniciAdi = "";
        public static string Rol = "";
        public static int AntrenorId = 0;

        // Antrenör girişinde sorguya eklenir: sadece kendi üyeleri görünür. Diğer rollerde boştur.
        public static string UyeFiltre(string tablo)
        {
            if (Rol != "Antrenor") return "";
            return " AND " + tablo + ".UyeId IN (SELECT UyeId FROM UyeAntrenorler WHERE AntrenorId = " + AntrenorId + ")";
        }
    }
}
