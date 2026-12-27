using System.IO;
namespace FlappyBirdWinForms
{
    public partial class Form1 : Form
    {
        int skor = 0;

        int seviye = 1;

        bool puanAlindi = false;// Bu boru çiftinden puan alındı mı ?

        bool puanAlindi2 = false; // 2. boru çiftinden puan alındımı ?

        int hizY = 0; // Kuşun o anki dikey hızı

        int yerCekimi = 1; // Her 20ms'de aşağı çeken ivme

        int boruHizi = 6;// Boruların her tikte sola kayma hızı

        int temelBoruHizi = 6;

        int enYuksekSkor = 0;

        bool oyunBasladi = false;

        bool oyunBitti = false; // Oyun bitiş durumunu takip eder

        Random rnd = new Random();

        private readonly int _kullaniciId;

        private readonly string _kullaniciAdi;
        private Form1()
        {
            InitializeComponent();
            BaslangicBeklemesineAl();
            this.DoubleBuffered = true;
        }

        public Form1(int kullaniciId, string kullaniciAdi) : this()
        {
            _kullaniciId = kullaniciId;
            _kullaniciAdi = kullaniciAdi;
            this.Text = $"Flappy Bird - {_kullaniciAdi}";

            enYuksekSkor = VeritabaniYardimcisi.EnYuksekSkorGetir(_kullaniciId);
            lblSkor.Text = $"Skor : 0 | Seviye : 1 | Rekor : {enYuksekSkor}";
            BaslangicBeklemesineAl();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Yer çekimi her tikte hzı aşa artırır
            hizY += yerCekimi;

            // Y konumu hıza göre güncelleme
            Bird.Top += hizY;



            // Kuş yukarı çıkarken hafiif uzasın , aşağı inerken yatay eğilsin
            if (hizY < 0)
            {
                Bird.Size = new System.Drawing.Size(58, 70);
            }
            else if (hizY > 3)
            {
                Bird.Size = new System.Drawing.Size(70, 58);
            }
            else
            {
                Bird.Size = new System.Drawing.Size(64, 64);
            }


            // Boruları sola kaydıralım
            ustBoru.Left -= boruHizi;
            altBoru.Left -= boruHizi;



            // Boru ekranın solunda tamamen çıkınca sağdan eni boşlukla getir
            if (ustBoru.Right < 0)
            {
                puanAlindi = false;  // puan alabilsin 
                int bosluk = seviye == 2 ? 125 : 150;
                int ustYukseklik = rnd.Next(60, this.ClientSize.Height - bosluk - 80);

                ustBoru.Top = 0;
                ustBoru.Height = ustYukseklik;
                ustBoru.Left = this.ClientSize.Width;

                altBoru.Top = ustYukseklik + bosluk;
                altBoru.Height = this.ClientSize.Height - altBoru.Top;
                altBoru.Left = this.ClientSize.Width;
            }
            // 2. boruları sola kaydıralım
            ustBoru2.Left -= boruHizi;
            altBoru2.Left -= boruHizi;

            // 2.boru ekranın solundan çıkınca sağdan yeni boşlukla getir
            if (ustBoru2.Right < 0)
            {
                puanAlindi2 = false;
                int bosluk = seviye == 2 ? 125 : 150;
                int ustYukseklik = rnd.Next(60, this.ClientSize.Height - bosluk - 80);

                ustBoru2.Top = 0;
                ustBoru2.Height = ustYukseklik;
                ustBoru2.Left = this.ClientSize.Width;

                altBoru2.Top = ustYukseklik + bosluk;
                altBoru2.Height = this.ClientSize.Height - altBoru2.Top;
                altBoru2.Left = this.ClientSize.Width;

            }

            if (!puanAlindi2 && Bird.Left > ustBoru2.Right)
            {

                puanAlindi2 = true;
                SkorVeSeviyeGuncelle();


            }


            // Skor kontrolü : Kuş borunun sağında geçtiyse ve henüz puan alınmadıysa
            if (!puanAlindi && Bird.Left > ustBoru.Right)
            {

                puanAlindi = true;
                SkorVeSeviyeGuncelle();

            }
            Rectangle kusKutusu = Bird.Bounds;
            kusKutusu.Inflate(-8, -6);

            // Çarpışma kontrolü (Üst boru , alt boru veya ekranın üst/alt sınırı)
            if (kusKutusu.IntersectsWith(ustBoru.Bounds) ||
                kusKutusu.IntersectsWith(altBoru.Bounds) ||
                kusKutusu.IntersectsWith(ustBoru2.Bounds) ||
                kusKutusu.IntersectsWith(altBoru2.Bounds) ||
                kusKutusu.Top <= 0 ||
                kusKutusu.Bottom >= this.ClientSize.Height)

            {

                timer1.Stop();
                oyunBitti = true;
                oyunBasladi = false;
                VeritabaniYardimcisi.SkorKaydet(_kullaniciId, skor, seviye);

                Bird.BackColor = this.BackColor;
                lblDurum.BackColor = this.BackColor;
                lblDurum.Text = $"Oyun Bitti! Skor: {skor}\nTekrar oynamak için R tuşuna bas";
                lblDurum.Visible = true;
                lblDurum.BringToFront();
                this.Invalidate(true);

            }


        }

