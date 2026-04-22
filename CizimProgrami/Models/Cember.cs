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

namespace CizimProgrami.Models
{
    public class Cember : Daire
    {
        public Cember()
        {
            DolguRengi = Color.Transparent; // Çemberin içi dolu olmamalı
        }
        // Çizim işlemini kontrol altına alıyoruz
        public override void Ciz(Graphics grafik)
        {
            DolguRengi = Color.Transparent; // Her durumda çemberin içinin boş olması garanti altına alınıyor.
            base.Ciz(grafik); // Daire sınıfının çizim metodunu çağırarak çemberi çiziyoruz
        }
    }
}
