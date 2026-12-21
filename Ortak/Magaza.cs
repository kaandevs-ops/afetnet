using System;
using System.Collections.Generic;
using System.Linq;

namespace MagazaKontrol
{
    public sealed class Magaza
    {
        private const int EnUzunAyirma = 1440;
        private readonly IVeriDeposu depo;
        private readonly Func<DateTime> saat;
        private readonly bool demo;
        private MagazaVerisi veri;

        public Magaza(IVeriDeposu depo, Func<DateTime> saat, bool demo, bool analizDemosu)
        {
            this.depo = depo;
            this.saat = saat;
            this.demo = demo;
            veri = depo.Oku();
            if (veri == null)
            {
                veri = demo ? DemoVerisi.Olustur(saat().Date.AddHours(9), analizDemosu) : new MagazaVerisi();
                depo.Kaydet(veri);
            }
            else if (demo != (veri.DemoZamani != default(DateTime)))
                throw new IsKuraliException("Demo ile mağaza oturumu için ayrı veri dosyaları kullanın.");
        }

        public DateTime Simdi { get { return demo ? veri.DemoZamani : saat(); } }

        public MagazaVerisi Oku()
        {
            SuresiDolanlariCoz();
            return depo.Oku();
        }

        public void DemoZamaniniIlerlet(Kullanici yapan, int dakika)
        {
            Yetki(yapan, Rol.Yonetici);
            if (!demo) throw new IsKuraliException("Saat yalnızca demo verisinde değiştirilebilir.");
            Pozitif(dakika);
            Islem(() =>
            {
                if (dakika > EnUzunAyirma) throw new IsKuraliException("En fazla 1440 dakika ilerletilebilir.");
                veri.DemoZamani = veri.DemoZamani.AddMinutes(dakika);
                BitenleriKapat();
            });
        }

        public void UrunEkle(Kullanici yapan, Urun urun)
        {
            Yetki(yapan, Rol.Yonetici);
            Islem(() =>
            {
                urun.Kod = KodDuzenle(urun.Kod);
                urun.Ad = Zorunlu(urun.Ad, "Ürün adı");
                urun.Kategori = Zorunlu(urun.Kategori, "Kategori");
                if (UrunDizini().ContainsKey(urun.Kod)) throw new IsKuraliException("Bu ürün kodu zaten kayıtlı.");
                if (urun.AltSinir < 0 || urun.AltSinir > urun.Hedef || urun.Hedef > urun.Kapasite || urun.Kapasite <= 0)
                    throw new IsKuraliException("Alt sınır, hedef ve kapasite sıralaması geçersiz.");
                if (urun.SatisFiyati <= 0) throw new IsKuraliException("Satış fiyatı sıfırdan büyük olmalı.");
                urun.Stok = new StokKaydi();
                veri.Urunler.Add(urun);
            });
        }

        public void FiyatDegistir(Kullanici yapan, string kod, decimal fiyat)
        {
            Yetki(yapan, Rol.Yonetici);
            Islem(() =>
            {
                Urun urun = UrunBul(kod);
                decimal once = urun.SatisFiyati;
                urun.SatisFiyati = fiyat;
                GecmiseEkle(urun, yapan.Ad, "Fiyat değişikliği", string.Format("{0:N2} TL → {1:N2} TL", once, fiyat), urun.Stok);
            });
        }

        public void UrunKaldir(Kullanici yapan, string kod)
        {
            Yetki(yapan, Rol.Yonetici);
            SuresiDolanlariCoz();
            Islem(() =>
            {
                Urun urun = UrunBul(kod);
                if (urun.Stok.Ayrilmis > 0)
                    throw new IsKuraliException("Ürünün açık ayırması var.");
                if (veri.Sayimlar.Any(s => s.UrunKodu == urun.Kod && s.Durum == SayimDurumu.Bekliyor))
                    throw new IsKuraliException("Ürünün bekleyen sayımı var.");
                if (veri.Hareketler.Any(h => h.UrunKodu == urun.Kod) || veri.Sayimlar.Any(s => s.UrunKodu == urun.Kod))
                {
                    urun.Aktif = false;
                    GecmiseEkle(urun, yapan.Ad, "Ürün pasif", "Ürün satıştan kaldırıldı.", urun.Stok);
                }
                else
                    veri.Urunler.Remove(urun);
            });
        }

