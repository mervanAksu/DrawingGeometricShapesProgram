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
using CizimProgrami.Models;

namespace CizimProgrami.Models
{
    // Dikdortgen sınıfından türetilen Kare sınıfı
    public class Kare : Dikdortgen
    {
        public int kenarUzunlugu
        {
            get
            {
                return genislik; 
            }
            set
            {
                // Kare için genislik ve yukseklik aynı olmalıdır
                genislik = value;
                yukseklik = value;
            }
        }
        public Kare()
        {
            kenarUzunlugu = 100; // Varsayılan kenar uzunluğu
        }
    }
}
