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
using CizimProgrami.Models;
using CizimProgrami.Helpers;

namespace CizimProgrami.Services
{
    // Bu sınıf tüm şekilleri yönetebilmek için tasarlanır.
    public class CizimYoneticisi
    {
        // Çizim alanındaki tüm şekilleri tutan liste
        public List<Sekil> Sekiller { get; set; }


        public Sekil SeciliSekil { get; set; }

        public CizimYoneticisi() {
            Sekiller = new List<Sekil>();
        }

        // Yeni bir şekil eklemek için kullanılan metot
        public void SekilEkle(Sekil sekil) {
            Sekiller.Add(sekil);
        }

        // İstenen şekli silmek için kullanılan metot
        public void SekilSil(Sekil sekil) {
            Sekiller.Remove(sekil);
        }

        // Tüm şekilleri silmek için kullanılan metot
        public void Temizle() {
            Sekiller.Clear();
        }

        // Listedeki tüm şekilleri çizmek için kullanılan metot
        public void HepsiniCiz(Graphics grafik) {
            foreach (var sekil in Sekiller) {
                sekil.Ciz(grafik);
            }
        }

        //
        public void SekilSec(Nokta2D nokta)
        {
            SeciliSekil = null;

            for(int i = Sekiller.Count - 1; i >= 0; i--)
            {
                if (Sekiller[i].IceriyorMu(nokta))
                {
                    SeciliSekil = Sekiller[i];
                    break;
                }
            }
        }
    }
}
