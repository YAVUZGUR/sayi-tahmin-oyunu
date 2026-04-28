namespace SayiTahminOyunu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelUst;
        private System.Windows.Forms.Panel panelSol;
        private System.Windows.Forms.Panel panelSag;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblOyuncu;
        private System.Windows.Forms.TextBox txtOyuncu;
        private System.Windows.Forms.Label lblTahmin;
        private System.Windows.Forms.TextBox txtTahmin;
        private System.Windows.Forms.Button btnBasla;
        private System.Windows.Forms.Button btnTahmin;
        private System.Windows.Forms.Label lblHamle;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ListBox lstSonuclar;
        private System.Windows.Forms.Label lblSonuclar;
        private System.Windows.Forms.Label lblSkorBaslik;
        private System.Windows.Forms.DataGridView dgvSkorlar;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Label lblOrtalama;
        private System.Windows.Forms.ProgressBar progressOrtalama;
        private System.Windows.Forms.Timer oyunTimer;
        private System.Windows.Forms.Label lblBilgiKutusu;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelUst = new System.Windows.Forms.Panel();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.panelSol = new System.Windows.Forms.Panel();
            this.lblBilgiKutusu = new System.Windows.Forms.Label();
            this.lblSonuclar = new System.Windows.Forms.Label();
            this.lstSonuclar = new System.Windows.Forms.ListBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblSure = new System.Windows.Forms.Label();
            this.lblHamle = new System.Windows.Forms.Label();
            this.btnTahmin = new System.Windows.Forms.Button();
            this.btnBasla = new System.Windows.Forms.Button();
            this.txtTahmin = new System.Windows.Forms.TextBox();
            this.lblTahmin = new System.Windows.Forms.Label();
            this.txtOyuncu = new System.Windows.Forms.TextBox();
            this.lblOyuncu = new System.Windows.Forms.Label();
            this.panelSag = new System.Windows.Forms.Panel();
            this.progressOrtalama = new System.Windows.Forms.ProgressBar();
            this.lblOrtalama = new System.Windows.Forms.Label();
            this.btnYenile = new System.Windows.Forms.Button();
            this.dgvSkorlar = new System.Windows.Forms.DataGridView();
            this.lblSkorBaslik = new System.Windows.Forms.Label();
            this.oyunTimer = new System.Windows.Forms.Timer(this.components);
            this.panelUst.SuspendLayout();
            this.panelSol.SuspendLayout();
            this.panelSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).BeginInit();
            this.SuspendLayout();
            // 
            // panelUst
            // 
            this.panelUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(54)))), ((int)(((byte)(63)))));
            this.panelUst.Controls.Add(this.lblAltBaslik);
            this.panelUst.Controls.Add(this.lblBaslik);
            this.panelUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUst.Location = new System.Drawing.Point(0, 0);
            this.panelUst.Name = "panelUst";
            this.panelUst.Size = new System.Drawing.Size(1084, 95);
            this.panelUst.TabIndex = 0;
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblAltBaslik.Location = new System.Drawing.Point(28, 57);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(560, 19);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "4 basamaklı, rakamları farklı hedef sayıyı en az hamlede bul. Sonuçlar + / - olar" +
    "ak gösterilir.";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(24, 16);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(366, 37);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Mantıksal Sayı Bulma Oyunu";
            // 
            // panelSol
            // 
            this.panelSol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.panelSol.Controls.Add(this.lblBilgiKutusu);
            this.panelSol.Controls.Add(this.lblSonuclar);
            this.panelSol.Controls.Add(this.lstSonuclar);
            this.panelSol.Controls.Add(this.lblDurum);
            this.panelSol.Controls.Add(this.lblSure);
            this.panelSol.Controls.Add(this.lblHamle);
            this.panelSol.Controls.Add(this.btnTahmin);
            this.panelSol.Controls.Add(this.btnBasla);
            this.panelSol.Controls.Add(this.txtTahmin);
            this.panelSol.Controls.Add(this.lblTahmin);
            this.panelSol.Controls.Add(this.txtOyuncu);
            this.panelSol.Controls.Add(this.lblOyuncu);
            this.panelSol.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSol.Location = new System.Drawing.Point(0, 95);
            this.panelSol.Name = "panelSol";
            this.panelSol.Padding = new System.Windows.Forms.Padding(20);
            this.panelSol.Size = new System.Drawing.Size(430, 566);
            this.panelSol.TabIndex = 1;
            // 
            // lblBilgiKutusu
            // 
            this.lblBilgiKutusu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.lblBilgiKutusu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBilgiKutusu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBilgiKutusu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.lblBilgiKutusu.Location = new System.Drawing.Point(23, 23);
            this.lblBilgiKutusu.Name = "lblBilgiKutusu";
            this.lblBilgiKutusu.Padding = new System.Windows.Forms.Padding(10);
            this.lblBilgiKutusu.Size = new System.Drawing.Size(383, 73);
            this.lblBilgiKutusu.TabIndex = 11;
            this.lblBilgiKutusu.Text = "Kurallar:\r\n• 4 basamaklı sayı girilir.\r\n• Tüm rakamlar farklı olmalıdır.\r\n• + : r" +
    "akam doğru ve yeri doğru, - : rakam doğru ama yeri yanlış.";
            // 
            // lblSonuclar
            // 
            this.lblSonuclar.AutoSize = true;
            this.lblSonuclar.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblSonuclar.Location = new System.Drawing.Point(21, 281);
            this.lblSonuclar.Name = "lblSonuclar";
            this.lblSonuclar.Size = new System.Drawing.Size(115, 20);
            this.lblSonuclar.TabIndex = 10;
            this.lblSonuclar.Text = "Tahmin Geçmişi";
            // 
            // lstSonuclar
            // 
            this.lstSonuclar.Font = new System.Drawing.Font("Consolas", 10F);
            this.lstSonuclar.FormattingEnabled = true;
            this.lstSonuclar.ItemHeight = 15;
            this.lstSonuclar.Location = new System.Drawing.Point(23, 309);
            this.lstSonuclar.Name = "lstSonuclar";
            this.lstSonuclar.Size = new System.Drawing.Size(383, 229);
            this.lstSonuclar.TabIndex = 9;
            // 
            // lblDurum
            // 
            this.lblDurum.BackColor = System.Drawing.Color.White;
            this.lblDurum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDurum.Location = new System.Drawing.Point(23, 238);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Padding = new System.Windows.Forms.Padding(8);
            this.lblDurum.Size = new System.Drawing.Size(383, 31);
            this.lblDurum.TabIndex = 8;
            this.lblDurum.Text = "Durum";
            // 
            // lblSure
            // 
            this.lblSure.AutoSize = true;
            this.lblSure.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblSure.Location = new System.Drawing.Point(178, 204);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(70, 19);
            this.lblSure.TabIndex = 7;
            this.lblSure.Text = "Süre: 0 sn";
            // 
            // lblHamle
            // 
            this.lblHamle.AutoSize = true;
            this.lblHamle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblHamle.Location = new System.Drawing.Point(23, 204);
            this.lblHamle.Name = "lblHamle";
            this.lblHamle.Size = new System.Drawing.Size(64, 19);
            this.lblHamle.TabIndex = 6;
            this.lblHamle.Text = "Hamle: 0";
            // 
            // btnTahmin
            // 
            this.btnTahmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.btnTahmin.FlatAppearance.BorderSize = 0;
            this.btnTahmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTahmin.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnTahmin.ForeColor = System.Drawing.Color.White;
            this.btnTahmin.Location = new System.Drawing.Point(221, 157);
            this.btnTahmin.Name = "btnTahmin";
            this.btnTahmin.Size = new System.Drawing.Size(185, 34);
            this.btnTahmin.TabIndex = 5;
            this.btnTahmin.Text = "Tahmini Kontrol Et";
            this.btnTahmin.UseVisualStyleBackColor = false;
            this.btnTahmin.Click += new System.EventHandler(this.btnTahmin_Click);
            // 
            // btnBasla
            // 
            this.btnBasla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnBasla.FlatAppearance.BorderSize = 0;
            this.btnBasla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBasla.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnBasla.ForeColor = System.Drawing.Color.White;
            this.btnBasla.Location = new System.Drawing.Point(23, 157);
            this.btnBasla.Name = "btnBasla";
            this.btnBasla.Size = new System.Drawing.Size(185, 34);
            this.btnBasla.TabIndex = 4;
            this.btnBasla.Text = "Yeni Oyun Başlat";
            this.btnBasla.UseVisualStyleBackColor = false;
            this.btnBasla.Click += new System.EventHandler(this.btnBasla_Click);
            // 
            // txtTahmin
            // 
            this.txtTahmin.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtTahmin.Location = new System.Drawing.Point(221, 121);
            this.txtTahmin.MaxLength = 4;
            this.txtTahmin.Name = "txtTahmin";
            this.txtTahmin.Size = new System.Drawing.Size(185, 29);
            this.txtTahmin.TabIndex = 3;
            this.txtTahmin.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTahmin_KeyDown);
            this.txtTahmin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTahmin_KeyPress);
            // 
            // lblTahmin
            // 
            this.lblTahmin.AutoSize = true;
            this.lblTahmin.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblTahmin.Location = new System.Drawing.Point(217, 99);
            this.lblTahmin.Name = "lblTahmin";
            this.lblTahmin.Size = new System.Drawing.Size(52, 19);
            this.lblTahmin.TabIndex = 2;
            this.lblTahmin.Text = "Tahmin";
            // 
            // txtOyuncu
            // 
            this.txtOyuncu.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtOyuncu.Location = new System.Drawing.Point(23, 121);
            this.txtOyuncu.Name = "txtOyuncu";
            this.txtOyuncu.Size = new System.Drawing.Size(185, 29);
            this.txtOyuncu.TabIndex = 1;
            // 
            // lblOyuncu
            // 
            this.lblOyuncu.AutoSize = true;
            this.lblOyuncu.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblOyuncu.Location = new System.Drawing.Point(19, 99);
            this.lblOyuncu.Name = "lblOyuncu";
            this.lblOyuncu.Size = new System.Drawing.Size(81, 19);
            this.lblOyuncu.TabIndex = 0;
            this.lblOyuncu.Text = "Oyuncu Adı";
            // 
            // panelSag
            // 
            this.panelSag.BackColor = System.Drawing.Color.White;
            this.panelSag.Controls.Add(this.progressOrtalama);
            this.panelSag.Controls.Add(this.lblOrtalama);
            this.panelSag.Controls.Add(this.btnYenile);
            this.panelSag.Controls.Add(this.dgvSkorlar);
            this.panelSag.Controls.Add(this.lblSkorBaslik);
            this.panelSag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSag.Location = new System.Drawing.Point(430, 95);
            this.panelSag.Name = "panelSag";
            this.panelSag.Padding = new System.Windows.Forms.Padding(20);
            this.panelSag.Size = new System.Drawing.Size(654, 566);
            this.panelSag.TabIndex = 2;
            // 
            // progressOrtalama
            // 
            this.progressOrtalama.Location = new System.Drawing.Point(24, 87);
            this.progressOrtalama.Name = "progressOrtalama";
            this.progressOrtalama.Size = new System.Drawing.Size(606, 23);
            this.progressOrtalama.TabIndex = 4;
            // 
            // lblOrtalama
            // 
            this.lblOrtalama.AutoSize = true;
            this.lblOrtalama.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblOrtalama.Location = new System.Drawing.Point(20, 58);
            this.lblOrtalama.Name = "lblOrtalama";
            this.lblOrtalama.Size = new System.Drawing.Size(124, 19);
            this.lblOrtalama.TabIndex = 3;
            this.lblOrtalama.Text = "Ortalama Hamle: -";
            // 
            // btnYenile
            // 
            this.btnYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYenile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.btnYenile.FlatAppearance.BorderSize = 0;
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnYenile.ForeColor = System.Drawing.Color.White;
            this.btnYenile.Location = new System.Drawing.Point(485, 21);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(145, 32);
            this.btnYenile.TabIndex = 2;
            this.btnYenile.Text = "Skorları Yenile";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // dgvSkorlar
            // 
            this.dgvSkorlar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSkorlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSkorlar.Location = new System.Drawing.Point(24, 127);
            this.dgvSkorlar.Name = "dgvSkorlar";
            this.dgvSkorlar.Size = new System.Drawing.Size(606, 415);
            this.dgvSkorlar.TabIndex = 1;
            // 
            // lblSkorBaslik
            // 
            this.lblSkorBaslik.AutoSize = true;
            this.lblSkorBaslik.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblSkorBaslik.Location = new System.Drawing.Point(19, 21);
            this.lblSkorBaslik.Name = "lblSkorBaslik";
            this.lblSkorBaslik.Size = new System.Drawing.Size(174, 30);
            this.lblSkorBaslik.TabIndex = 0;
            this.lblSkorBaslik.Text = "En İyi Oyuncular";
            // 
            // oyunTimer
            // 
            this.oyunTimer.Interval = 1000;
            this.oyunTimer.Tick += new System.EventHandler(this.oyunTimer_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1084, 661);
            this.Controls.Add(this.panelSag);
            this.Controls.Add(this.panelSol);
            this.Controls.Add(this.panelUst);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.panelUst.ResumeLayout(false);
            this.panelUst.PerformLayout();
            this.panelSol.ResumeLayout(false);
            this.panelSol.PerformLayout();
            this.panelSag.ResumeLayout(false);
            this.panelSag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
