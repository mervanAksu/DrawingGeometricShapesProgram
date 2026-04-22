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
using System.Collections.Generic;

namespace CizimProgrami.Models
{
    // Bu sınıf, bir çizim dosyasının tamamını temsil eder
    public class CizimKayitModeli
    {
        // Dosyadaki tüm şekiller burada tutulur
        public List<SekilKayitModeli> Sekiller { get; set; }

        public CizimKayitModeli()
        {
            Sekiller = new List<SekilKayitModeli>();
        }
    }
}