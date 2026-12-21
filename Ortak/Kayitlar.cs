using System;
using System.Collections.Generic;

namespace MagazaKontrol
{
    public enum Rol { Kasiyer, Depocu, Yonetici }
    public enum AyirmaDurumu { Acik, Satildi, Iptal, SuresiDoldu }
    public enum SayimDurumu { Bekliyor, Onaylandi, Reddedildi }

    public sealed class IsKuraliException : Exception
    {
        public IsKuraliException(string mesaj) : base(mesaj) { }
    }

    public sealed class Kullanici
    {
        public readonly string Ad;
        public readonly Rol Rol;

        public Kullanici(string ad, Rol rol)
        {
            this.Ad = ad;
            this.Rol = rol;
        }
    }

    public sealed class Urun
    {
        private decimal alisFiyati;
        private decimal satisFiyati;

        public string Kod { get; set; }
        public string Ad { get; set; }
        public string Kategori { get; set; }
        public decimal AlisFiyati
        {
            get { return alisFiyati; }
            set
            {
                if (value < 0) throw new IsKuraliException("Alış fiyatı negatif olamaz.");
                alisFiyati = value;
            }
        }
        public decimal SatisFiyati
        {
            get { return satisFiyati; }
            set
            {
                if (value <= 0) throw new IsKuraliException("Satış fiyatı sıfırdan büyük olmalı.");
                satisFiyati = value;
            }
        }
        public bool Aktif { get; set; } = true;
        public int Kapasite { get; set; }
        public int AltSinir { get; set; }
        public int Hedef { get; set; }
        public StokKaydi Stok { get; set; } = new StokKaydi();

        public Urun() { }

        public Urun(string kod, string ad, string kategori, decimal alis, decimal satis, int kapasite, int altSinir, int hedef)
        {
            Kod = kod;
            Ad = ad;
            Kategori = kategori;
            AlisFiyati = alis;
            SatisFiyati = satis;
            Kapasite = kapasite;
            AltSinir = altSinir;
            Hedef = hedef;
        }
    }

    public sealed class StokKaydi
    {
        public int Depo { get; set; }
        public int Raf { get; set; }
        public int Ayrilmis { get; set; }
        public int Karantina { get; set; }
        public int RafSurumu { get; set; }
        public int SatisaAcik { get { return Raf - Ayrilmis; } }

        public override string ToString()
        {
            return string.Format("Depo {0}, raf {1}, ayrılmış {2}, satışa açık {3}, karantina {4}",
                Depo, Raf, Ayrilmis, SatisaAcik, Karantina);
        }
    }

    public sealed class HareketKaydi
    {
        public DateTime Zaman { get; set; }
        public string Kullanici { get; set; }
        public string Tur { get; set; }
        public string UrunKodu { get; set; }
        public string Aciklama { get; set; }
        public StokKaydi Once { get; set; }
        public StokKaydi Sonra { get; set; }
    }

    public sealed class Ayirma
    {
        public int No { get; set; }
        public string UrunKodu { get; set; }
        public string Musteri { get; set; }
        public int Adet { get; set; }
        public DateTime Bitis { get; set; }
        public AyirmaDurumu Durum { get; set; }
    }

    public sealed class Fis
    {
        public int No { get; set; }
        public DateTime Zaman { get; set; }
        public string Kasiyer { get; set; }
        public List<FisSatiri> Satirlar { get; set; } = new List<FisSatiri>();
    }

    public sealed class FisSatiri
    {
        public string UrunKodu { get; set; }
        public string UrunAdi { get; set; }
        public int Adet { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal Tutar { get { return Adet * BirimFiyat; } }
    }

    public sealed class IadeKaydi
    {
        public int FisNo { get; set; }
        public string UrunKodu { get; set; }
        public int Adet { get; set; }
        public bool Saglam { get; set; }
        public decimal Tutar { get; set; }
        public DateTime Zaman { get; set; }
    }

    public sealed class Sayim
    {
        public int No { get; set; }
        public string UrunKodu { get; set; }
        public int Beklenen { get; set; }
        public int Sayilan { get; set; }
        public int RafSurumu { get; set; }
        public string Gorevli { get; set; }
        public string KararVeren { get; set; }
        public string Gerekce { get; set; }
        public DateTime Zaman { get; set; }
        public SayimDurumu Durum { get; set; }
    }

    public sealed class MagazaVerisi
    {
        public int Surum { get; set; } = 1;
        public int SonNumara { get; set; }
        public DateTime DemoZamani { get; set; }
        public List<Urun> Urunler { get; set; } = new List<Urun>();
        public List<HareketKaydi> Hareketler { get; set; } = new List<HareketKaydi>();
        public List<Ayirma> Ayirmalar { get; set; } = new List<Ayirma>();
        public List<Fis> Fisler { get; set; } = new List<Fis>();
        public List<IadeKaydi> Iadeler { get; set; } = new List<IadeKaydi>();
        public List<Sayim> Sayimlar { get; set; } = new List<Sayim>();

        public int YeniNumara()
        {
            SonNumara++;
            return SonNumara;
        }
    }
}