        public void MalAl(Kullanici yapan, string kod, int adet)
        {
            Yetki(yapan, Rol.Depocu);
            Islem(() => Hareket(UrunBul(kod), new MalKabul(adet), yapan.Ad, "Depoya alındı"));
        }

        public void RafaAktar(Kullanici yapan, string kod, int adet)
        {
            Yetki(yapan, Rol.Depocu);
            Islem(() => Hareket(UrunBul(kod), new RafAktarimi(adet), yapan.Ad, "Depodan rafa"));
        }

        public static int RafOnerisi(Urun urun)
        {
            if (!urun.Aktif || urun.Stok.SatisaAcik > urun.AltSinir)
                return 0;
            int ihtiyac = urun.Hedef - urun.Stok.SatisaAcik;
            int bosRaf = urun.Kapasite - urun.Stok.Raf;
            return Math.Min(ihtiyac, Math.Min(bosRaf, urun.Stok.Depo));
        }

        public int OneriyiAktar(Kullanici yapan, string kod, int gosterilenAdet)
        {
            Yetki(yapan, Rol.Depocu);
            SuresiDolanlariCoz();
            return Islem(() =>
            {
                Urun urun = UrunBul(kod);
                int adet = RafOnerisi(urun);
                if (adet <= 0 || adet != gosterilenAdet)
                    throw new IsKuraliException("Öneri değişti. Raf önerisini tekrar görüntüleyin.");
                Hareket(urun, new RafAktarimi(adet), yapan.Ad, "Raf önerisi onaylandı");
                return adet;
            });
        }

        public int Ayir(Kullanici yapan, string kod, string musteri, int adet, int dakika)
        {
            Yetki(yapan, Rol.Kasiyer);
            Pozitif(dakika);
            if (dakika > EnUzunAyirma) throw new IsKuraliException("En fazla 1440 dakikalık ayırma yapılır.");
            SuresiDolanlariCoz();
            return Islem(() =>
            {
                Urun urun = UrunBul(kod);
                Ayirma kayit = new Ayirma
                {
                    No = veri.YeniNumara(), UrunKodu = urun.Kod, Musteri = Zorunlu(musteri, "Müşteri adı"),
                    Adet = adet, Bitis = Simdi.AddMinutes(dakika), Durum = AyirmaDurumu.Acik
                };
                Hareket(urun, new AyirmaHareketi(adet, false), yapan.Ad, "Ayırma #" + kayit.No);
                veri.Ayirmalar.Add(kayit);
                return kayit.No;
            });
        }

        public void AyirmaIptal(Kullanici yapan, int no)
        {
            Yetki(yapan, Rol.Kasiyer);
            SuresiDolanlariCoz();
            Islem(() =>
            {
                Ayirma kayit = AcikAyirma(no);
                Hareket(UrunBul(kayit.UrunKodu), new AyirmaHareketi(kayit.Adet, true), yapan.Ad, "Ayırma iptal #" + no);
                kayit.Durum = AyirmaDurumu.Iptal;
            });
        }

        public Fis AyirmayiSat(Kullanici yapan, int no)
        {
            Yetki(yapan, Rol.Kasiyer);
            SuresiDolanlariCoz();
            return Islem(() =>
            {
                Ayirma kayit = AcikAyirma(no);
                Fis fis = YeniFis(yapan);
                SatisSatiri(fis, UrunBul(kayit.UrunKodu), kayit.Adet, true);
                kayit.Durum = AyirmaDurumu.Satildi;
                veri.Fisler.Add(fis);
                return fis;
            });
        }

        public Fis SatisYap(Kullanici yapan, Dictionary<string, int> sepet)
        {
            Yetki(yapan, Rol.Kasiyer);
            if (sepet.Count == 0) throw new IsKuraliException("Sepet boş.");
            SuresiDolanlariCoz();
            return Islem(() =>
            {
                Fis fis = YeniFis(yapan);
                foreach (KeyValuePair<string, int> satir in sepet)
                    SatisSatiri(fis, UrunBul(satir.Key), satir.Value, false);
                veri.Fisler.Add(fis);
                return fis;
            });
        }