        private void OyunSifirla()
        {

            hizY = 0;
            skor = 0;
            puanAlindi = false;
            puanAlindi2 = false;
            oyunBitti = false;
            boruHizi = temelBoruHizi;
            seviye = 1;
            SkorEtiketiniGuncelle();




            // Kuşu başlangıç noktasına al
            Bird.Location = new System.Drawing.Point(100, 250);
            Bird.Size = new System.Drawing.Size(64, 64);

            // 1. boru çifti
            int bosluk = 150;
            int baslangicX = Math.Max(320, this.ClientSize.Width - 60);
            int ustBoy = (this.ClientSize.Height - bosluk) / 2;

            ustBoru.Location = new System.Drawing.Point(baslangicX, 0);
            ustBoru.Size = new System.Drawing.Size(65, ustBoy);

            altBoru.Location = new System.Drawing.Point(baslangicX, ustBoy + bosluk);
            altBoru.Size = new System.Drawing.Size(65, this.ClientSize.Height - (ustBoy + bosluk));

            // 2. boru çifti

            ustBoru2.Location = new System.Drawing.Point(this.ClientSize.Width + 220, 0);
            ustBoru2.Size = new System.Drawing.Size(65, 180);

            altBoru2.Location = new System.Drawing.Point(this.ClientSize.Width + 220, 330);
            altBoru2.Size = new System.Drawing.Size(65, this.ClientSize.Height - 330);


            ustBoru.Visible = true;
            altBoru.Visible = true;
            ustBoru2.Visible = true;
            altBoru2.Visible = true;
            lblDurum.Visible = false;
            timer1.Start();
        }

        private void SkorVeSeviyeGuncelle()
        {
            skor++;

            if (skor > enYuksekSkor)
            {
                enYuksekSkor = skor;

            }

            seviye = skor >= 10 ? 2 : 1;
            int mevcutBosluk = seviye == 2 ? 125 : 150;
            boruHizi = temelBoruHizi + (skor / 5) + (seviye == 2 ? 2 : 0);

            //Yeni gelen boru boşluklarında mevcutBosluk kullanabilirsin

            lblSkor.Text = $"Skor : {skor} | Seviye : {seviye} | Rekor : {enYuksekSkor}";
        }


        private void BaslangicBeklemesineAl()
        {
            oyunBasladi = false;
            oyunBitti = false;
            hizY = 0;
            skor = 0;
            puanAlindi = false;
            puanAlindi2 = false;
            boruHizi = temelBoruHizi;
            seviye = 1;
            SkorEtiketiniGuncelle();

            lblDurum.Text = "Seviye 1 - Başlamak için SPACE Bas";
            lblDurum.Visible = true;

            lblSkor.Text = $"Skor: {skor} | Seviye: {seviye} | Rekor: {enYuksekSkor}";

            Bird.Location = new System.Drawing.Point(100, 250);
            Bird.Size = new System.Drawing.Size(64, 64);

            int bosluk = 150;
            int baslangicX = Math.Max(320, this.ClientSize.Width - 60);
            int ustBoy = (this.ClientSize.Height - bosluk) / 2;

            ustBoru.Location = new System.Drawing.Point(baslangicX, 0);
            ustBoru.Size = new System.Drawing.Size(65, ustBoy);

            altBoru.Location = new System.Drawing.Point(baslangicX, ustBoy + bosluk);
            altBoru.Size = new System.Drawing.Size(65, this.ClientSize.Height - (ustBoy + bosluk));

            ustBoru2.Location = new System.Drawing.Point(this.ClientSize.Width + 220, 0);
            ustBoru2.Size = new System.Drawing.Size(65, 180);

            altBoru2.Location = new System.Drawing.Point(this.ClientSize.Width + 220, 330);
            altBoru2.Size = new System.Drawing.Size(65, this.ClientSize.Height - 330);
        }

        private void SkorEtiketiniGuncelle()
        {
            lblSkor.Text = $"Skor : {skor} | Seviye: {seviye} | Rekor: {enYuksekSkor}";
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            //Pressing the sapcebar applies an instantaneous upward velocity(space basınca yukarı hız ver)
            if (e.KeyCode == Keys.Space && !oyunBitti)
            {
                if (!oyunBasladi)
                {
                    lblDurum.Visible = false;
                    oyunBasladi = true;
                    timer1.Start();
                }

                hizY = -10;
            }
            else if (e.KeyCode == Keys.R && oyunBitti)
            {
                OyunSifirla();
            }
        }

        private void tsmiIstatistik_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            oyunBasladi = false;

            using var istatistikFormu = new FrmIstatistik(_kullaniciId, _kullaniciAdi);
            istatistikFormu.ShowDialog();

            // İstatistikten dönünce kullanıcının güncel rekorunu tazele
            enYuksekSkor = VeritabaniYardimcisi.EnYuksekSkorGetir(_kullaniciId);
            SkorEtiketiniGuncelle();
        }

        private void tsmiCikis_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            oyunBasladi = false;

            var girisFormu = new FrmGiris();
            girisFormu.Show();
            this.Close();
        }

        private void tsmiKontroller_Click(object sender, EventArgs e)
        {
            bool oncekiDurum = timer1.Enabled;
            timer1.Stop();

            MessageBox.Show(
                "SPACE : Zıpla / Oyunu Başlat\nR : Yeniden Başlat\nMenü > İstatistikler : Skor Grafiği",
                "Kontroller",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            if ( oncekiDurum && !oyunBitti)
            {
                timer1.Start();
            }
        }
    }
}
