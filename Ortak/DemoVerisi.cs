using System;
using System.Collections.Generic;

namespace MagazaKontrol
{
    internal static class DemoVerisi
    {
        public static MagazaVerisi Olustur(DateTime zaman, bool analizDemosu)
        {
            MagazaVerisi veri = new MagazaVerisi { DemoZamani = analizDemosu ? zaman.AddDays(-7) : zaman };
            Urun kulaklik = new Urun("K01", "Kulaklık", "Elektronik", 320, 500, 12, 3, 6);
            Urun kablo = new Urun("K02", "USB kablo", "Elektronik", 60, 120, 20, 5, 10);
            Urun kalem = new Urun("D02", "Kalem seti", "Kırtasiye", 28, 55, 16, 4, 10);
            Ekle(veri, kulaklik, 6, 6);
            Ekle(veri, kablo, analizDemosu ? 17 : 8, 12);
            Ekle(veri, new Urun("K03", "Fare", "Elektronik", 210, 320, 10, 2, 5), 4, 4);
            Ekle(veri, new Urun("D01", "Not defteri", "Kırtasiye", 32, 65, 20, 3, 12), 10, 16);
            Ekle(veri, kalem, analizDemosu ? 16 : 4, analizDemosu ? 2 : 8);
            Ekle(veri, new Urun("E01", "Matara", "Aksesuar", 100, 180, 8, 2, 5), 3, 6);
            if (analizDemosu)
            {
                for (int i = 0; i < 3; i++)
                {
                    veri.DemoZamani = zaman.AddDays(-6 + i * 2);
                    SatisEkle(veri, kablo, 3);
                    SatisEkle(veri, kalem, i == 0 ? 4 : 5);
                }
                veri.DemoZamani = zaman;
            }
            int no = veri.YeniNumara();
            veri.Ayirmalar.Add(new Ayirma
            {
                No = no, UrunKodu = kulaklik.Kod, Adet = 3, Musteri = "Deniz",
                Bitis = zaman.AddMinutes(15), Durum = AyirmaDurumu.Acik
            });
            Hareket(veri, kulaklik, new AyirmaHareketi(3, false), "Ayırma #" + no);
            return veri;
        }

        private static void SatisEkle(MagazaVerisi veri, Urun urun, int adet)
        {
            Fis fis = new Fis { No = veri.YeniNumara(), Zaman = veri.DemoZamani, Kasiyer = "Açılış kaydı" };
            fis.Satirlar.Add(new FisSatiri
            {
                UrunKodu = urun.Kod, UrunAdi = urun.Ad, Adet = adet, BirimFiyat = urun.SatisFiyati
            });
            Hareket(veri, urun, new SatisHareketi(adet, false), "Fiş #" + fis.No);
            veri.Fisler.Add(fis);
        }

        private static void Ekle(MagazaVerisi veri, Urun urun, int raf, int depo)
        {
            veri.Urunler.Add(urun);
            List<StokHareketi> baslangic = new List<StokHareketi>
            {
                new MalKabul(raf + depo),
                new RafAktarimi(raf)
            };
            foreach (StokHareketi hareket in baslangic)
                Hareket(veri, urun, hareket, "Açılış stoğu");
        }

        private static void Hareket(MagazaVerisi veri, Urun urun, StokHareketi hareket, string aciklama)
        {
            StokKaydi once = urun.Stok;
            Stok stok = new Stok(once, urun.Kapasite);
            hareket.Uygula(stok);
            urun.Stok = stok.KaydaDonustur();
            veri.Hareketler.Add(new HareketKaydi
            {
                Zaman = veri.DemoZamani, Kullanici = "Açılış kaydı", Tur = hareket.Tur,
                UrunKodu = urun.Kod, Aciklama = hareket.Ozet() + ", " + aciklama, Once = once, Sonra = urun.Stok
            });
        }
    }
}
