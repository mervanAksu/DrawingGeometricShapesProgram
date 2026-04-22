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
using System.Drawing;
using System.IO;
using Newtonsoft.Json;
using CizimProgrami.Models;

namespace CizimProgrami.Services
{
    public class DosyaIslemServisi
    {
        // Şekilleri JSON dosyasına kaydeder
        public void Kaydet(string dosyaYolu, List<Sekil> sekiller)
        {
            CizimKayitModeli cizim = new CizimKayitModeli();

            foreach (var sekil in sekiller)
            {
                SekilKayitModeli kayit = new SekilKayitModeli();

                // Ortak bilgiler
                kayit.X = sekil.Konum.X;
                kayit.Y = sekil.Konum.Y;
                kayit.KenarlikRengiArgb = sekil.KenarlikRengi.ToArgb();
                kayit.DolguRengiArgb = sekil.DolguRengi.ToArgb();
                kayit.CizgiKalinligi = sekil.CizgiKalinligi;

                // Tür bazlı bilgiler
                if (sekil is Kare k)
                {
                    kayit.SekilTipi = "Kare";
                    kayit.Genislik = k.genislik;
                    kayit.Yukseklik = k.yukseklik;
                }
                else if (sekil is Dikdortgen d)
                {
                    kayit.SekilTipi = "Dikdortgen";
                    kayit.Genislik = d.genislik;
                    kayit.Yukseklik = d.yukseklik;
                }
                else if(sekil is Cember cember)
                {
                    kayit.SekilTipi = "Cember";
                    kayit.YariCap = cember.yariCap;
                }
                else if (sekil is Daire daire)
                {
                    kayit.SekilTipi = "Daire";
                    kayit.YariCap = daire.yariCap;
                }
                else if(sekil is Elips elips)
                {
                    kayit.SekilTipi = "Elips";
                    kayit.Genislik = elips.genislik;
                    kayit.Yukseklik = elips.yukseklik;
                }
                else if (sekil is Dogru dogru)
                {
                    kayit.SekilTipi = "Dogru";
                    kayit.X = dogru.BaslangicNoktasi.X;
                    kayit.Y = dogru.BaslangicNoktasi.Y;
                    kayit.X2 = dogru.BitisNoktasi.X;
                    kayit.Y2 = dogru.BitisNoktasi.Y;
                }
                else if (sekil is Ucgen u)
                {
                    kayit.SekilTipi = "Ucgen";
                    kayit.X = u.Nokta1.X;
                    kayit.Y = u.Nokta1.Y;
                    kayit.X2 = u.Nokta2.X;
                    kayit.Y2 = u.Nokta2.Y;
                    kayit.X3 = u.Nokta3.X;
                    kayit.Y3 = u.Nokta3.Y;
                }
                else if (sekil is Paralelkenar p)
                {
                    kayit.SekilTipi = "Paralelkenar";
                    kayit.X = p.Nokta1.X;
                    kayit.Y = p.Nokta1.Y;
                    kayit.X2 = p.Nokta2.X;
                    kayit.Y2 = p.Nokta2.Y;
                    kayit.X3 = p.Nokta3.X;
                    kayit.Y3 = p.Nokta3.Y;
                    kayit.X4 = p.Nokta4.X;
                    kayit.Y4 = p.Nokta4.Y;
                }

                cizim.Sekiller.Add(kayit);
            }

            string json = JsonConvert.SerializeObject(cizim, Formatting.Indented);
            File.WriteAllText(dosyaYolu, json);
        }

        // JSON dosyasından şekilleri yükler
        public List<Sekil> Yukle(string dosyaYolu)
        {
            string json = File.ReadAllText(dosyaYolu);

            CizimKayitModeli cizim = JsonConvert.DeserializeObject<CizimKayitModeli>(json);

            List<Sekil> sekiller = new List<Sekil>();

            foreach (var kayit in cizim.Sekiller)
            {
                Sekil sekil = null;

                switch (kayit.SekilTipi)
                {
                    case "Dikdortgen":
                        sekil = new Dikdortgen()
                        {
                            Konum = new Helpers.Nokta2D(kayit.X, kayit.Y),
                            genislik = kayit.Genislik,
                            yukseklik = kayit.Yukseklik
                        };
                        break;

                    case "Kare":
                        sekil = new Kare()
                        {
                            Konum = new Helpers.Nokta2D(kayit.X, kayit.Y),
                            kenarUzunlugu = kayit.Genislik // Kare için genislik ve yukseklik aynı
                        };
                        break;

                    case "Daire":
                        sekil = new Daire()
                        {
                            Konum = new Helpers.Nokta2D(kayit.X, kayit.Y),
                            yariCap = kayit.YariCap
                        };
                        break;
                    case "Cember":
                        sekil = new Cember()
                        {
                            Konum = new Helpers.Nokta2D(kayit.X, kayit.Y),
                            yariCap = kayit.YariCap
                        };
                        break;

                    case "Elips":
                        sekil = new Elips()
                        {
                            Konum = new Helpers.Nokta2D(kayit.X, kayit.Y),
                            genislik = kayit.Genislik,
                            yukseklik = kayit.Yukseklik
                        };
                        break;

                    case "Dogru":
                        sekil = new Dogru()
                        {
                            BaslangicNoktasi = new Helpers.Nokta2D(kayit.X, kayit.Y),
                            BitisNoktasi = new Helpers.Nokta2D(kayit.X2, kayit.Y2)
                        };
                        break;

                    case "Ucgen":
                        sekil = new Ucgen()
                        {
                            Nokta1 = new Helpers.Nokta2D(kayit.X, kayit.Y),
                            Nokta2 = new Helpers.Nokta2D(kayit.X2, kayit.Y2),
                            Nokta3 = new Helpers.Nokta2D(kayit.X3, kayit.Y3)
                        };
                        break;

                    case "Paralelkenar":
                        sekil = new Paralelkenar()
                        {
                            Nokta1 = new Helpers.Nokta2D(kayit.X, kayit.Y),
                            Nokta2 = new Helpers.Nokta2D(kayit.X2, kayit.Y2),
                            Nokta3 = new Helpers.Nokta2D(kayit.X3, kayit.Y3),
                            Nokta4 = new Helpers.Nokta2D(kayit.X4, kayit.Y4)
                        };
                        break;
                }

                if (sekil != null)
                {
                    sekil.KenarlikRengi = Color.FromArgb(kayit.KenarlikRengiArgb);
                    sekil.CizgiKalinligi = kayit.CizgiKalinligi;

                    if(sekil is Cember)
                    {
                        sekil.DolguRengi = Color.Transparent;
                    }
                    else
                    {
                        sekil.DolguRengi = Color.FromArgb(kayit.DolguRengiArgb);
                    }

                    sekiller.Add(sekil);
                }
            }

            return sekiller;
        }
    }
}