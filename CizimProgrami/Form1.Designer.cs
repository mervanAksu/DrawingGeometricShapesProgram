namespace CizimProgrami
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelCizimAlani = new System.Windows.Forms.Panel();
            this.btnYukle = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.chkDolgu = new System.Windows.Forms.CheckBox();
            this.nudCizgiKalinligi = new System.Windows.Forms.NumericUpDown();
            this.btnDolguRengi = new System.Windows.Forms.Button();
            this.btnKenarlikRengi = new System.Windows.Forms.Button();
            this.btnDogru = new System.Windows.Forms.Button();
            this.btnDaire = new System.Windows.Forms.Button();
            this.btnKare = new System.Windows.Forms.Button();
            this.btnDikdortgen = new System.Windows.Forms.Button();
            this.btnCember = new System.Windows.Forms.Button();
            this.btnElips = new System.Windows.Forms.Button();
            this.btnUcgen = new System.Windows.Forms.Button();
            this.btnParalelkenar = new System.Windows.Forms.Button();
            this.panelCizimAlani.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCizgiKalinligi)).BeginInit();
            this.SuspendLayout();
            // 
            // panelCizimAlani
            // 
            this.panelCizimAlani.Controls.Add(this.btnParalelkenar);
            this.panelCizimAlani.Controls.Add(this.btnUcgen);
            this.panelCizimAlani.Controls.Add(this.btnElips);
            this.panelCizimAlani.Controls.Add(this.btnCember);
            this.panelCizimAlani.Controls.Add(this.btnYukle);
            this.panelCizimAlani.Controls.Add(this.btnKaydet);
            this.panelCizimAlani.Controls.Add(this.chkDolgu);
            this.panelCizimAlani.Controls.Add(this.nudCizgiKalinligi);
            this.panelCizimAlani.Controls.Add(this.btnDolguRengi);
            this.panelCizimAlani.Controls.Add(this.btnKenarlikRengi);
            this.panelCizimAlani.Controls.Add(this.btnDogru);
            this.panelCizimAlani.Controls.Add(this.btnDaire);
            this.panelCizimAlani.Controls.Add(this.btnKare);
            this.panelCizimAlani.Controls.Add(this.btnDikdortgen);
            this.panelCizimAlani.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCizimAlani.Location = new System.Drawing.Point(0, 0);
            this.panelCizimAlani.Name = "panelCizimAlani";
            this.panelCizimAlani.Size = new System.Drawing.Size(1335, 545);
            this.panelCizimAlani.TabIndex = 0;
            this.panelCizimAlani.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCizimAlani_Paint);
            this.panelCizimAlani.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelCizimAlani_MouseDown);
            this.panelCizimAlani.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelCizimAlani_MouseMove);
            this.panelCizimAlani.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panelCizimAlani_MouseUp);
            // 
            // btnYukle
            // 
            this.btnYukle.Location = new System.Drawing.Point(926, 12);
            this.btnYukle.Name = "btnYukle";
            this.btnYukle.Size = new System.Drawing.Size(75, 29);
            this.btnYukle.TabIndex = 9;
            this.btnYukle.Text = "Yükle";
            this.btnYukle.UseVisualStyleBackColor = true;
            this.btnYukle.Click += new System.EventHandler(this.btnYukle_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(808, 12);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(75, 29);
            this.btnKaydet.TabIndex = 8;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // chkDolgu
            // 
            this.chkDolgu.AutoSize = true;
            this.chkDolgu.Location = new System.Drawing.Point(682, 17);
            this.chkDolgu.Name = "chkDolgu";
            this.chkDolgu.Size = new System.Drawing.Size(65, 20);
            this.chkDolgu.TabIndex = 7;
            this.chkDolgu.Text = "Dolgu";
            this.chkDolgu.UseVisualStyleBackColor = true;
            this.chkDolgu.CheckedChanged += new System.EventHandler(this.chkDolgu_CheckedChanged);
            // 
            // nudCizgiKalinligi
            // 
            this.nudCizgiKalinligi.Location = new System.Drawing.Point(207, 19);
            this.nudCizgiKalinligi.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudCizgiKalinligi.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCizgiKalinligi.Name = "nudCizgiKalinligi";
            this.nudCizgiKalinligi.Size = new System.Drawing.Size(120, 22);
            this.nudCizgiKalinligi.TabIndex = 6;
            this.nudCizgiKalinligi.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudCizgiKalinligi.ValueChanged += new System.EventHandler(this.nudCizgiKalinligi_ValueChanged);
            // 
            // btnDolguRengi
            // 
            this.btnDolguRengi.Location = new System.Drawing.Point(376, 12);
            this.btnDolguRengi.Name = "btnDolguRengi";
            this.btnDolguRengi.Size = new System.Drawing.Size(113, 29);
            this.btnDolguRengi.TabIndex = 5;
            this.btnDolguRengi.Text = "Dolgu Rengi";
            this.btnDolguRengi.UseVisualStyleBackColor = true;
            this.btnDolguRengi.Click += new System.EventHandler(this.btnDolguRengi_Click);
            // 
            // btnKenarlikRengi
            // 
            this.btnKenarlikRengi.Location = new System.Drawing.Point(534, 12);
            this.btnKenarlikRengi.Name = "btnKenarlikRengi";
            this.btnKenarlikRengi.Size = new System.Drawing.Size(113, 29);
            this.btnKenarlikRengi.TabIndex = 4;
            this.btnKenarlikRengi.Text = "Kenar Rengi";
            this.btnKenarlikRengi.UseVisualStyleBackColor = true;
            this.btnKenarlikRengi.Click += new System.EventHandler(this.btnKenarlikRengi_Click);
            // 
            // btnDogru
            // 
            this.btnDogru.Location = new System.Drawing.Point(12, 166);
            this.btnDogru.Name = "btnDogru";
            this.btnDogru.Size = new System.Drawing.Size(114, 29);
            this.btnDogru.TabIndex = 3;
            this.btnDogru.Text = "Doğru";
            this.btnDogru.UseVisualStyleBackColor = true;
            this.btnDogru.Click += new System.EventHandler(this.btnDogru_Click);
            // 
            // btnDaire
            // 
            this.btnDaire.Location = new System.Drawing.Point(12, 111);
            this.btnDaire.Name = "btnDaire";
            this.btnDaire.Size = new System.Drawing.Size(114, 29);
            this.btnDaire.TabIndex = 2;
            this.btnDaire.Text = "Daire";
            this.btnDaire.UseVisualStyleBackColor = true;
            this.btnDaire.Click += new System.EventHandler(this.btnDaire_Click);
            // 
            // btnKare
            // 
            this.btnKare.Location = new System.Drawing.Point(12, 60);
            this.btnKare.Name = "btnKare";
            this.btnKare.Size = new System.Drawing.Size(114, 29);
            this.btnKare.TabIndex = 1;
            this.btnKare.Text = "Kare";
            this.btnKare.UseVisualStyleBackColor = true;
            this.btnKare.Click += new System.EventHandler(this.btnKare_Click);
            // 
            // btnDikdortgen
            // 
            this.btnDikdortgen.Location = new System.Drawing.Point(12, 12);
            this.btnDikdortgen.Name = "btnDikdortgen";
            this.btnDikdortgen.Size = new System.Drawing.Size(114, 29);
            this.btnDikdortgen.TabIndex = 0;
            this.btnDikdortgen.Text = "Dikdörtgen";
            this.btnDikdortgen.UseVisualStyleBackColor = true;
            this.btnDikdortgen.Click += new System.EventHandler(this.btnDikdortgen_Click);
            // 
            // btnCember
            // 
            this.btnCember.Location = new System.Drawing.Point(12, 220);
            this.btnCember.Name = "btnCember";
            this.btnCember.Size = new System.Drawing.Size(114, 30);
            this.btnCember.TabIndex = 10;
            this.btnCember.Text = "Çember";
            this.btnCember.UseVisualStyleBackColor = true;
            this.btnCember.Click += new System.EventHandler(this.btnCember_Click);
            // 
            // btnElips
            // 
            this.btnElips.Location = new System.Drawing.Point(12, 273);
            this.btnElips.Name = "btnElips";
            this.btnElips.Size = new System.Drawing.Size(114, 30);
            this.btnElips.TabIndex = 11;
            this.btnElips.Text = "Elips";
            this.btnElips.UseVisualStyleBackColor = true;
            this.btnElips.Click += new System.EventHandler(this.btnElips_Click);
            // 
            // btnUcgen
            // 
            this.btnUcgen.Location = new System.Drawing.Point(12, 326);
            this.btnUcgen.Name = "btnUcgen";
            this.btnUcgen.Size = new System.Drawing.Size(114, 30);
            this.btnUcgen.TabIndex = 12;
            this.btnUcgen.Text = "Üçgen";
            this.btnUcgen.UseVisualStyleBackColor = true;
            this.btnUcgen.Click += new System.EventHandler(this.btnUcgen_Click);
            // 
            // btnParalelkenar
            // 
            this.btnParalelkenar.Location = new System.Drawing.Point(12, 383);
            this.btnParalelkenar.Name = "btnParalelkenar";
            this.btnParalelkenar.Size = new System.Drawing.Size(114, 30);
            this.btnParalelkenar.TabIndex = 13;
            this.btnParalelkenar.Text = "Paralelkenar";
            this.btnParalelkenar.UseVisualStyleBackColor = true;
            this.btnParalelkenar.Click += new System.EventHandler(this.btnParalelkenar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1335, 545);
            this.Controls.Add(this.panelCizimAlani);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panelCizimAlani.ResumeLayout(false);
            this.panelCizimAlani.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCizgiKalinligi)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelCizimAlani;
        private System.Windows.Forms.Button btnDogru;
        private System.Windows.Forms.Button btnDaire;
        private System.Windows.Forms.Button btnKare;
        private System.Windows.Forms.Button btnDikdortgen;
        private System.Windows.Forms.CheckBox chkDolgu;
        private System.Windows.Forms.NumericUpDown nudCizgiKalinligi;
        private System.Windows.Forms.Button btnDolguRengi;
        private System.Windows.Forms.Button btnKenarlikRengi;
        private System.Windows.Forms.Button btnYukle;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnParalelkenar;
        private System.Windows.Forms.Button btnUcgen;
        private System.Windows.Forms.Button btnElips;
        private System.Windows.Forms.Button btnCember;
    }
}

