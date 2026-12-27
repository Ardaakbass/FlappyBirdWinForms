using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FlappyBirdWinForms
{
    public partial class FrmKayit : Form
    {
        public FrmKayit()
        {
            InitializeComponent();
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if(string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                lblDurum.Text = "Kullanıcı adı ve şifre boş bırakılmaz";
                return;
            }

            bool basarili = VeritabaniYardimcisi.KullaniciKaydet(kullaniciAdi, sifre , out string mesaj);
            lblDurum.Text = mesaj;

            if (basarili)
            {
                txtKullaniciAdi.Clear();
                txtSifre.Clear();
                Close();
            }
        }
    }
}
