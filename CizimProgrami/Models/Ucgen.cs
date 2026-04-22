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
    public class Ucgen : Sekil
    {
        public Nokta2D Nokta1 { get; set; }
        public Nokta2D Nokta2 { get; set; }
        public Nokta2D Nokta3 { get; set; }
        public Ucgen()
        {
            Nokta1 = new Nokta2D(50, 150);
            Nokta2 = new Nokta2D(150, 150);
            Nokta3 = new Nokta2D(100, 50);
            Konum = Nokta1; // Konum, üçgenin ilk noktası olarak ayarlanır
        }

        public override void Ciz(Graphics grafik)
        {
            Pen kalem = new Pen(KenarlikRengi, CizgiKalinligi);
            Point[] ucgenNoktalari = new Point[]{
                    new Point(Nokta1.X, Nokta1.Y),
                    new Point(Nokta2.X, Nokta2.Y),
                    new Point(Nokta3.X, Nokta3.Y)
                };

            // Dolgu rengi şeffaf değilse, dolgu işlemi yap
            if (DolguRengi != Color.Transparent)
            {
                Brush firca = new SolidBrush(DolguRengi);
                grafik.FillPolygon(firca, ucgenNoktalari);
            }
            grafik.DrawPolygon(kalem, ucgenNoktalari);
        }

        public override bool IceriyorMu(Nokta2D nokta)
        {
            double toplamAlan = AlanHesapla(Nokta1, Nokta2, Nokta3);

            double alan1 = AlanHesapla(nokta, Nokta2, Nokta3);
            double alan2 = AlanHesapla(Nokta1, nokta, Nokta3);
            double alan3 = AlanHesapla(Nokta1, Nokta2, nokta);

            return Math.Abs(toplamAlan - (alan1 + alan2 + alan3)) < 1.0; // Küçük bir toleransla karşılaştırma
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
        }
    }
}
