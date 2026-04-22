using System;
using System.Drawing;
using System.Windows.Forms;
using CizimProgrami.Services;
using CizimProgrami.Helpers;
using CizimProgrami.Models;

namespace CizimProgrami
{
    public partial class Form1 : Form
    {
        // Tüm şekilleri yöneten nesne
        private CizimYoneticisi cizimYoneticisi;
        // Çizim işleminin başlayıp başlamadığını tutar
        private bool cizimYapiliyorMu = false;

        // Mouse'a ilk basılan noktayı tutar
        private Nokta2D baslangicNoktasi;

        // Geçici önizleme için kullanılacak dikdörtgen
        private Sekil geciciSekil;

        // Kullanıcının seçtiği kenarlık rengi
        private Color seciliKenarlikRengi = Color.Red;

        // Kullanıcının seçtiği dolgu rengi
        private Color seciliDolguRengi = Color.LightBlue;

        // Kullanıcının seçtiği çizgi kalınlığı
        private float seciliCizgiKalinligi = 2;

        // Dolgu uygulanıp uygulanmayacağını belirler
        private bool dolguAktifMi = false;

        // Taşıma işleminin aktif olup olmadığını belirler
        private bool tasimaYapiliyorMu = false;

        // Taşıma işlemi sırasında mouse'un son konumunu tutar
        private Nokta2D sonMouseKonumu;

        // Mouse'un gerçekten hareket edip etmediğini kontrol eder
        private bool mouseHareketEttiMi = false;

        private SekilTipi seciliSekilTipi = SekilTipi.Dikdortgen;

        public Form1()
        {
            InitializeComponent();

            cizimYoneticisi = new CizimYoneticisi();
        }

        private void panelCizimAlani_Paint(object sender, PaintEventArgs e)
        {
            cizimYoneticisi.HepsiniCiz(e.Graphics);

            if(geciciSekil != null)
            {
                geciciSekil.Ciz(e.Graphics);
            }
        }

