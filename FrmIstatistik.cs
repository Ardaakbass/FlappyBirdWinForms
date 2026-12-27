using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FlappyBirdWinForms
{
    public partial class FrmIstatistik : Form
    {

        private readonly int _kullaniciId;

        private readonly string _kullaniciAdi;

        private readonly DataGridView _dgvSkorlar = new();

        private readonly Label _lblOzet = new();

        private readonly Panel _pnlGrafik = new();

        private List<int> _skorlar = new();
        public FrmIstatistik(int kullaniciId, string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciId = kullaniciId;
            _kullaniciAdi = kullaniciAdi;
            this.Text = $"İstatistikler - {_kullaniciAdi}";
            this.Size = new System.Drawing.Size(560, 380);

            ArayuzuKur();
            SkorlariYukle();
        }

        private void ArayuzuKur()
        {
            _lblOzet.Dock = DockStyle.Top;
            _lblOzet.Height = 44;
            _lblOzet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            _lblOzet.TextAlign = ContentAlignment.MiddleLeft;
            _lblOzet.Padding = new Padding(12, 0, 0, 0);

            _pnlGrafik.Dock = DockStyle.Bottom;
            _pnlGrafik.Height = 190;
            _pnlGrafik.BackColor = Color.White;
            _pnlGrafik.Paint += PnlGrafik_Paint;



            _dgvSkorlar.Dock = DockStyle.Fill;
            _dgvSkorlar.ReadOnly = true;
            _dgvSkorlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Controls.Add(_dgvSkorlar);
            Controls.Add(_lblOzet);
            Controls.Add(_pnlGrafik);

        }

        private void SkorlariYukle()
        {
            DataTable tablo = VeritabaniYardimcisi.KullaniciSkorlariniGetir(_kullaniciId);

            _dgvSkorlar.DataSource = tablo;
            _skorlar.Clear();

            if (tablo.Rows.Count == 0)
            {
                _lblOzet.Text = "Henüz kayıtlı skor yok.";
                _pnlGrafik.Invalidate();
                return;
            }

            int enYuksek = 0;
            double toplam = 0;
            foreach (DataRow satir in tablo.Rows)
            {
                int skor = Convert.ToInt32(satir[0]);
                _skorlar.Add(skor);
                toplam += skor;
                if (skor > enYuksek) enYuksek = skor;

            }

            double ortalama = toplam / tablo.Rows.Count;
            _lblOzet.Text = $"Oyun: {tablo.Rows.Count} | Rekor: {enYuksek} | Ortalama: {ortalama:0.0}";
            _pnlGrafik.Invalidate();
        }
        private void PnlGrafik_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);
            if (_skorlar.Count == 0) return;

            int maxSkor = Math.Max(1, _skorlar.Max());
            int solBosluk = 36;
            int altBosluk = 28;
            int ustBosluk = 20;
            int alanGenislik = Math.Max(1, _pnlGrafik.Width - solBosluk - 20);
            int alanYukseklik = Math.Max(1, _pnlGrafik.Height - ustBosluk - altBosluk);

            using var eksenKalem = new Pen(Color.Gray, 1.5f);
            g.DrawLine(eksenKalem, solBosluk, ustBosluk, solBosluk, _pnlGrafik.Height - altBosluk);
            g.DrawLine(eksenKalem, solBosluk, _pnlGrafik.Height - altBosluk, _pnlGrafik.Width - 16, _pnlGrafik.Height - altBosluk);

            int adim = Math.Max(12, alanGenislik / _skorlar.Count);
            int sutunGenislik = Math.Max(8, adim - 8);

            using var firca = new SolidBrush(Color.SeaGreen);
            using var yaziFirca = new SolidBrush(Color.Black);
            using var font = new Font("Segoe UI", 8F);

            for(int i =0; i < _skorlar.Count; i++)
            {
                int skor = _skorlar[i];
                int yukseklik = (int)((double)skor / maxSkor * alanYukseklik);
                int x = solBosluk + 4 + (i * adim);
                int y = _pnlGrafik.Height - altBosluk - yukseklik;

                g.FillRectangle(firca, x, y, sutunGenislik, yukseklik);
                g.DrawString(skor.ToString(), font, yaziFirca, x, Math.Max(2, y - 15));
                g.DrawString($"#{i + 1}", font, yaziFirca, x, _pnlGrafik.Height - altBosluk + 5);
            }
        }
                           
    }
}
