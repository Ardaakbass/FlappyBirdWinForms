namespace FlappyBirdWinForms
{
    partial class FrmKayit
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtKullaniciAdi = new TextBox();
            txtSifre = new TextBox();
            btnKayitOl = new Button();
            lblDurum = new Label();
            lblkullaniciAdi = new Label();
            lblSifre = new Label();
            SuspendLayout();
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(203, 141);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(100, 23);
            txtKullaniciAdi.TabIndex = 0;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(203, 184);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(100, 23);
            txtSifre.TabIndex = 1;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // btnKayitOl
            // 
            btnKayitOl.Location = new Point(192, 242);
            btnKayitOl.Name = "btnKayitOl";
            btnKayitOl.Size = new Size(111, 45);
            btnKayitOl.TabIndex = 2;
            btnKayitOl.Text = "Kayıt Ol";
            btnKayitOl.UseVisualStyleBackColor = true;
            btnKayitOl.Click += btnKayitOl_Click;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(237, 60);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(0, 15);
            lblDurum.TabIndex = 3;
            // 
            // lblkullaniciAdi
            // 
            lblkullaniciAdi.AutoSize = true;
            lblkullaniciAdi.Location = new Point(109, 149);
            lblkullaniciAdi.Name = "lblkullaniciAdi";
            lblkullaniciAdi.Size = new Size(76, 15);
            lblkullaniciAdi.TabIndex = 4;
            lblkullaniciAdi.Text = "Kullanıcı Adı ";
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Location = new Point(118, 203);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(30, 15);
            lblSifre.TabIndex = 5;
            lblSifre.Text = "Sifre";
            // 
            // FrmKayit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblSifre);
            Controls.Add(lblkullaniciAdi);
            Controls.Add(lblDurum);
            Controls.Add(btnKayitOl);
            Controls.Add(txtSifre);
            Controls.Add(txtKullaniciAdi);
            Name = "FrmKayit";
            Text = "FrmKayit";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private Button btnKayitOl;
        private Label lblDurum;
        private Label lblkullaniciAdi;
        private Label lblSifre;
    }
}