        private void panelCizimAlani_MouseDown(object sender, MouseEventArgs e)
        {
            // Sol click basıldıysa çizim başlatılır
            if(e.Button == MouseButtons.Left)
            {
                Nokta2D tiklananNokta = new Nokta2D(e.X, e.Y);

                // Önce tıklanan yerde bir şekil var mı kontrol edilir
                cizimYoneticisi.SekilSec(tiklananNokta);

                if (cizimYoneticisi.SeciliSekil != null)
                {
                    // Eğer bir şekil seçildiyse taşıma işlemi başlatılır
                    tasimaYapiliyorMu = true;
                    sonMouseKonumu = tiklananNokta;
                }
                else
                {
                    // Hiçbir şekil seçilmediyse yeni bir şekil çizimi başlatılır
                    cizimYapiliyorMu = true;
                    baslangicNoktasi = new Nokta2D(e.X, e.Y);
                    mouseHareketEttiMi = false; // Mouse hareketini sıfırla
                }

                switch (seciliSekilTipi)
                {
                    case SekilTipi.Dikdortgen:
                        geciciSekil = new Dikdortgen()
                        {
                            Konum = new Nokta2D(e.X, e.Y),
                            genislik = 0,
                            yukseklik = 0,
                            KenarlikRengi = seciliKenarlikRengi,
                            DolguRengi = dolguAktifMi ? seciliDolguRengi : Color.Transparent,
                            CizgiKalinligi = seciliCizgiKalinligi
                        };
                        break;
                    case SekilTipi.Kare:
                        geciciSekil = new Kare()
                        {
                            Konum = new Nokta2D(e.X, e.Y),
                            KenarlikRengi = seciliKenarlikRengi,
                            DolguRengi = dolguAktifMi ? seciliDolguRengi : Color.Transparent,
                            CizgiKalinligi = seciliCizgiKalinligi,
                            kenarUzunlugu = 0
                            
                        };
                        break;

                    case SekilTipi.Daire:
                        geciciSekil = new Daire()
                        {
                            Konum = new Nokta2D(e.X, e.Y),
                            yariCap = 0,
                            KenarlikRengi = seciliKenarlikRengi,
                            DolguRengi = dolguAktifMi ? seciliDolguRengi : Color.Transparent,
                            CizgiKalinligi = seciliCizgiKalinligi
                        };
                        break;

                    case SekilTipi.Dogru:
                        geciciSekil = new Dogru()
                        {
                            BaslangicNoktasi = new Nokta2D(e.X, e.Y),
                            BitisNoktasi = new Nokta2D(e.X, e.Y),
                            KenarlikRengi = seciliKenarlikRengi,
                            CizgiKalinligi = seciliCizgiKalinligi
                        };
                        break;
                    case SekilTipi.Cember:
                        geciciSekil = new Cember()
                        {
                            Konum = new Nokta2D(e.X, e.Y),
                            yariCap = 0,
                            KenarlikRengi = seciliKenarlikRengi,
                            DolguRengi = dolguAktifMi ? seciliDolguRengi : Color.Transparent,
                            CizgiKalinligi = seciliCizgiKalinligi
                        };
                        break;
                    case SekilTipi.Elips:
                        geciciSekil = new Elips()
                        {
                            Konum = new Nokta2D(e.X, e.Y),
                            genislik = 0,
                            yukseklik = 0,
                            KenarlikRengi = seciliKenarlikRengi,
                            DolguRengi = dolguAktifMi ? seciliDolguRengi : Color.Transparent,
                            CizgiKalinligi = seciliCizgiKalinligi
                        };
                        break;
                    case SekilTipi.Ucgen:
                        geciciSekil = new Ucgen()
                        {
                            KenarlikRengi = seciliKenarlikRengi,
                            DolguRengi = dolguAktifMi ? seciliDolguRengi : Color.Transparent,
                            CizgiKalinligi = seciliCizgiKalinligi
                        };
                        break;
                    case SekilTipi.Paralelkenar:
                        geciciSekil = new Paralelkenar()
                        {
                            KenarlikRengi = seciliKenarlikRengi,
                            DolguRengi = dolguAktifMi ? seciliDolguRengi : Color.Transparent,
                            CizgiKalinligi = seciliCizgiKalinligi
                        };
                        break;

                }
            }
            panelCizimAlani.Invalidate();
        }

