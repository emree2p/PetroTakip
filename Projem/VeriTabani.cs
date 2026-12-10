using System.Data.SqlTypes;
using System.Diagnostics.Eventing.Reader;
using System.Runtime.CompilerServices;

namespace Projem
{
    internal class VeriTabani
    {
        public static string Baglanti =
        @"Server=localhost;Database=PetroTakip;Integrated Security=True;TrustServerCertificate=True;";

        private static readonly HttpClient http = new HttpClient();

        public static async Task FiyatGuncelle()
        {
            string il = "Konya";
            string url = "https://guncelakaryakitfiyatlari.com/veri/iller.csv";

            string csv = await http.GetStringAsync(url);
            string[] satirlar = csv.Split('\n');

            foreach (string satir in satirlar.Skip(1))
            {
                string[] s = satir.Trim().Split(',');
                if (s.Length < 9 || !s[1].Equals(il, StringComparison.OrdinalIgnoreCase))
                    continue;

                decimal benzin = decimal.Parse(s[2], CultureInfo.InvariantCulture);
                decimal motorin = decimal.Parse(s[3], CultureInfo.InvariantCulture);
                decimal lpg = decimal.Parse(s[4], CultureInfo.InvariantCulture);

                using (SqlConnection con = new SqlConnection(Baglanti))
                {
                    con.Open();
                    FiyatYaz(con, "Benzin 95", benzin);
                    FiyatYaz(con, "Motorin", motorin);
                    FiyatYaz(con, "LPG", lpg);
                }
                break;
            }
        }

        public static void FiyatYaz(SqlConnection con, string yakitAd, decimal fiyat)
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE Yakit_turu SET yakit_birim_fiyat = @f WHERE yakit_ad = @ad", con))
            {
                cmd.Parameters.AddWithValue("@f", fiyat);
                cmd.Parameters.AddWithValue("@ad", yakitAd);
                cmd.ExecuteNonQuery();
            }
        }

