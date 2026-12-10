namespace Projem
{
    internal static class GirisLog
    {
        public static int personelId { get; private set; }
        public static string Ad { get; private set; } = "";
        public static string Soyad { get; private set; } = "";
        public static string KullaniciAdi { get; private set; } = "";
        public static string Rol { get; private set; } = "";
        public static DateTime GirisZamani { get; private set; }
        public static int LogId { get; set; }

        public static string AdSoyad => Ad + " " + Soyad;

        public static void Baslat(int id, string ad, string soyad, string kullaniciAdi, string rol)
        {
            personelId = id;
            Ad = ad;
            Soyad = soyad;
            KullaniciAdi = kullaniciAdi;
            Rol = rol;
            GirisZamani = DateTime.Now;
        }

        public static void Kapat()
        {
            personelId = 0;
            Ad = Soyad = KullaniciAdi = Rol = "";
            LogId = 0;
        }
    }
}
