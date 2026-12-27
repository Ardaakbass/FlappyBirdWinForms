namespace FlappyBirdWinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            Bird = new PictureBox();
            lblSkor = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            ustBoru = new PictureBox();
            altBoru = new PictureBox();
            ustBoru2 = new PictureBox();
            altBoru2 = new PictureBox();
            lblDurum = new Label();
            menuStrip1 = new MenuStrip();
            menüToolStripMenuItem = new ToolStripMenuItem();
            tsmiIstatistik = new ToolStripMenuItem();
            tsmiCikis = new ToolStripMenuItem();
            yardımToolStripMenuItem = new ToolStripMenuItem();
            tsmiKontroller = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)Bird).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ustBoru).BeginInit();
            ((System.ComponentModel.ISupportInitialize)altBoru).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ustBoru2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)altBoru2).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // Bird
            // 
            Bird.BackColor = Color.White;
            Bird.Image = (Image)resources.GetObject("Bird.Image");
            Bird.Location = new Point(68, 266);
            Bird.Name = "Bird";
            Bird.Size = new Size(64, 64);
            Bird.SizeMode = PictureBoxSizeMode.Zoom;
            Bird.TabIndex = 0;
            Bird.TabStop = false;
            // 
            // lblSkor
            // 
            lblSkor.AutoSize = true;
            lblSkor.Font = new Font("Arial Black", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblSkor.Location = new Point(0, 24);
            lblSkor.Name = "lblSkor";
            lblSkor.Size = new Size(260, 27);
            lblSkor.TabIndex = 1;
            lblSkor.Text = "Skor : | Seviye : | Rekor :";
            // 
            // timer1
            // 
            timer1.Interval = 20;
            timer1.Tick += timer1_Tick;
            // 
            // ustBoru
            // 
            ustBoru.BackColor = Color.Green;
            ustBoru.Location = new Point(420, 0);
            ustBoru.Name = "ustBoru";
            ustBoru.Size = new Size(65, 220);
            ustBoru.TabIndex = 2;
            ustBoru.TabStop = false;
            // 
            // altBoru
            // 
            altBoru.BackColor = Color.Green;
            altBoru.Location = new Point(420, 370);
            altBoru.Name = "altBoru";
            altBoru.Size = new Size(65, 280);
            altBoru.TabIndex = 3;
            altBoru.TabStop = false;
            // 
            // ustBoru2
            // 
            ustBoru2.BackColor = Color.Green;
            ustBoru2.Location = new Point(289, 0);
            ustBoru2.Name = "ustBoru2";
            ustBoru2.Size = new Size(65, 220);
            ustBoru2.TabIndex = 4;
            ustBoru2.TabStop = false;
            // 
            // altBoru2
            // 
            altBoru2.BackColor = Color.Green;
            altBoru2.Location = new Point(289, 370);
            altBoru2.Name = "altBoru2";
            altBoru2.Size = new Size(65, 280);
            altBoru2.TabIndex = 5;
            altBoru2.TabStop = false;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblDurum.Location = new Point(119, 315);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(0, 30);
            lblDurum.TabIndex = 6;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menüToolStripMenuItem, yardımToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(484, 24);
            menuStrip1.TabIndex = 7;
            menuStrip1.Text = "menuStrip1";
            // 
            // menüToolStripMenuItem
            // 
            menüToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tsmiIstatistik, tsmiCikis });
            menüToolStripMenuItem.Name = "menüToolStripMenuItem";
            menüToolStripMenuItem.Size = new Size(50, 20);
            menüToolStripMenuItem.Text = "Menü";
            // 
            // tsmiIstatistik
            // 
            tsmiIstatistik.Name = "tsmiIstatistik";
            tsmiIstatistik.Size = new Size(130, 22);
            tsmiIstatistik.Text = "İstatistikler";
            tsmiIstatistik.Click += tsmiIstatistik_Click;
            // 
            // tsmiCikis
            // 
            tsmiCikis.Name = "tsmiCikis";
            tsmiCikis.Size = new Size(130, 22);
            tsmiCikis.Text = "Çıkış yap";
            tsmiCikis.Click += tsmiCikis_Click;
            // 
            // yardımToolStripMenuItem
            // 
            yardımToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tsmiKontroller });
            yardımToolStripMenuItem.Name = "yardımToolStripMenuItem";
            yardımToolStripMenuItem.Size = new Size(56, 20);
            yardımToolStripMenuItem.Text = "Yardım";
            // 
            // tsmiKontroller
            // 
            tsmiKontroller.Name = "tsmiKontroller";
            tsmiKontroller.Size = new Size(126, 22);
            tsmiKontroller.Text = "Kontroller";
            tsmiKontroller.Click += tsmiKontroller_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(484, 650);
            Controls.Add(lblDurum);
            Controls.Add(altBoru2);
            Controls.Add(ustBoru2);
            Controls.Add(altBoru);
            Controls.Add(ustBoru);
            Controls.Add(lblSkor);
            Controls.Add(Bird);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Flappy Bird";
            KeyDown += Form1_KeyDown;
            ((System.ComponentModel.ISupportInitialize)Bird).EndInit();
            ((System.ComponentModel.ISupportInitialize)ustBoru).EndInit();
            ((System.ComponentModel.ISupportInitialize)altBoru).EndInit();
            ((System.ComponentModel.ISupportInitialize)ustBoru2).EndInit();
            ((System.ComponentModel.ISupportInitialize)altBoru2).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox Bird;
        private Label lblSkor;
        private System.Windows.Forms.Timer timer1;
        private PictureBox ustBoru;
        private PictureBox altBoru;
        private PictureBox ustBoru2;
        private PictureBox altBoru2;
        private Label lblDurum;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menüToolStripMenuItem;
        private ToolStripMenuItem tsmiIstatistik;
        private ToolStripMenuItem tsmiCikis;
        private ToolStripMenuItem yardımToolStripMenuItem;
        private ToolStripMenuItem tsmiKontroller;
    }
}
