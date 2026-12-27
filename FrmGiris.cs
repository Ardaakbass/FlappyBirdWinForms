using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FlappyBirdWinForms
{
    public partial class FrmGiris : Form
    {
        public int? AktifKullaniciId { get; private set; }

        public string AktifKullaniciAdi { get; private set; } = string.Empty;
        public FrmGiris()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                lblDurum.Text = "Kullanici adı ve Şifre boş bırakılamaz";
                return;
            }
            int? kullaniciId = VeritabaniYardimcisi.KullaniciGiris(kullaniciAdi, sifre);
            if (kullaniciId == null)
            {
                lblDurum.Text = "Kullanıcı adı veya şifre hatalı";
                return;
            }
            AktifKullaniciId = kullaniciId.Value;
            AktifKullaniciAdi = kullaniciAdi;
            Hide();
            using var oyunFormu = new Form1(AktifKullaniciId.Value, AktifKullaniciAdi);
            oyunFormu.ShowDialog();
            Close();

        }

        private void btnKayitAc_Click(object sender, EventArgs e)
        {
            using var kayitFormu = new FrmKayit();
            kayitFormu.ShowDialog();
        }
    }
}
