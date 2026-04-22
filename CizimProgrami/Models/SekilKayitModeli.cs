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

namespace CizimProgrami.Models
{
    // Bu sınıf, bir şeklin dosyaya kaydedilecek verilerini tutar
    public class SekilKayitModeli
    {
        // Şeklin tipi
        public string SekilTipi { get; set; }

        // Temel konum bilgileri
        public int X { get; set; }
        public int Y { get; set; }

        // Boyut bilgileri
        public int Genislik { get; set; }
        public int Yukseklik { get; set; }
        public int YariCap { get; set; }

        // Çok noktalı şekiller için ek noktalar
        public int X2 { get; set; }
        public int Y2 { get; set; }
        public int X3 { get; set; }
        public int Y3 { get; set; }
        public int X4 { get; set; }
        public int Y4 { get; set; }

        // Renk ve çizgi bilgileri
        public int KenarlikRengiArgb { get; set; }
        public int DolguRengiArgb { get; set; }
        public float CizgiKalinligi { get; set; }
    }
}
