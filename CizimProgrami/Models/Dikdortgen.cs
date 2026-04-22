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
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CizimProgrami.Helpers;

namespace CizimProgrami.Models
{
    // Sekil sınıfından türetilen Dikdortgen sınıfı
    public class Dikdortgen : Sekil
    {
        public int genislik { get; set; }
        public int yukseklik { get; set; }

        // Constructor
        public Dikdortgen()
        {
            genislik = 100;
            yukseklik = 50;
        }
        // Sekil sınıfındaki Ciz metodunu override ederek dikdörtgeni çizen kod
        public override void Ciz(Graphics grafik)
        {
            // Kenarlık için kalem oluştur
            Pen kalem = new Pen(KenarlikRengi, CizgiKalinligi);

            // Dolgu rengi şeffaf değilse, dolgu işlemi yap
            if (DolguRengi != Color.Transparent)
            {
                Brush firca = new SolidBrush(DolguRengi);
                grafik.FillRectangle(firca, Konum.X, Konum.Y, genislik, yukseklik);
            }
            // Kenarlıkları çiz
            grafik.DrawRectangle(kalem, Konum.X, Konum.Y, genislik, yukseklik);
        }

        public override bool IceriyorMu(Nokta2D nokta)
        {
            return nokta.X >= Konum.X && nokta.X <= Konum.X + genislik &&
                   nokta.Y >= Konum.Y && nokta.Y <= Konum.Y + yukseklik;
        }

        public override void Tasi(int deltaX, int deltaY)
        {
            Konum.X += deltaX;
            Konum.Y += deltaY;
        }
    }
}
