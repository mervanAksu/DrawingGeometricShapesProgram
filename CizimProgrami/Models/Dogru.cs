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
using CizimProgrami.Helpers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CizimProgrami.Models
{
    public class Dogru : Sekil
    {
        public Nokta2D BaslangicNoktasi { get; set; }
        public Nokta2D BitisNoktasi { get; set; }
        public Dogru()
        {
            BaslangicNoktasi = new Nokta2D(0, 0);
            BitisNoktasi = new Nokta2D(100, 100);

            Konum = BaslangicNoktasi; // Konum, başlangıç noktası olarak ayarlanır

            DolguRengi = Color.Transparent; // Doğruda dolgu olmayacağı için şeffaf ayarladım
        }
        public override void Ciz(Graphics grafik)
        {
            Pen kalem = new Pen(KenarlikRengi, CizgiKalinligi);

            grafik.DrawLine(
                kalem,
                BaslangicNoktasi.X,
                BaslangicNoktasi.Y,
                BitisNoktasi.X,
                BitisNoktasi.Y
            );
        }

        public override bool IceriyorMu(Nokta2D nokta)
        {
            int tolerans = 5; // Noktanın doğruya yakınlığı için tolerans değeri
            double mesafe = MesafeHesapla(nokta, BaslangicNoktasi, BitisNoktasi);

            return mesafe <= tolerans;

        }

        private double MesafeHesapla(Nokta2D nokta, Nokta2D baslangicNoktasi, Nokta2D bitisNoktasi)
        {
            double A = nokta.X - baslangicNoktasi.X;
            double B = nokta.Y - baslangicNoktasi.Y;
            double C = bitisNoktasi.X - baslangicNoktasi.X;
            double D = bitisNoktasi.Y - baslangicNoktasi.Y;
            double dot = A * C + B * D;
            double len_sq = C * C + D * D;
            double param = (len_sq != 0) ? (dot / len_sq) : -1;
            double xx, yy;
            if (param < 0)
            {
                xx = baslangicNoktasi.X;
                yy = baslangicNoktasi.Y;
            }
            else if (param > 1)
            {
                xx = bitisNoktasi.X;
                yy = bitisNoktasi.Y;
            }
            else
            {
                xx = baslangicNoktasi.X + param * C;
                yy = baslangicNoktasi.Y + param * D;
            }
            double dx = nokta.X - xx;
            double dy = nokta.Y - yy;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public override void Tasi(int deltaX, int deltaY)
        {
            BaslangicNoktasi.X += deltaX;
            BaslangicNoktasi.Y += deltaY;
            BitisNoktasi.X += deltaX;
            BitisNoktasi.Y += deltaY;
        }
    }
}
