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
    public class Daire : Sekil
    {
        public int yariCap { get; set; }

        public Daire() { yariCap = 50;  }

        // Sekil sınıfındaki Ciz metodunu override ediyoruz
        public override void Ciz(Graphics grafik)
        {
            Pen kalem = new Pen(KenarlikRengi, CizgiKalinligi);

            int cap = yariCap * 2;

            // Dolgu rengi şeffaf değilse, dolgu işlemi yap
            if (DolguRengi != Color.Transparent)
            {
                Brush firca = new SolidBrush(DolguRengi);
                grafik.FillEllipse(firca, Konum.X, Konum.Y, cap, cap);
            }

            grafik.DrawEllipse(kalem, Konum.X, Konum.Y, cap, cap);
        }

        public override bool IceriyorMu(Nokta2D nokta)
        {
            // Merkez noktası hesaplanır
            int merkezX = Konum.X + yariCap;
            int merkezY = Konum.Y + yariCap;

            // Tıklanan noktanın merkeze olan uzaklığı bulunur
            int dx = nokta.X - merkezX;
            int dy = nokta.Y - merkezY;

            // Nokta dairenin içinde ise true döner
            return (dx * dx + dy * dy) <= (yariCap * yariCap);

        }

        public override void Tasi(int deltaX, int deltaY)
        {
            Konum.X += deltaX;
            Konum.Y += deltaY;
        }
    }
}
