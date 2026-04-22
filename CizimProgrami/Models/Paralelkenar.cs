/**************************************************************************** 

**					SAKARYA ÜNİVERSİTESİ 

**				BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ 

**				    BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ 

**				   NESNEYE DAYALI PROGRAMLAMA DERSİ 

**					2025-2026 BAHAR DÖNEMİ 

**	 

**				ÖDEV NUMARASI..........: 1

**				ÖĞRENCİ ADI............: Mervan Aksu

**				ÖĞRENCİ NUMARASI.......: B221210379

**              DERSİN ALINDIĞI GRUP...: 1-B

****************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using CizimProgrami.Helpers;

namespace CizimProgrami.Models
{
    public class Paralelkenar : Sekil
    {
        public Nokta2D Nokta1{ get; set; }
        public Nokta2D Nokta2{ get; set; }
        public Nokta2D Nokta3{ get; set; }
        public Nokta2D Nokta4{ get; set; }

        public Paralelkenar()
        {
            Nokta1 = new Nokta2D(50, 100);
            Nokta2 = new Nokta2D(150, 100);
            Nokta3 = new Nokta2D(200, 180);
            Nokta4 = new Nokta2D(100, 180);
            Konum = Nokta1; // Konum, paralelkenarın ilk noktası olarak ayarlanır
        }

        public override void Ciz(Graphics grafik)
        {
            Pen kalem = new Pen(KenarlikRengi, CizgiKalinligi);
            Point[] paralelkenarNoktalari = new Point[]{
                    new Point(Nokta1.X, Nokta1.Y),
                    new Point(Nokta2.X, Nokta2.Y),
                    new Point(Nokta3.X, Nokta3.Y),
                    new Point(Nokta4.X, Nokta4.Y)
                };

            if(DolguRengi != Color.Transparent) 
            {
                Brush firca = new SolidBrush(DolguRengi);
                grafik.FillPolygon(firca, paralelkenarNoktalari);
            }
            grafik.DrawPolygon(kalem, paralelkenarNoktalari);
        }

        public override bool IceriyorMu(Nokta2D nokta)
        {
            return NoktaUcgendemi(nokta, Nokta1, Nokta2, Nokta3) || NoktaUcgendemi(nokta, Nokta1, Nokta3, Nokta4);
        }
        // Noktanın paralelkenar içerisinde olup olmadığını kontrol etmek için 2 üçgene ayırarak ayrı ayrı alan kontrolü yapılır.
        private bool NoktaUcgendemi(Nokta2D p, Nokta2D a, Nokta2D b, Nokta2D c)
        {
            double toplamAlan = AlanHesapla(a, b, c);
            double alan1 = AlanHesapla(p, b, c);
            double alan2 = AlanHesapla(a, p, c);
            double alan3 = AlanHesapla(a, b, p);
            return Math.Abs(toplamAlan - (alan1 + alan2 + alan3)) < 1.0;
        }

        private double AlanHesapla(Nokta2D a, Nokta2D b, Nokta2D c)
        {
            return Math.Abs((a.X * (b.Y - c.Y) + b.X * (c.Y - a.Y) + c.X * (a.Y - b.Y)) / 2.0);
        }
        public override void Tasi(int deltaX, int deltaY)
        {
            Nokta1.X += deltaX;
            Nokta1.Y += deltaY;
            Nokta2.X += deltaX;
            Nokta2.Y += deltaY;
            Nokta3.X += deltaX;
            Nokta3.Y += deltaY;
            Nokta4.X += deltaX;
            Nokta4.Y += deltaY;
        }
    }
}
