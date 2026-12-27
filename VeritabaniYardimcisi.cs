using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Microsoft.Data.Sqlite;

namespace FlappyBirdWinForms
{
    public static class VeritabaniYardimcisi
    {
        private const string BaglantiCumlesi = "Data Source =oyun.db";

        public static void VeritabaniHazirla()
        {
            using var baglanti = new SqliteConnection(BaglantiCumlesi);
            baglanti.Open();

            string sql = @"
                        PRAGMA foreign_keys = ON;    
                        
                            CREATE TABLE IF NOT EXISTS Kullanicilar (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            KullaniciAdi TEXT NOT NULL UNIQUE,
                            Sifre TEXT NOT NULL);
                    

                            CREATE TABLE IF NOT EXISTS Skorlar (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            KullaniciId INTEGER NOT NULL,
                            Skor INTEGER NOT NULL,
                            Seviye INTEGER NOT NULL,
                            Tarih TEXT NOT NULL,
                            FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id)
                             );";
            using var komut = new SqliteCommand(sql, baglanti);
            komut.ExecuteNonQuery();
        }
        public static bool KullaniciKaydet(string kullaniciAdi, string sifre, out string mesaj)
        {
            try
            {

                using var baglanti = new SqliteConnection(BaglantiCumlesi);
                baglanti.Open();

                string sql = "INSERT INTO kullanicilar (KullaniciAdi, Sifre) VALUES(@kAdi, @sifre); ";
                using var komut = new SqliteCommand(sql, baglanti);
                komut.Parameters.AddWithValue("@kAdi", kullaniciAdi.Trim());
                komut.Parameters.AddWithValue("@sifre", sifre);
                komut.ExecuteNonQuery();

                mesaj = "Kayıt başarılı.";
                return true;
            }
            catch(SqliteException ex ) when (ex.SqliteErrorCode == 19)
            {
                mesaj = "Bu kullanıcı adı zaten kayıtlı ";
                return false;
            }
            catch (SqliteException)
            {
                mesaj = "Veri tabanı hatası oluştu";
                return false;
            }
        }
        public static int? KullaniciGiris(string kullaniciAdi, string sifre)
        {
            using var baglanti = new SqliteConnection(BaglantiCumlesi);
            baglanti.Open();

            string sql = "SELECT Id FROM Kullanicilar WHERE KullaniciAdi = @kAdi AND Sifre = @sifre LIMIT 1";
            using var komut = new SqliteCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@kAdi", kullaniciAdi.Trim());
            komut.Parameters.AddWithValue("@sifre", sifre);

            object? sonuc = komut.ExecuteScalar();

            return sonuc == null || sonuc == DBNull.Value ? null : Convert.ToInt32(sonuc);
        }
        public static void SkorKaydet( int kullaniciAdi, int skor , int seviye)
        {
            using var baglanti = new SqliteConnection(BaglantiCumlesi);
            baglanti.Open();

            string sql = @"INSERT INTO Skorlar (KullaniciId, Skor, Seviye, Tarih)
                         VALUES(@kId, @skor, @seviye, @tarih);";

            using var komut = new SqliteCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@kId", kullaniciAdi);
            komut.Parameters.AddWithValue("@skor", skor);
            komut.Parameters.AddWithValue("@seviye", seviye);
            komut.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            komut.ExecuteNonQuery();
        }
        public static int EnYuksekSkorGetir(int kullaniciId)
        {
            using var baglanti = new SqliteConnection(BaglantiCumlesi);
            baglanti.Open();

            string sql = "SELECT MAX(Skor) FROM Skorlar WHERE KullaniciId =@kId";
            using var komut = new SqliteCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@kId", kullaniciId);

            object? sonuc = komut.ExecuteScalar();
            return sonuc == null || sonuc == DBNull.Value ? 0 : Convert.ToInt32(sonuc);
        }
        public static DataTable KullaniciSkorlariniGetir(int kullaniciId)
        {
            using var baglanti = new SqliteConnection(BaglantiCumlesi);
            baglanti.Open();

            string sql = @"
                 SELECT Skor, Seviye, Tarih
                 FROM Skorlar
                 WHERE KullaniciId = @kId
                 ORDER BY Id ASC;";

            using var komut = new SqliteCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@kId", kullaniciId);

            using var okuyucu = komut.ExecuteReader();
            var tablo = new DataTable();
            tablo.Load(okuyucu);
            return tablo;
        }
    }
}