        public decimal IadeAl(Kullanici yapan, int fisNo, string kod, int adet, bool saglam)
        {
            Yetki(yapan, Rol.Kasiyer);
            Pozitif(adet);
            return Islem(() =>
            {
                Fis fis = veri.Fisler.Find(f => f.No == fisNo);
                if (fis == null) throw new IsKuraliException("Fiş bulunamadı.");
                Urun urun = UrunBul(kod, false);
                FisSatiri satir = fis.Satirlar.Find(s => s.UrunKodu == urun.Kod);
                if (satir == null) throw new IsKuraliException("Ürün bu fişte bulunamadı.");
                int oncekiIade = veri.Iadeler.Where(i => i.FisNo == fisNo && i.UrunKodu == urun.Kod).Sum(i => i.Adet);
                if (adet > satir.Adet - oncekiIade) throw new IsKuraliException("Bu fiş için kalan iade adedi yetersiz.");
                decimal tutar = satir.BirimFiyat * adet;
                Hareket(urun, new IadeHareketi(adet, saglam), yapan.Ad, "Fiş #" + fisNo);
                veri.Iadeler.Add(new IadeKaydi
                {
                    FisNo = fisNo, UrunKodu = urun.Kod, Adet = adet, Saglam = saglam, Tutar = tutar, Zaman = Simdi
                });
                return tutar;
            });
        }

        public Sayim SayimYaz(Kullanici yapan, string kod, int sayilan)
        {
            Yetki(yapan, Rol.Depocu);
            return Islem(() =>
            {
                Urun urun = UrunBul(kod);
                if (sayilan < 0 || sayilan > urun.Kapasite) throw new IsKuraliException("Sayılan adet raf kapasitesine uygun olmalı.");
                if (veri.Sayimlar.Any(s => s.UrunKodu == urun.Kod && s.Durum == SayimDurumu.Bekliyor))
                    throw new IsKuraliException("Bu ürünün zaten bekleyen sayımı var.");
                Sayim sayim = new Sayim
                {
                    No = veri.YeniNumara(), UrunKodu = urun.Kod, Beklenen = urun.Stok.Raf, Sayilan = sayilan,
                    RafSurumu = urun.Stok.RafSurumu, Gorevli = yapan.Ad, Zaman = Simdi, Durum = SayimDurumu.Bekliyor
                };
                veri.Sayimlar.Add(sayim);
                GecmiseEkle(urun, yapan.Ad, "Raf sayımı", string.Format("Sayım #{0}: {1} yerine {2} bulundu.",
                    sayim.No, sayim.Beklenen, sayim.Sayilan), urun.Stok);
                return sayim;
            });
        }

        public void SayimKarari(Kullanici yapan, int no, bool onay, string gerekce)
        {
            Yetki(yapan, Rol.Yonetici);
            SuresiDolanlariCoz();
            Islem(() =>
            {
                Sayim sayim = veri.Sayimlar.Find(s => s.No == no && s.Durum == SayimDurumu.Bekliyor);
                if (sayim == null) throw new IsKuraliException("Bekleyen sayım bulunamadı.");
                string neden = Zorunlu(gerekce, "Gerekçe");
                Urun urun = UrunBul(sayim.UrunKodu);
                if (onay)
                {
                    if (urun.Stok.RafSurumu != sayim.RafSurumu)
                        throw new IsKuraliException("Sayım sonrası raf değişti. Bu sayımı reddedip yeniden sayın.");
                    if (sayim.Sayilan < urun.Stok.Ayrilmis)
                        throw new IsKuraliException("Sayım aktif ayırmaları karşılamıyor. Önce ayırmaları inceleyin.");
                    Hareket(urun, new SayimDuzeltmesi(sayim.Sayilan - sayim.Beklenen), yapan.Ad,
                        "Sayım #" + sayim.No + ", " + neden);
                }
                else
                    GecmiseEkle(urun, yapan.Ad, "Sayım reddi", "Sayım #" + sayim.No + ", " + neden, urun.Stok);
                sayim.Durum = onay ? SayimDurumu.Onaylandi : SayimDurumu.Reddedildi;
                sayim.KararVeren = yapan.Ad;
                sayim.Gerekce = neden;
            });
        }

        public static string KodDuzenle(string kod)
        {
            return Zorunlu(kod, "Ürün kodu").ToUpperInvariant();
        }

