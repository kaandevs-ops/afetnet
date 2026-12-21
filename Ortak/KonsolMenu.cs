using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace MagazaKontrol
{
    public sealed class KonsolMenu
    {
        private readonly Magaza magaza;
        private readonly string klasor;
        private readonly bool demo;

        public KonsolMenu(Magaza magaza, string klasor, bool demo)
        {
            this.magaza = magaza;
            this.klasor = klasor;
            this.demo = demo;
        }

        public void Baslat()
        {
            Console.WriteLine();
            Console.WriteLine("MAĞAZA KONTROL SİSTEMİ" + (demo ? " / DEMO" : ""));
            Console.WriteLine("Ürün, depo ve satış yönetimi");
            while (true)
            {
                string ad = Oku("\nKullanıcı adı (çıkış için 0)");
                if (ad == "0") break;
                Kullanici kullanici = Giris(ad, Oku("PIN"));
                if (kullanici == null)
                {
                    Console.WriteLine("Kullanıcı adı veya PIN yanlış.");
                    continue;
                }
                Oturum(kullanici);
            }
        }

        private static Kullanici Giris(string ad, string pin)
        {
            switch (ad.ToLowerInvariant())
            {
                case "kasiyer": return pin == "1111" ? new Kullanici("Kasiyer", Rol.Kasiyer) : null;
                case "depo": return pin == "2222" ? new Kullanici("Depo görevlisi", Rol.Depocu) : null;
                case "yonetici": return pin == "3333" ? new Kullanici("Yönetici", Rol.Yonetici) : null;
                default: return null;
            }
        }

        private void Oturum(Kullanici kullanici)
        {
            bool devam = true;
            do
            {
                Console.WriteLine("\n{0} | {1:dd.MM.yyyy HH:mm}", kullanici.Ad, magaza.Simdi);
                switch (kullanici.Rol)
                {
                    case Rol.Kasiyer:
                        Console.WriteLine("1 Ürünler   2 Satış   3 Ayırma   4 Ayırmalar   5 Ayrılanı sat   6 Ayırmayı iptal et   7 İade");
                        break;
                    case Rol.Depocu:
                        Console.WriteLine("1 Ürünler   2 Mal kabul   3 Rafa aktar   4 Raf önerileri   5 Raf sayımı");
                        break;
                    case Rol.Yonetici:
                        Console.WriteLine("1 Ürünler   2 Ürün ekle   3 Fiyat değiştir   4 Ürün kaldır   5 Sayımlar   6 Sayım kararı");
                        Console.WriteLine("7 Ürün hareketleri   8 Gün sonu   9 Fişler" + (demo ? "   10 Demo saatini ilerlet" : ""));
                        Console.WriteLine("11 Stok Analisti   12 Vardiya özeti ve yerel asistan");
                        break;
                }
                Console.WriteLine("0 Oturumu kapat");
                try
                {
                    int secim = Sayi("Seçim");
                    if (secim == 0)
                    {
                        devam = false;
                        continue;
                    }
                    magaza.Oku();
                    switch (kullanici.Rol)
                    {
                        case Rol.Kasiyer: KasiyerMenusu(kullanici, secim); break;
                        case Rol.Depocu: DepoMenusu(kullanici, secim); break;
                        case Rol.Yonetici: YoneticiMenusu(kullanici, secim); break;
                    }
                }
                catch (FormatException) { Console.WriteLine("Girdi biçimi hatalı. İşlemi tekrar seçin."); }
                catch (OverflowException) { Console.WriteLine("Girdi izin verilen sayı aralığını aşıyor."); }
                catch (IsKuraliException hata) { Console.WriteLine(hata.Message); }
                catch (EndOfStreamException) { throw; }
                catch (IOException) { Console.WriteLine("Dosya işlemi tamamlanamadı."); }
                catch (UnauthorizedAccessException) { Console.WriteLine("Dosya için erişim izni yok."); }
            }
            while (devam);
        }

        private void KasiyerMenusu(Kullanici kullanici, int secim)
        {
            switch (secim)
            {
                case 1: UrunleriYaz(Oku("Kod, ad veya kategori (tümü için boş)")); break;
                case 2: Satis(kullanici); break;
                case 3:
                    int no = magaza.Ayir(kullanici, UrunKodu(), Oku("Müşteri adı"), Sayi("Adet"), Sayi("Süre (dakika)"));
                    Console.WriteLine("Ayırma oluşturuldu: #{0}", no);
                    break;
                case 4: AyirmalariYaz(); break;
                case 5: FisYaz(magaza.AyirmayiSat(kullanici, Sayi("Ayırma numarası"))); break;
                case 6:
                    magaza.AyirmaIptal(kullanici, Sayi("Ayırma numarası"));
                    Console.WriteLine("Ayırma iptal edildi.");
                    break;
                case 7:
                    decimal iade = magaza.IadeAl(kullanici, Sayi("Fiş numarası"), UrunKodu(), Sayi("İade adedi"),
                        EvetHayir("Ürün satılabilir durumda mı? (e/h)"));
                    Console.WriteLine("İade bedeli: {0:N2} TL", iade);
                    break;
                default: Console.WriteLine("Geçerli bir seçenek girin."); break;
            }
        }

        private void DepoMenusu(Kullanici kullanici, int secim)
        {
            switch (secim)
            {
                case 1: UrunleriYaz(Oku("Kod, ad veya kategori (tümü için boş)")); break;
                case 2:
                    magaza.MalAl(kullanici, UrunKodu(), Sayi("Gelen adet"));
                    Console.WriteLine("Mal kabul edildi.");
                    break;
                case 3:
                    magaza.RafaAktar(kullanici, UrunKodu(), Sayi("Aktarılacak adet"));
                    Console.WriteLine("Raf aktarımı tamamlandı.");
                    break;
                case 4: RafOnerileri(kullanici); break;
                case 5:
                    Sayim sayim = magaza.SayimYaz(kullanici, UrunKodu(), Sayi("Rafta sayılan adet"));
                    Console.WriteLine("Sayım #{0} | Beklenen {1}, bulunan {2}, fark {3:+0;-0;0}. Onay bekliyor.",
                        sayim.No, sayim.Beklenen, sayim.Sayilan, sayim.Sayilan - sayim.Beklenen);
                    break;
                default: Console.WriteLine("Geçerli bir seçenek girin."); break;
            }
        }

        private void YoneticiMenusu(Kullanici kullanici, int secim)
        {
            switch (secim)
            {
                case 1: UrunleriYaz(Oku("Kod, ad veya kategori (tümü için boş)")); break;
                case 2:
                    magaza.UrunEkle(kullanici, new Urun(UrunKodu(), Oku("Ürün adı"), Oku("Kategori"),
                        Para("Alış fiyatı"), Para("Satış fiyatı"), Sayi("Raf kapasitesi"), Sayi("Raf alt sınırı"), Sayi("Raf hedefi")));
                    Console.WriteLine("Ürün eklendi.");
                    break;
                case 3:
                    magaza.FiyatDegistir(kullanici, UrunKodu(), Para("Yeni satış fiyatı"));
                    Console.WriteLine("Satış fiyatı güncellendi.");
                    break;
                case 4:
                    magaza.UrunKaldir(kullanici, UrunKodu());
                    Console.WriteLine("Ürün satıştan kaldırıldı.");
                    break;
                case 5: SayimlariYaz(); break;
                case 6:
                    magaza.SayimKarari(kullanici, Sayi("Sayım numarası"), EvetHayir("Onaylıyor musunuz? (e/h)"), Oku("Gerekçe"));
                    Console.WriteLine("Sayım kararı kaydedildi.");
                    break;
                case 7: HareketleriYaz(); break;
                case 8: GunSonu(); break;
                case 9:
                    foreach (Fis fis in magaza.Oku().Fisler) FisYaz(fis);
                    break;
                case 10:
                    if (!demo) throw new IsKuraliException("Bu seçenek demo oturumunda çalışır.");
                    magaza.DemoZamaniniIlerlet(kullanici, Sayi("İlerletilecek dakika"));
                    Console.WriteLine("Demo saati: {0:HH:mm}", magaza.Simdi);
                    break;
                case 11: AnalistiGoster(); break;
                case 12: AsistaniAc(); break;
                default: Console.WriteLine("Geçerli bir seçenek girin."); break;
            }
        }

        private void Satis(Kullanici kullanici)
        {
            Dictionary<string, int> sepet = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            while (true)
            {
                string kod = Oku("Ürün kodu (bitirmek için boş, iptal için 0)");
                if (kod == "0") return;
                if (kod == "") break;
                int adet = Sayi("Adet");
                if (adet <= 0) throw new IsKuraliException("Adet sıfırdan büyük olmalı.");
                int sepetAdedi;
                sepet.TryGetValue(kod, out sepetAdedi);
                sepet[kod] = checked(sepetAdedi + adet);
            }
            if (sepet.Count == 0) return;
            FisYaz(magaza.SatisYap(kullanici, sepet));
        }

        private void UrunleriYaz(string arama)
        {
            CompareInfo karsilastir = CultureInfo.CurrentCulture.CompareInfo;
            IEnumerable<Urun> urunler = magaza.Oku().Urunler.Where(u =>
                karsilastir.IndexOf(u.Kod + " " + u.Ad + " " + u.Kategori, arama, CompareOptions.IgnoreCase) >= 0);
            RaporTablosu<Urun> tablo = new RaporTablosu<Urun>(
                new[] { "Kod", "Ürün", "Depo", "Raf", "Ayrılan", "Açık", "Karantina", "Fiyat", "Durum" },
                u => new[] { u.Kod, u.Ad, u.Stok.Depo.ToString(), u.Stok.Raf.ToString(), u.Stok.Ayrilmis.ToString(),
                    u.Stok.SatisaAcik.ToString(), u.Stok.Karantina.ToString(), u.SatisFiyati.ToString("N2"), u.Aktif ? "Aktif" : "Pasif" });
            tablo.Yaz(urunler);
        }

        private void RafOnerileri(Kullanici kullanici)
        {
            Dictionary<string, int> oneriler = new Dictionary<string, int>();
            foreach (Urun urun in magaza.Oku().Urunler)
            {
                if (!urun.Aktif || urun.Stok.SatisaAcik > urun.AltSinir) continue;
                int adet = Magaza.RafOnerisi(urun);
                Console.WriteLine("{0} {1} | satışa açık {2}, hedef {3}, depo {4}, rafta boş yer {5} → öneri {6} adet",
                    urun.Kod, urun.Ad, urun.Stok.SatisaAcik, urun.Hedef, urun.Stok.Depo, urun.Kapasite - urun.Stok.Raf, adet);
                if (adet > 0) oneriler.Add(urun.Kod, adet);
            }
            if (oneriler.Count == 0)
            {
                Console.WriteLine("Şu anda uygulanabilir raf önerisi yok.");
                return;
            }
            string kod = Oku("Onaylanacak ürün kodu (geçmek için boş)");
            if (kod == "") return;
            int teklif;
            if (!oneriler.TryGetValue(Magaza.KodDuzenle(kod), out teklif))
                throw new IsKuraliException("Bu ürün için uygulanabilir öneri yok.");
            Console.WriteLine("{0} adet depodan rafa aktarıldı.", magaza.OneriyiAktar(kullanici, kod, teklif));
        }

        private void AyirmalariYaz()
        {
            RaporTablosu<Ayirma> tablo = new RaporTablosu<Ayirma>(
                new[] { "No", "Ürün", "Müşteri", "Adet", "Bitiş", "Durum" },
                a => new[] { a.No.ToString(), a.UrunKodu, a.Musteri, a.Adet.ToString(), a.Bitis.ToString("dd.MM HH:mm"), a.Durum.ToString() });
            tablo.Yaz(magaza.Oku().Ayirmalar);
        }

        private void SayimlariYaz()
        {
            RaporTablosu<Sayim> tablo = new RaporTablosu<Sayim>(
                new[] { "No", "Ürün", "Beklenen", "Sayılan", "Görevli", "Durum", "Gerekçe" },
                s => new[] { s.No.ToString(), s.UrunKodu, s.Beklenen.ToString(), s.Sayilan.ToString(),
                    s.Gorevli, s.Durum.ToString(), s.Gerekce ?? "" });
            tablo.Yaz(magaza.Oku().Sayimlar);
        }

        private void HareketleriYaz()
        {
            string kod = UrunKodu();
            List<HareketKaydi> hareketler = magaza.Oku().Hareketler.Where(h => h.UrunKodu == kod).ToList();
            if (hareketler.Count == 0) Console.WriteLine("Bu ürün için hareket yok.");
            foreach (HareketKaydi hareket in hareketler)
            {
                Console.WriteLine("\n{0:dd.MM HH:mm} | {1} | {2}", hareket.Zaman, hareket.Tur, hareket.Kullanici);
                Console.WriteLine(hareket.Aciklama);
                Console.WriteLine("Önce: " + hareket.Once);
                Console.WriteLine("Sonra: " + hareket.Sonra);
            }
        }

        private void AnalistiGoster()
        {
            List<StokAnalizi> analizler = StokAnalisti.Incele(magaza.Oku(), magaza.Simdi);
            Console.WriteLine("\nSTOK ANALİSTİ | Son {0} tamamlanmış gün", StokAnalizi.IncelemeGunu);
            RaporTablosu<StokAnalizi> tablo = new RaporTablosu<StokAnalizi>(
                new[] { "Kod", "Ürün", "Raf açık", "Depo", "Satılan", "Yeter (gün)", "Durum" },
                a => new[] { a.Urun.Kod, a.Urun.Ad, a.Urun.Stok.SatisaAcik.ToString(), a.Urun.Stok.Depo.ToString(),
                    a.SatilanAdet.ToString(), a.VeriYeterli ? a.KarsilamaGunu.ToString("0.0") : "—", a.Risk });
            tablo.Yaz(analizler);
            if (analizler.Count == 0) return;

            string kod = Oku("Açıklamasını görmek istediğiniz ürün kodu (dönmek için boş)");
            if (kod == "") return;
            kod = Magaza.KodDuzenle(kod);
            StokAnalizi analiz = analizler.Find(a => a.Urun.Kod == kod);
            if (analiz == null) throw new IsKuraliException("Analizde bu ürün bulunamadı.");

            Urun urun = analiz.Urun;
            Console.WriteLine("\n{0} | {1}", urun.Ad, analiz.Risk);
            Console.WriteLine("Kullanılabilir {0} = satışa açık raf {1} + depo {2}. Ayrılmış {3}, karantina {4}.",
                analiz.Kullanilabilir, urun.Stok.SatisaAcik, urun.Stok.Depo, urun.Stok.Ayrilmis, urun.Stok.Karantina);
            if (analiz.BekleyenSayim) Console.WriteLine("Bu üründe onay bekleyen sayım var.");
            if (urun.Stok.SatisaAcik <= urun.AltSinir)
            {
                Console.WriteLine("Raf alt sınırı: {0}. Mevcut satışa açık raf: {1}.", urun.AltSinir, urun.Stok.SatisaAcik);
                if (analiz.RafOnerisi > 0)
                    Console.WriteLine("İlk adım: Raf önerilerinden {0} adet aktar.", analiz.RafOnerisi);
                else
                    Console.WriteLine("Aktarım için depo miktarını ve raf kapasitesini kontrol et.");
            }
            if (!analiz.VeriYeterli)
            {
                Console.WriteLine("Tahmin için veri az: {0} farklı günde satış var, en az {1} gün gerekli.",
                    analiz.SatisYapilanGun, StokAnalizi.AsgariSatisGunu);
                return;
            }

            Console.WriteLine("Günlük ortalama {0:0.00} = {1} satılan adet / {2} gün.",
                analiz.GunlukOrtalama, analiz.SatilanAdet, StokAnalizi.IncelemeGunu);
            decimal ihtiyac = analiz.TahminiIhtiyac(StokAnalizi.PlanGunu);
            Console.WriteLine("{0} günlük tahmini talep {1:0} adet. Tahmini açık: {2:0} adet.",
                StokAnalizi.PlanGunu, ihtiyac, Math.Max(0, ihtiyac - analiz.Kullanilabilir));

            if (!EvetHayir("Satış artışı senaryosu dene? (e/h)")) return;
            int gun = Sayi("Plan süresi (1–30 gün)");
            decimal temel = analiz.TahminiIhtiyac(gun);
            int ek = Sayi("Bu süre boyunca beklenen ek satış adedi");
            if (ek < 0) throw new IsKuraliException("Ek satış adedi negatif olamaz.");
            decimal talep = temel + ek;
            Console.WriteLine("Senaryo | {0:0} temel + {1} ek = {2:0} adet talep.", temel, ek, talep);
            if (talep > analiz.Kullanilabilir)
                Console.WriteLine("Senaryo açığı: {0:0} adet.", talep - analiz.Kullanilabilir);
            else
                Console.WriteLine("Senaryo sonunda kalan: {0:0} adet.", analiz.Kullanilabilir - talep);
        }

        private void AsistaniAc()
        {
            Console.WriteLine("\nVARDİYA ÖZETİ");
            foreach (string satir in YerelAsistan.VardiyaOzeti(magaza.Oku(), magaza.Simdi))
                Console.WriteLine(satir);

            Console.WriteLine("\nÖrnek: D02 neden kritik ve önce ne yapmalıyım?");
            using (YerelAsistan asistan = new YerelAsistan())
            {
                while (true)
                {
                    string soru = Oku("Yerel modele sor (menüye dönmek için boş)");
                    if (soru == "") break;
                    try
                    {
                        Console.WriteLine("Yerel model yanıt hazırlıyor…");
                        string yanit = asistan.Sor(soru, magaza.Oku(), magaza.Simdi);
                        Console.WriteLine("\n{0}\n{1}\n", asistan.ModelAdi, yanit);
                    }
                    catch (IsKuraliException hata)
                    {
                        Console.WriteLine(hata.Message);
                    }
                }
            }
        }

        private void GunSonu()
        {
            string tarih = Oku("Rapor tarihi (gg.aa.yyyy, bugün için boş)");
            GunSonuRaporu rapor = tarih == "" ? RaporOlustur() :
                RaporOlustur(DateTime.ParseExact(tarih, "dd.MM.yyyy", CultureInfo.CurrentCulture));
            IEkranaYaz ekran = rapor;
            ekran.Yaz();
            if (EvetHayir("Metin dosyasına kaydet? (e/h)"))
            {
                string tarihEtiketi = tarih == "" ? magaza.Simdi.ToString("dd.MM.yyyy") : tarih;
                string yol = Path.Combine(klasor, "gun-sonu-" + tarihEtiketi + ".txt");
                IDosyayaAktar dosya = rapor;
                dosya.Aktar(yol);
                Console.WriteLine("Rapor: " + yol);
            }
        }

        private GunSonuRaporu RaporOlustur()
        {
            return RaporOlustur(magaza.Simdi);
        }

        private GunSonuRaporu RaporOlustur(DateTime tarih)
        {
            return new GunSonuRaporu(magaza.Oku(), tarih);
        }

        private static void FisYaz(Fis fis)
        {
            Console.WriteLine("Fiş #{0} · {1:dd.MM.yyyy HH:mm} · {2}", fis.No, fis.Zaman, fis.Kasiyer);
            foreach (FisSatiri satir in fis.Satirlar)
                Console.WriteLine("{0} {1} x {2:N2} TL = {3:N2} TL", satir.UrunAdi, satir.Adet, satir.BirimFiyat, satir.Tutar);
            Console.WriteLine("Toplam: {0:N2} TL", fis.Satirlar.Sum(s => s.Tutar));
        }

        private static string UrunKodu() { return Magaza.KodDuzenle(Oku("Ürün kodu")); }
        private static int Sayi(string alan) { return Convert.ToInt32(Oku(alan), CultureInfo.CurrentCulture); }
        private static decimal Para(string alan) { return Convert.ToDecimal(Oku(alan), CultureInfo.CurrentCulture); }

        private static bool EvetHayir(string alan)
        {
            string cevap = Oku(alan).ToLowerInvariant();
            if (cevap == "e") return true;
            if (cevap == "h") return false;
            throw new FormatException();
        }

        private static string Oku(string alan)
        {
            Console.Write(alan + ": ");
            string girdi = Console.ReadLine();
            if (girdi == null) throw new EndOfStreamException();
            return girdi.Trim();
        }
    }
}