        public static void PompaDurumYaz(int pompaId, string durum)
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand("UPDATE Pompa SET durum = @d WHERE pompa_id = @id", con))
            {
                cmd.Parameters.AddWithValue("@d", durum);
                cmd.Parameters.AddWithValue("@id", pompaId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable PompaDurumLariGetir()
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlDataAdapter da = new SqlDataAdapter("SELECT durum FROM Pompa ORDER BY pompa_id", con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static string DurumGetir(int pompaId)
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand("SELECT durum FROM Pompa WHERE pompa_id = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", pompaId);
                con.Open();
                return (string)cmd.ExecuteScalar();
            }
        }

        public static void PompaArizaKontrol()
        {
            string sql = @"UPDATE Pompa SET durum =
                   CASE WHEN EXISTS (SELECT 1 FROM Sorun WHERE sorun_pompa = pompa_id AND sorun_turu = N'Pompa Arızası' AND sorun_cozuldu = 0)
                          OR EXISTS (SELECT 1 FROM Rapor WHERE rapor_nerede = N'Pompa ' + CAST(pompa_id AS NVARCHAR(10)) AND rapor_turu = N'Pompa Arızası' AND rapor_cozuldu = 0)
                        THEN N'Arızalı' ELSE N'Boşta' END
                   WHERE durum IN (N'Arızalı', N'Boşta')";

            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static decimal FiyatGetir(int pompaId)
        {
            string sql = @"SELECT y.yakit_birim_fiyat
                         FROM Pompa p
                         JOIN Tank t ON t.tank_id = p.pompa_tank
                         JOIN Yakit_turu y ON y.yakit_turu_id = t.tank_yakit_turu_id
                         WHERE p.pompa_id = @id";

            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", pompaId);
                con.Open();
                return (decimal)cmd.ExecuteScalar();
            }
        }

        public static DataTable PompaciGetir()
        {
            string sql = @"SELECT personel_id,
                         personel_ad + N' ' + personel_soyad AS adsoyad
                         FROM Personel
                         WHERE personel_rol = N'Pompacı'
                         AND personel_aktif = 1";

            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static int PompaciAktif()
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            {
                string sql = "SELECT COUNT(*) FROM Personel WHERE personel_rol = N'Pompacı' AND personel_aktif = 1";

                SqlCommand cmd = new SqlCommand(sql, con);
                con.Open();

                return (int)cmd.ExecuteScalar();
            }
        }

        public static int PompaciPasif()
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            {
                string sql = "SELECT COUNT(*) FROM Personel WHERE personel_rol = N'Pompacı' AND personel_aktif = 0";

                SqlCommand cmd = new SqlCommand(sql, con);
                con.Open();

                return (int)cmd.ExecuteScalar();
            }
        }

        public static DataTable TanklariGetir()
        {
            string sql = "SELECT tank_id, kapasite, mevcut_seviye, kritik_seviye FROM Tank ORDER BY tank_id";

            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static decimal TankBosYer(int tankId)
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand("SELECT kapasite - mevcut_seviye FROM Tank WHERE tank_id = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", tankId);
                con.Open();
                return (decimal)cmd.ExecuteScalar();
            }
        }

        public static void TankDolumYap(int tankId, decimal litre, string tedarikci)
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand("sp_DolumYap", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@tank", tankId);
                cmd.Parameters.AddWithValue("@litre", litre);
                cmd.Parameters.AddWithValue("@tedarikci", tedarikci);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable StokHarketleriGetir()
        {
            string sql = @"SELECT s.stok_hareket_tarihi AS [Tarih],
                         N'Tank ' + CAST(s.stok_tank AS NVARCHAR(10)) AS [Tank],
                         y.yakit_ad AS [Yakıt],
                         s.stok_hareket_turu AS [Hareket],
                         s.stok_litre AS [Litre],
                         ISNULL(td.tedarikci_Ad, N'-') AS [Tedarikçi]
                         FROM Stok_hareket s
                         JOIN Tank t ON t.tank_id = s.stok_tank
                         JOIN Yakit_turu y ON y.yakit_turu_id = t.tank_yakit_turu_id
                         LEFT JOIN Tedarikci td ON td.tedarikci_id = s.stok_tedarikci
                         ORDER BY s.stok_id DESC";
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static decimal ToplamStokGetir(string yakitAd)
        {
            string sql = @"SELECT ISNULL(SUM(t.mevcut_seviye), 0)
                         FROM Tank t
                         JOIN Yakit_turu y ON y.yakit_turu_id = t.tank_yakit_turu_id
                         WHERE y.yakit_ad = @ad";

            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@ad", yakitAd);
                con.Open();
                return (decimal)cmd.ExecuteScalar();
            }
        }

        public static decimal TankSeviyeGetir(int pompaId)
        {
            string sql = @"SELECT Tank.mevcut_seviye
                         FROM Pompa
                         JOIN Tank ON Tank.tank_id = Pompa.pompa_tank
                         WHERE Pompa.pompa_id = @id";

            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", pompaId);
                con.Open();
                return (decimal)cmd.ExecuteScalar();
            }
        }

        public static DataTable PersonelGetir()
        {
            string sql = @"SELECT personel_id AS [Id],
                         personel_ad  AS [Ad],
                         personel_soyad AS [Soyad],
                         personel_rol AS [Rol],
                         personel_kullanici_ad AS [Kullanıcı Adı]
                         FROM Personel
                         WHERE personel_aktif = 1
                         AND ISNULL(personel_kullanici_ad, N'') <> N'admin'
                         ORDER BY personel_id";
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }

        }

        public static int PersonelSayisiGetir(string rol)
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Personel WHERE personel_rol LIKE @rol AND personel_aktif = 1", con))
            {
                cmd.Parameters.AddWithValue("@rol", "%" + rol + "%");
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public static void PersonelEkle(string ad, string soyad, string rol, string kullaniciAd, string sifre)
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand("INSERT INTO Personel (personel_ad, personel_soyad, personel_rol, personel_kullanici_ad, personel_sifre) " +
                "VALUES (@ad, @soyad, @rol, @k, HASHBYTES('SHA2_256', @s))", con))
            {
                cmd.Parameters.AddWithValue("@ad", ad);
                cmd.Parameters.AddWithValue("@soyad", soyad);
                cmd.Parameters.AddWithValue("@rol", rol);
                cmd.Parameters.AddWithValue("@k", kullaniciAd);
                cmd.Parameters.AddWithValue("@s", sifre);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void PersonelSil(int personelId)
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand("UPDATE Personel SET personel_aktif = 0, personel_kullanici_ad = NULL, personel_sifre = NULL WHERE personel_id = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", personelId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable SatislariGetir()
        {
            string sql = @"SELECT s.satis_tarihi AS [Tarih],
                         N'Pompa ' + CAST(s.satis_pompa AS NVARCHAR(10)) AS [Pompa],
                         y.yakit_ad AS [Yakıt],
                         p.personel_ad + N' ' + p.personel_soyad AS [Pompacı],
                         s.satis_plaka AS [Plaka],
                         s.satis_litre AS [Litre],
                         s.satis_birim_fiyat AS [BirimFiyat],
                         s.satis_tutar AS [Tutar]
                       FROM Satis s 
                       JOIN Yakit_turu y ON y.yakit_turu_id = s.satis_yakit_turu
                       JOIN Personel p ON p.personel_id = s.satis_personel
                       ORDER BY s.satis_id DESC";
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }

        }
        public static void SatisYap(int pompaId, int personelId, string plaka, decimal litre, decimal tutar)
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand("sp_SatisYap", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@pompa", pompaId);
                cmd.Parameters.AddWithValue("@personel", personelId);
                cmd.Parameters.AddWithValue("@plaka", plaka);
                cmd.Parameters.AddWithValue("@litre", litre);
                cmd.Parameters.AddWithValue("@tutar", tutar);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable SonSatislar()
        {
            string sql = @"SELECT TOP 5 s.satis_tarihi AS [Tarih],
                         N'Pompa ' + CAST(s.satis_pompa AS NVARCHAR(10)) AS [Pompa],
                         y.yakit_ad AS [Yakıt],
                         s.satis_plaka AS [Plaka],
                         s.satis_litre AS [Litre],
                         s.satis_tutar AS [Tutar]
                       FROM Satis s 
                       JOIN Yakit_turu y ON y.yakit_turu_id = s.satis_yakit_turu
                       JOIN Personel p ON p.personel_id = s.satis_personel
                       ORDER BY s.satis_id DESC";
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable KasaGetir()
        {
            string sql = @"SELECT k.islem_tarihi AS Tarih,
                                  CASE WHEN k.tur = N'Gelir' THEN N'Giren' ELSE N'Çıkan' END AS Islem,
                                  CASE WHEN k.tur = N'Gelir' THEN k.tutar ELSE 0 END AS Gelir,
                                  CASE WHEN k.tur = N'Gider' THEN k.tutar ELSE 0 END AS Gider,
                                  ISNULL(s.satis_litre, 0)  AS Litre
                                  FROM Kasa_Hareket k
                                  LEFT JOIN Satis s ON s.satis_id = k.kasa_satis
                                  ORDER BY k.islem_tarihi DESC";
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable OzetGetir()
        {
            string sql = @"SELECT ISNULL(SUM(satis_tutar), 0) AS Ciro,
                                  ISNULL(SUM(satis_litre), 0) AS Litre,                                  
                                  ISNULL(AVG(satis_tutar), 0) AS Ortalama
                         FROM Satis s
                         WHERE CAST(satis_tarihi AS DATE) = CAST(GETDATE() AS DATE)";
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable SaatlikSatisGetir()
        {
            string sql = @"SELECT DATEPART(HOUR, satis_tarihi) AS saat,
                          SUM(satis_tutar) AS toplam
                   FROM Satis
                   WHERE CAST(satis_tarihi AS DATE) = CAST(GETDATE() AS DATE)
                   GROUP BY DATEPART(HOUR, satis_tarihi)
                   ORDER BY saat";
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable KasaGiren()
        {
            string sql = @"SELECT ISNULL(SUM(satis_tutar), 0) AS ToplamGiren
                         FROM Satis";
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable KasaCikan()
        {
            string sql = @"SELECT ISNULL(SUM(tutar), 0) AS ToplamCikan
                         FROM Kasa_Hareket
                         WHERE tur = N'Gider'";
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable KasaKarZarar()
        {
            string sql = @"SELECT ISNULL((SELECT SUM(satis_tutar)
                           FROM Satis), 0) 
                            -
                           ISNULL((SELECT SUM(tutar)
                           FROM Kasa_Hareket
                           WHERE tur = N'Gider'), 0) AS KarZarar";
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable KasaAyBasi()
        {
            string sql = @"SELECT ISNULL(SUM(satis_tutar), 0) AS ToplamAyBasi
                         FROM Satis
                         WHERE satis_tarihi >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)";
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataRow KasaOzetGetir(DateTime baslangic)
        {
            string sql = @"SELECT ISNULL(SUM(CASE WHEN tur = N'Gelir' THEN tutar END), 0) AS Giren,
                           ISNULL(SUM(CASE WHEN tur = N'Gider' THEN tutar END), 0) AS Cikan
                   FROM Kasa_hareket
                   WHERE islem_tarihi >= @baslangic";

            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                da.SelectCommand.Parameters.AddWithValue("@baslangic", baslangic);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt.Rows[0];
            }
        }

        public static DataTable SorunlariGetir()
        {
            string sql = @"SELECT N'S' AS Kaynak, sorun_id AS Id, sorun_tarihi AS Tarih, sorun_turu AS [Tür],
                         CASE WHEN sorun_pompa IS NOT NULL THEN N'Pompa ' + CAST(sorun_pompa AS NVARCHAR(10))
                              WHEN sorun_tank IS NOT NULL THEN N'Tank ' + CAST(sorun_tank AS NVARCHAR(10))
                              ELSE N'Diğer' END AS Nerede,
                            N'Sistem' AS Bildiren, sorun_mesaj AS Mesaj,
                            CASE WHEN sorun_cozuldu = 1 THEN N'Çözüldü' ELSE N'Sorunlu' END AS Durum
                         FROM Sorun
                         UNION ALL
                         SELECT N'R', rapor_id, rapor_olusturma_tarihi, rapor_turu, rapor_nerede,
                                personel_ad + N' ' + personel_soyad, rapor_mesaj,
                                CASE WHEN rapor_cozuldu = 1 THEN N'Çözüldü' ELSE N'Sorunlu' END
                         FROM Rapor JOIN Personel ON personel_id = rapor_personel
                         ORDER BY Durum DESC, Tarih DESC";
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static void SorunBelirt(int personelId, string tur, string nerede, string mesaj)
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO Rapor (rapor_personel, rapor_turu, rapor_nerede, rapor_mesaj) VALUES (@personel, @tur, @nerede, @mesaj)", con))
            {
                cmd.Parameters.Add("@personel", SqlDbType.Int).Value = personelId;
                cmd.Parameters.Add("@tur", SqlDbType.NVarChar, 50).Value = tur;
                cmd.Parameters.Add("@nerede", SqlDbType.NVarChar, 50).Value = nerede;
                cmd.Parameters.Add("@mesaj", SqlDbType.NVarChar, 200).Value = mesaj;
                con.Open();
                cmd.ExecuteNonQuery();
            }
            PompaArizaKontrol();
        }

        public static void SorunCoz(string kaynak, int Id)
        {
            string sql;

            if (kaynak == "S")
                sql = "UPDATE Sorun SET sorun_cozuldu = 1 WHERE sorun_id = @id";
            else
                sql = "UPDATE Rapor SET rapor_cozuldu = 1, rapor_cozum_tarihi = GETDATE() WHERE rapor_id = @id";

            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = Id;
                con.Open();
                cmd.ExecuteNonQuery();
            }
            PompaArizaKontrol();
        }

        public static DataTable RaporCalistir(string sql, DateTime bas, DateTime bit)
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                da.SelectCommand.Parameters.AddWithValue("@bas", bas);
                da.SelectCommand.Parameters.AddWithValue("@bit", bit);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable SatisRaporuGetir(DateTime bas, DateTime bit)
        {
            string sql = @"SELECT y.yakit_ad AS [Yakıt],
                         COUNT(*) AS [Satış Adedi],
                         SUM(s.satis_litre) AS [Toplam Litre],
                         SUM(s.satis_tutar) AS [Toplam Tutar],
                         AVG(s.satis_tutar) AS [Ortalama Tutar]
                         FROM  Satis s
                         JOIN Yakit_turu y ON y.yakit_turu_id = s.satis_yakit_turu
                         WHERE s.satis_tarihi >= @bas AND s.satis_tarihi < DATEADD(DAY, 1, @bit)
                         GROUP BY y.yakit_ad
                         ORDER BY y.yakit_ad";
            return RaporCalistir(sql, bas, bit);
        }

        public static DataTable StokRaporuGetir(DateTime bas, DateTime bit)
        {
            string sql = @"SELECT N'Tank' + CAST(t.tank_id AS NVARCHAR(10)) AS [Tank],
                         y.yakit_ad AS [Yakıt],
                         ISNULL(SUM(CASE WHEN h.stok_hareket_turu = N'Giriş' THEN h.stok_litre END), 0) AS [Giriş litre],
                         ISNULL(SUM(CASE WHEN h.stok_hareket_turu = N'Çıkış' THEN h.stok_litre END), 0) AS [Çıkış litre],
                         t.mevcut_seviye AS [Mevcut Seviye],
                         ISNULL(SUM(h.stok_alinan_litre_tutar), 0) AS [Alış Maliyeti]
                         FROM Tank t
                         JOIN Yakit_turu y ON y.yakit_turu_id = t.tank_yakit_turu_id
                         LEFT JOIN Stok_hareket h ON h.stok_tank = t.tank_id
                         AND h.stok_hareket_tarihi >= @bas AND h.stok_hareket_tarihi < DATEADD(DAY, 1, @bit)
                         GROUP BY t.tank_id, y.yakit_ad, t.mevcut_seviye
                         ORDER BY t.tank_id";
            return RaporCalistir(sql, bas, bit);
        }

        public static DataTable KasaRaporuGetir(DateTime bas, DateTime bit)
        {
            string sql = @"SELECT CAST(islem_tarihi AS DATE) AS [Tarih],
                                   SUM(CASE WHEN tur = N'Gelir' THEN tutar ELSE 0 END) AS [Gelir],
                                   SUM(CASE WHEN tur = N'Gider' THEN tutar ELSE 0 END) AS [Gider],
                                   SUM(CASE WHEN tur = N'Gelir' THEN tutar ELSE -tutar END) AS [Net]
                           FROM Kasa_Hareket
                           WHERE islem_tarihi >= @bas AND islem_tarihi < DATEADD(DAY, 1, @bit)
                           GROUP BY CAST(islem_tarihi AS DATE)
                           ORDER BY [Tarih] DESC";
            return RaporCalistir(sql, bas, bit);
        }

        public static bool KullaniciAdiKontrol(string kullaniciAdi)
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Personel WHERE personel_kullanici_ad = @k", con))
            {
                cmd.Parameters.AddWithValue("@k", kullaniciAdi);
                con.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public static bool GirisYap(string kullaniciAdi, string sifre)
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand(
                    "SELECT personel_id, personel_ad, personel_soyad, personel_kullanici_ad, personel_rol " +
                    "FROM Personel " +
                    "WHERE personel_kullanici_ad = @k " +
                    "AND personel_sifre = HASHBYTES('SHA2_256', @s) " +
                    "AND personel_aktif = 1 ", con))
            {
                cmd.Parameters.Add("@k", SqlDbType.NVarChar, 30).Value = kullaniciAdi;
                cmd.Parameters.Add("@s", SqlDbType.NVarChar, 100).Value = sifre;
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                        return false;

                    GirisLog.Baslat(
                        dr.GetInt32(0),
                        dr.GetString(1),
                        dr.GetString(2),
                        dr.GetString(3),
                        dr.GetString(4));

                    GirisLog.LogId = GirisKaydi(GirisLog.personelId);
                    return true;
                }
            }
        }

        public static bool SifreDegistir(int personelId, string eskiSifre, string yeniSifre)
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Personel SET personel_sifre = HASHBYTES('SHA2_256', @yeni) " +
                    "WHERE personel_id = @id AND personel_sifre = HASHBYTES('SHA2_256', @eski) ", con))
            {   
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = personelId;
                cmd.Parameters.Add("@eski", SqlDbType.NVarChar, 100).Value = eskiSifre;
                cmd.Parameters.Add("@yeni", SqlDbType.NVarChar, 100).Value = yeniSifre;
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static int GirisKaydi(int personelId)
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand("INSERT INTO Oturum_Log (personel_id) OUTPUT INSERTED.log_id VALUES (@id)", con))
            {
                cmd.Parameters.AddWithValue("@id", SqlDbType.Int).Value = personelId;
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public static void CikisKaydi(int logId)
        {
            using (SqlConnection con = new SqlConnection(Baglanti))
            using (SqlCommand cmd = new SqlCommand("UPDATE Oturum_Log SET log_cikis = GETDATE() WHERE log_id = @id AND log_cikis IS NULL", con))
            {
                cmd.Parameters.AddWithValue("@id", SqlDbType.Int).Value = logId;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable OturumKayitlari(DateTime bas, DateTime bit)
        {
            string sql = @"SELECT p.personel_ad + N' ' + p.personel_soyad AS [Personel],
                           p.personel_rol AS [Rol],
                           FORMAT(l.log_giris, 'dd.MM.yyyy HH:mm') AS [Giriş Zamanı],
                           ISNULL(FORMAT(l.log_cikis, 'dd.MM.yyyy HH:mm'), N'-') AS [Çıkış Zamanı],
                           CASE WHEN l.log_cikis IS NULL THEN N'-'
                                ELSE CAST(DATEDIFF(MINUTE, l.log_giris, l.log_cikis) AS NVARCHAR(10)) + N' dk' END AS [Oturum Süresi]
                           FROM Oturum_Log l
                           JOIN Personel p ON p.personel_id = l.personel_id
                           WHERE l.log_giris >= @bas AND l.log_giris < DATEADD(DAY, 1, @bit)
                           ORDER BY l.log_id DESC";

            return RaporCalistir(sql, bas, bit);
        }
    }
}
