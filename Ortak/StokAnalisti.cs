using System;
using System.Collections.Generic;
using System.Linq;

namespace MagazaKontrol
{
    public sealed class StokAnalizi
    {
        public const int IncelemeGunu = 7;
        public const int AsgariSatisGunu = 3;
        public const int PlanGunu = 3;
        public const int EnUzunSenaryo = 30;

        public readonly Urun Urun;
        public readonly long SatilanAdet;
        public readonly int SatisYapilanGun;
        public readonly bool BekleyenSayim;

        public StokAnalizi(Urun urun, long satilanAdet, int satisYapilanGun, bool bekleyenSayim)
        {
            Urun = urun;
            SatilanAdet = satilanAdet;
            SatisYapilanGun = satisYapilanGun;
            BekleyenSayim = bekleyenSayim;
        }

        public long Kullanilabilir { get { return (long)Urun.Stok.Depo + Urun.Stok.SatisaAcik; } }
        public bool VeriYeterli { get { return SatisYapilanGun >= AsgariSatisGunu; } }
        public decimal GunlukOrtalama { get { return (decimal)SatilanAdet / IncelemeGunu; } }
        public decimal KarsilamaGunu { get { return Kullanilabilir / GunlukOrtalama; } }
        public int RafOnerisi { get { return Magaza.RafOnerisi(Urun); } }

        public int RiskSirasi
        {
            get
            {
                if (Kullanilabilir == 0 || VeriYeterli && TahminiIhtiyac(PlanGunu) > Kullanilabilir) return 0;
                if (Urun.Stok.SatisaAcik <= Urun.AltSinir || BekleyenSayim) return 1;
                if (!VeriYeterli) return 2;
                return 3;
            }
        }

        public string Risk
        {
            get
            {
                switch (RiskSirasi)
                {
                    case 0: return "Kritik";
                    case 1: return "İzle";
                    case 2: return "Veri az";
                    default: return "Dengeli";
                }
            }
        }

        public decimal TahminiIhtiyac(int gun)
        {
            if (!VeriYeterli) throw new IsKuraliException("Tahmin için en az 3 farklı günde satış olmalı.");
            if (gun < 1 || gun > EnUzunSenaryo)
                throw new IsKuraliException("Senaryo süresi 1–30 gün arasında olmalı.");
            return Math.Ceiling((decimal)SatilanAdet * gun / IncelemeGunu);
        }
    }

    public static class StokAnalisti
    {
        public static List<StokAnalizi> Incele(MagazaVerisi veri, DateTime tarih)
        {
            DateTime bugun = tarih.Date;
            DateTime ilkGun = bugun.AddDays(-StokAnalizi.IncelemeGunu);
            List<Fis> donemFisleri = veri.Fisler.Where(f => f.Zaman >= ilkGun && f.Zaman < bugun).ToList();
            List<StokAnalizi> analizler = new List<StokAnalizi>();
            foreach (Urun urun in veri.Urunler)
            {
                if (!urun.Aktif) continue;
                long adet = 0;
                HashSet<DateTime> gunler = new HashSet<DateTime>();
                foreach (Fis fis in donemFisleri)
                {
                    foreach (FisSatiri satir in fis.Satirlar)
                    {
                        if (satir.UrunKodu != urun.Kod) continue;
                        adet += satir.Adet;
                        gunler.Add(fis.Zaman.Date);
                    }
                }
                bool sayimVar = veri.Sayimlar.Any(s => s.UrunKodu == urun.Kod && s.Durum == SayimDurumu.Bekliyor);
                analizler.Add(new StokAnalizi(urun, adet, gunler.Count, sayimVar));
            }
            return analizler.OrderBy(a => a.RiskSirasi).ThenBy(a => a.Kullanilabilir)
                .ThenBy(a => a.Urun.Kod, StringComparer.OrdinalIgnoreCase).ToList();
        }
    }
}