        private void panelCizimAlani_MouseMove(object sender, MouseEventArgs e)
        {
            // Eğer taşıma işlemi yapılıyorsa seçili şekil mouse hareketine göre taşınır
            if(tasimaYapiliyorMu && cizimYoneticisi.SeciliSekil != null)
            {
                int deltaX = e.X - sonMouseKonumu.X;
                int deltaY = e.Y - sonMouseKonumu.Y;
                cizimYoneticisi.SeciliSekil.Tasi(deltaX, deltaY);
                sonMouseKonumu = new Nokta2D(e.X, e.Y);
                panelCizimAlani.Invalidate();
                return;
            }

            // Eğer çizim aktif değilse işlem yapma
            if (cizimYapiliyorMu == false || geciciSekil == null) return;

            if (Math.Abs(e.X - baslangicNoktasi.X) > 0 || Math.Abs(e.Y - baslangicNoktasi.Y) > 0)
            {
                mouseHareketEttiMi = true;
            }

            // Sol üst köşe hesaplanır
            int x = Math.Min(baslangicNoktasi.X, e.X);
            int y = Math.Min(baslangicNoktasi.Y, e.Y);

            // Genişlik ve yükseklik hesaplanır
            int genislik = Math.Abs(e.X - baslangicNoktasi.X);
            int yukseklik = Math.Abs(e.Y - baslangicNoktasi.Y);

            if(geciciSekil is Dikdortgen dikdortgen && !(geciciSekil is Kare))
            {
                dikdortgen.Konum.X = x;
                dikdortgen.Konum.Y = y;
                dikdortgen.genislik = genislik;
                dikdortgen.yukseklik = yukseklik;
            }
            else if(geciciSekil is Kare kare)
            {
                int kenar = Math.Min(genislik, yukseklik);
                kare.Konum.X = x;
                kare.Konum.Y = y;
                kare.kenarUzunlugu = kenar;
            }
            else if (geciciSekil is Cember cember)
            {
                int cap = Math.Min(genislik, yukseklik);
                cember.Konum.X = x;
                cember.Konum.Y = y;
                cember.yariCap = cap / 2;
            }
            else if(geciciSekil is Daire daire)
            {
                int cap = Math.Min(genislik, yukseklik);
                daire.Konum.X = x;
                daire.Konum.Y = y;
                daire.yariCap = cap / 2;
            }
            else if (geciciSekil is Dogru dogru)
            {
                dogru.BitisNoktasi.X = e.X;
                dogru.BitisNoktasi.Y = e.Y;
            }
            
            else if(geciciSekil is Elips elips)
            {
                elips.Konum.X = x;
                elips.Konum.Y = y;
                elips.genislik = genislik;
                elips.yukseklik = yukseklik;
            }
            else if(geciciSekil is Ucgen ucgen)
            {
                ucgen.Nokta1 = new Nokta2D(x + genislik / 2, y);
                ucgen.Nokta2 = new Nokta2D(x, y + genislik);
                ucgen.Nokta3 = new Nokta2D(x + genislik, y + yukseklik);
                ucgen.Konum = ucgen.Nokta1; // Konum olarak ilk noktayı kullanabiliriz
            }
            else if(geciciSekil is Paralelkenar paralelkenar)
            {
                int kaymaMiktari = genislik / 4; // Paralelkenarın üst kenarının ne kadar kayacağını belirler
                paralelkenar.Nokta1 = new Nokta2D(x + kaymaMiktari, y);
                paralelkenar.Nokta2 = new Nokta2D(x + genislik, y);
                paralelkenar.Nokta3 = new Nokta2D(x + genislik - kaymaMiktari, y + yukseklik);
                paralelkenar.Nokta4  = new Nokta2D(x, y + yukseklik);
                paralelkenar.Konum = paralelkenar.Nokta1; // Konum olarak üst sol noktayı kullanabiliriz
            }

            // Pnael yeniden çizilir.
            panelCizimAlani.Invalidate();
        }

        private void panelCizimAlani_MouseUp(object sender, MouseEventArgs e)
        {

            if(tasimaYapiliyorMu)
            {
                tasimaYapiliyorMu = false;
                return;

            }

            if (cizimYapiliyorMu && geciciSekil != null)
            {
                // Mouse hiç hareket etmediyse şekil eklemez
                if(!mouseHareketEttiMi)
                {
                    geciciSekil = null;
                    cizimYapiliyorMu = false;
                    panelCizimAlani.Invalidate();
                    return;
                }

                bool sekilGecerliMi = false;

                if (geciciSekil is Dikdortgen dikdortgen && !(geciciSekil is Kare))
                {
                    sekilGecerliMi = dikdortgen.genislik > 0 && dikdortgen.yukseklik > 0;
                }
                else if (geciciSekil is Kare kare)
                {
                    sekilGecerliMi = kare.kenarUzunlugu > 0;
                }
                else if (geciciSekil is Daire daire)
                {
                    sekilGecerliMi = daire.yariCap > 0;
                }
                else if (geciciSekil is Dogru dogru)
                {
                    sekilGecerliMi =
                        dogru.BaslangicNoktasi.X != dogru.BitisNoktasi.X ||
                        dogru.BaslangicNoktasi.Y != dogru.BitisNoktasi.Y;
                }
                else if (geciciSekil is Cember cember)
                {
                    sekilGecerliMi = cember.yariCap > 0;
                }
                else if (geciciSekil is Elips elips)
                {
                    sekilGecerliMi = elips.genislik > 0 && elips.yukseklik > 0;
                }
                else if (geciciSekil is Ucgen ucgen)
                {
                    sekilGecerliMi =
                        ucgen.Nokta1 != null &&
                        ucgen.Nokta2 != null &&
                        ucgen.Nokta3 != null &&
                        !(ucgen.Nokta1.X == ucgen.Nokta2.X && ucgen.Nokta1.Y == ucgen.Nokta2.Y);
                }
                else if (geciciSekil is Paralelkenar paralelkenar)
                {
                    sekilGecerliMi =
                        paralelkenar.Nokta1 != null &&
                        paralelkenar.Nokta2 != null &&
                        paralelkenar.Nokta3 != null &&
                        paralelkenar.Nokta4 != null &&
                        !(paralelkenar.Nokta1.X == paralelkenar.Nokta2.X && paralelkenar.Nokta1.Y == paralelkenar.Nokta2.Y);
                }

                if (sekilGecerliMi)
                {
                    cizimYoneticisi.SekilEkle(geciciSekil);
                }

                geciciSekil = null;
                cizimYapiliyorMu = false;
                panelCizimAlani.Invalidate();
            }
        }

