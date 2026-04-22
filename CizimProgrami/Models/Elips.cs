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
using System.Drawing.Drawing2D;
using CizimProgrami.Helpers;

namespace CizimProgrami.Models
{
    // Elips sınıfı dikdorgen sınıfından türetilebilirdi ancak farklı tabanda şekiller oldukları için Sekil sınıfından türetmeyi tercih ettim
    public class Elips : Sekil
    {
        public int genislik { get; set; }
        public int yukseklik { get; set; }

        public Elips()
        {
            genislik = 120;
            yukseklik = 80;
        }

        public override void Ciz(Graphics grafik)
        {
            Pen kalem = new Pen(KenarlikRengi, CizgiKalinligi);

            // Dolgu rengi şeffaf değilse, dolgu işlemi yap
            if (DolguRengi != Color.Transparent)
            {
                Brush firca = new SolidBrush(DolguRengi);
                grafik.FillEllipse(firca, Konum.X, Konum.Y, genislik, yukseklik);
            }
            grafik.DrawEllipse(kalem, Konum.X, Konum.Y, genislik, yukseklik);
        }

        public override bool IceriyorMu(Nokta2D nokta)
        {
            if(genislik == 0 || yukseklik == 0)
                return false; // Genislik veya yukseklik sıfırsa, nokta içermez

            double merkezX = Konum.X + genislik / 2.0;
            double merkezY = Konum.Y + yukseklik / 2.0;

            double dx = (nokta.X - merkezX) / (genislik/2.0);
            double dy = (nokta.Y - merkezY) / (yukseklik/2.0);
            return (dx * dx + dy * dy) <= 1;
        }

        public override void Tasi(int deltaX, int deltaY)
        {
            Konum.X += deltaX;
            Konum.Y += deltaY;
        }
    }
}
