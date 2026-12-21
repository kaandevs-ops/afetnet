using System;

namespace MagazaKontrol
{
    public sealed class Stok
    {
        private int depo;
        private int raf;
        private int ayrilmis;
        private int karantina;
        private int rafSurumu;
        private readonly int kapasite;

        public Stok(StokKaydi kayit, int kapasite)
        {
            depo = kayit.Depo;
            raf = kayit.Raf;
            ayrilmis = kayit.Ayrilmis;
            karantina = kayit.Karantina;
            rafSurumu = kayit.RafSurumu;
            this.kapasite = kapasite;
        }

        public void Degistir(int depoFarki, int rafFarki, int ayirmaFarki, int karantinaFarki)
        {
            long yeniDepo = (long)depo + depoFarki;
            long yeniRaf = (long)raf + rafFarki;
            long yeniAyirma = (long)ayrilmis + ayirmaFarki;
            long yeniKarantina = (long)karantina + karantinaFarki;

            if (yeniDepo < 0 || yeniDepo > int.MaxValue || yeniKarantina < 0 || yeniKarantina > int.MaxValue)
                throw new IsKuraliException("Depo veya karantina miktarı geçersiz.");
            if (yeniRaf > kapasite)
                throw new IsKuraliException("Rafta bu işlem için yeterli yer yok.");
            if (yeniRaf < 0 || yeniAyirma < 0 || yeniAyirma > yeniRaf)
                throw new IsKuraliException("Satışa açık raf miktarı yetersiz veya aktif ayırma var.");

            depo = (int)yeniDepo;
            raf = (int)yeniRaf;
            ayrilmis = (int)yeniAyirma;
            karantina = (int)yeniKarantina;
            if (rafFarki != 0)
                rafSurumu++;
        }

        public StokKaydi KaydaDonustur()
        {
            return new StokKaydi
            {
                Depo = depo, Raf = raf, Ayrilmis = ayrilmis, Karantina = karantina, RafSurumu = rafSurumu
            };
        }
    }

    public abstract class StokHareketi
    {
        protected readonly int Adet;

        protected StokHareketi(int adet)
        {
            if (adet <= 0) throw new IsKuraliException("Adet sıfırdan büyük olmalı.");
            Adet = adet;
        }

        public abstract string Tur { get; }
        public abstract void Uygula(Stok stok);
        public virtual string Ozet() { return string.Format("{0}: {1} adet", Tur, Adet); }
    }

    public sealed class MalKabul : StokHareketi
    {
        public MalKabul(int adet) : base(adet) { }
        public override string Tur { get { return "Mal kabulü"; } }
        public override void Uygula(Stok stok) { stok.Degistir(Adet, 0, 0, 0); }
    }

    public sealed class RafAktarimi : StokHareketi
    {
        public RafAktarimi(int adet) : base(adet) { }
        public override string Tur { get { return "Raf aktarımı"; } }
        public override void Uygula(Stok stok) { stok.Degistir(-Adet, Adet, 0, 0); }
        public override string Ozet() { return string.Format("Depodan rafa {0} adet", Adet); }
    }

    public sealed class AyirmaHareketi : StokHareketi
    {
        private readonly bool birak;
        public AyirmaHareketi(int adet, bool birak) : base(adet) { this.birak = birak; }
        public override string Tur { get { return birak ? "Ayırma çözümü" : "Ayırma"; } }
        public override void Uygula(Stok stok) { stok.Degistir(0, 0, birak ? -Adet : Adet, 0); }
    }

    public sealed class SatisHareketi : StokHareketi
    {
        private readonly bool ayrilmis;
        public SatisHareketi(int adet, bool ayrilmis) : base(adet) { this.ayrilmis = ayrilmis; }
        public override string Tur { get { return "Satış"; } }
        public override void Uygula(Stok stok) { stok.Degistir(0, -Adet, ayrilmis ? -Adet : 0, 0); }
    }

    public sealed class IadeHareketi : StokHareketi
    {
        private readonly bool saglam;
        public IadeHareketi(int adet, bool saglam) : base(adet) { this.saglam = saglam; }
        public override string Tur { get { return saglam ? "Sağlam iade" : "Hasarlı iade"; } }
        public override void Uygula(Stok stok) { stok.Degistir(0, saglam ? Adet : 0, 0, saglam ? 0 : Adet); }
    }

    public sealed class SayimDuzeltmesi : StokHareketi
    {
        private readonly int fark;
        public SayimDuzeltmesi(int fark) : base(Math.Max(1, Math.Abs(fark))) { this.fark = fark; }
        public override string Tur { get { return "Sayım düzeltmesi"; } }
        public override void Uygula(Stok stok) { stok.Degistir(0, fark, 0, 0); }
        public override string Ozet() { return string.Format("Sayım farkı: {0:+0;-0;0} adet", fark); }
    }
}