        private void btnDikdortgen_Click(object sender, EventArgs e)
        {
            seciliSekilTipi = SekilTipi.Dikdortgen;
        }

        private void btnKare_Click(object sender, EventArgs e)
        {
            seciliSekilTipi = SekilTipi.Kare;
        }

        private void btnDaire_Click(object sender, EventArgs e)
        {
            seciliSekilTipi = SekilTipi.Daire;
        }

        private void btnDogru_Click(object sender, EventArgs e)
        {
            seciliSekilTipi = SekilTipi.Dogru;
        }

        private void btnDolguRengi_Click(object sender, EventArgs e)
        {
            ColorDialog renkSecici = new ColorDialog();

            if (renkSecici.ShowDialog() == DialogResult.OK)
            {
                seciliDolguRengi = renkSecici.Color;
                btnDolguRengi.BackColor = seciliDolguRengi;
            }
        }

        private void btnKenarlikRengi_Click(object sender, EventArgs e)
        {
            ColorDialog renkSecici = new ColorDialog();

            if(renkSecici.ShowDialog() == DialogResult.OK)
            {
                seciliKenarlikRengi = renkSecici.Color;
                btnKenarlikRengi.BackColor = seciliKenarlikRengi;
            }
        }

        private void chkDolgu_CheckedChanged(object sender, EventArgs e)
        {
            dolguAktifMi = chkDolgu.Checked;
        }

        private void nudCizgiKalinligi_ValueChanged(object sender, EventArgs e)
        {
            seciliCizgiKalinligi = (float)nudCizgiKalinligi.Value;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "JSON Dosyası|*.json";

            if(saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                DosyaIslemServisi servis = new DosyaIslemServisi();
                servis.Kaydet(saveFileDialog.FileName, cizimYoneticisi.Sekiller);
            }
        }

        private void btnYukle_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JSON Dosyası|*.json";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                DosyaIslemServisi servis = new DosyaIslemServisi();

                var sekiller = servis.Yukle(dialog.FileName);

                cizimYoneticisi.Temizle();

                foreach (var s in sekiller)
                {
                    cizimYoneticisi.SekilEkle(s);
                }

                panelCizimAlani.Invalidate();
            }
        }

        //private void panelCizimAlani_MouseClick(object sender, MouseEventArgs e)
        //{
        //    cizimYoneticisi.SekilSec(new Nokta2D(e.X, e.Y));
        //    panelCizimAlani.Invalidate();
        //}

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if(keyData == Keys.Delete)
            {
                if(cizimYoneticisi.SeciliSekil != null)
                {
                    cizimYoneticisi.Sekiller.Remove(cizimYoneticisi.SeciliSekil);
                    cizimYoneticisi.SeciliSekil = null;
                    panelCizimAlani.Invalidate();
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnCember_Click(object sender, EventArgs e)
        {
            seciliSekilTipi = SekilTipi.Cember;
        }

        private void btnElips_Click(object sender, EventArgs e)
        {
            seciliSekilTipi = SekilTipi.Elips;
        }

        private void btnUcgen_Click(object sender, EventArgs e)
        {
            seciliSekilTipi = SekilTipi.Ucgen;
        }

        private void btnParalelkenar_Click(object sender, EventArgs e)
        {
            seciliSekilTipi = SekilTipi.Paralelkenar;
        }
    }
}