        private void SuresiDolanlariCoz()
        {
            if (veri.Ayirmalar.Any(a => a.Durum == AyirmaDurumu.Acik && a.Bitis <= Simdi))
                Islem(BitenleriKapat);
        }

        private void BitenleriKapat()
        {
            foreach (Ayirma kayit in veri.Ayirmalar)
            {
                if (kayit.Durum != AyirmaDurumu.Acik || kayit.Bitis > Simdi) continue;
                Hareket(UrunBul(kayit.UrunKodu), new AyirmaHareketi(kayit.Adet, true), "Sistem", "Ayırma süresi doldu #" + kayit.No);
                kayit.Durum = AyirmaDurumu.SuresiDoldu;
            }
        }

        private Ayirma AcikAyirma(int no)
        {
            Ayirma kayit = veri.Ayirmalar.Find(a => a.No == no && a.Durum == AyirmaDurumu.Acik && a.Bitis > Simdi);
            if (kayit == null) throw new IsKuraliException("Açık ayırma bulunamadı.");
            return kayit;
        }

        private Fis YeniFis(Kullanici yapan)
        {
            return new Fis { No = veri.YeniNumara(), Kasiyer = yapan.Ad, Zaman = Simdi };
        }

        private void SatisSatiri(Fis fis, Urun urun, int adet, bool ayrilmis)
        {
            if (!ayrilmis && adet > urun.Stok.SatisaAcik)
                throw new IsKuraliException(urun.Kod + " için satışa açık adet: " + urun.Stok.SatisaAcik);
            Hareket(urun, new SatisHareketi(adet, ayrilmis), fis.Kasiyer, "Fiş #" + fis.No);
            fis.Satirlar.Add(new FisSatiri { UrunKodu = urun.Kod, UrunAdi = urun.Ad, Adet = adet, BirimFiyat = urun.SatisFiyati });
        }

        private void Hareket(Urun urun, StokHareketi hareket, string yapan, string aciklama)
        {
            StokKaydi once = urun.Stok;
            Stok stok = new Stok(once, urun.Kapasite);
            hareket.Uygula(stok);
            urun.Stok = stok.KaydaDonustur();
            GecmiseEkle(urun, yapan, hareket.Tur, hareket.Ozet() + ", " + aciklama, once);
        }

        private void GecmiseEkle(Urun urun, string yapan, string tur, string aciklama, StokKaydi once)
        {
            veri.Hareketler.Add(new HareketKaydi
            {
                Zaman = Simdi, Kullanici = yapan, Tur = tur, UrunKodu = urun.Kod, Aciklama = aciklama,
                Once = once, Sonra = urun.Stok
            });
        }

        private Urun UrunBul(string kod, bool aktifOlmali = true)
        {
            Urun urun;
            if (!UrunDizini().TryGetValue(KodDuzenle(kod), out urun) || (aktifOlmali && !urun.Aktif))
                throw new IsKuraliException("Uygun ürün bulunamadı.");
            return urun;
        }

        private Dictionary<string, Urun> UrunDizini()
        {
            return veri.Urunler.ToDictionary(u => u.Kod, StringComparer.OrdinalIgnoreCase);
        }

        private T Islem<T>(Func<T> degisiklik)
        {
            MagazaVerisi once = veri;
            veri = depo.Oku();
            bool kaydedildi = false;
            try
            {
                T sonuc = degisiklik();
                depo.Kaydet(veri);
                kaydedildi = true;
                return sonuc;
            }
            finally
            {
                if (!kaydedildi) veri = once;
            }
        }

        private void Islem(Action degisiklik)
        {
            Islem(() => { degisiklik(); return true; });
        }

        private static void Yetki(Kullanici yapan, Rol rol)
        {
            if (yapan.Rol != rol) throw new IsKuraliException("Bu işlem için yetkiniz yok.");
        }

        private static void Pozitif(int sayi)
        {
            if (sayi <= 0) throw new IsKuraliException("Sayı sıfırdan büyük olmalı.");
        }

        private static string Zorunlu(string deger, string alan)
        {
            string temiz = (deger ?? "").Trim();
            if (temiz.Length == 0 || temiz.Length > 100)
                throw new IsKuraliException(alan + " 1–100 karakter arasında olmalı.");
            return temiz;
        }
    }
}
