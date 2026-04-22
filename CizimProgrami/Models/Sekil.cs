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
using CizimProgrami.Helpers;
using System.Drawing;
    


namespace CizimProgrami.Models
{
    public abstract class Sekil
    {
        public Nokta2D Konum { get; set; }
        public Color KenarlikRengi { get; set; }
        public Color DolguRengi { get; set; }
        public float CizgiKalinligi { get; set; }


        public Sekil()
        {
            Konum = new Nokta2D();
            KenarlikRengi = Color.Black;
            DolguRengi = Color.Transparent;
            CizgiKalinligi = 1.0f;
        }

        public abstract void Ciz(Graphics grafik);
        
        // Bir noktanın şekil içinde olup olmadığını kontrol eden soyut metot
        public abstract bool IceriyorMu(Nokta2D nokta);

        public abstract void Tasi(int deltaX, int deltaY);
    }
}
