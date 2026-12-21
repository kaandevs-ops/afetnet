using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace MagazaKontrol
{
    public interface IEkranaYaz
    {
        void Yaz();
    }

    public interface IDosyayaAktar
    {
        void Aktar(string yol);
    }

    public sealed class RaporTablosu<T>
    {
        private readonly string[] basliklar;
        private readonly Func<T, string[]> hucreleriAl;

        public RaporTablosu(string[] basliklar, Func<T, string[]> hucreleriAl)
        {
            this.basliklar = basliklar;
            this.hucreleriAl = hucreleriAl;
        }

        public void Yaz(IEnumerable<T> satirlar)
        {
            List<string[]> satirMetinleri = new List<string[]> { basliklar };
            foreach (T satir in satirlar)
                satirMetinleri.Add(hucreleriAl(satir));

            int[] genislikler = new int[basliklar.Length];
            for (int i = 0; i < genislikler.Length; i++)
                genislikler[i] = Math.Min(28, satirMetinleri.Max(satir => satir[i].Length));

            foreach (string[] satir in satirMetinleri)
            {
                for (int i = 0; i < satir.Length; i++)
                {
                    string hucre = satir[i];
                    if (hucre.Length > genislikler[i])
                        hucre = hucre.Substring(0, genislikler[i] - 1) + "…";
                    Console.Write(hucre.PadRight(genislikler[i] + 2));
                }
                Console.WriteLine();
            }
            if (satirMetinleri.Count == 1) Console.WriteLine("Kayıt yok.");
        }
    }

    public class Rapor
    {
        protected readonly DateTime Tarih;

        protected Rapor(DateTime tarih)
        {
            Tarih = tarih;
        }

        public string Ozet()
        {
            return "Mağaza raporu | " + Tarih.ToString("dd.MM.yyyy");
        }
    }

    public sealed class GunSonuRaporu : Rapor, IEkranaYaz, IDosyayaAktar
    {
        private static readonly string Ayirac;
        private static int hazirlananRapor;
        private readonly int fisSayisi;
        private readonly decimal brut;
        private readonly decimal iade;
        private readonly int kritik;
        private readonly int bekleyen;

        static GunSonuRaporu()
        {
            Ayirac = new string('-', 42);
        }

        public GunSonuRaporu(MagazaVerisi veri, DateTime tarih) : base(tarih)
        {
            List<Fis> fisler = veri.Fisler.Where(f => f.Zaman.Date == tarih.Date).ToList();
            fisSayisi = fisler.Count;
            brut = fisler.Sum(f => f.Satirlar.Sum(s => s.Tutar));
            iade = veri.Iadeler.Where(i => i.Zaman.Date == tarih.Date).Sum(i => i.Tutar);
            kritik = veri.Urunler.Count(u => u.Aktif && u.Stok.SatisaAcik <= u.AltSinir);
            bekleyen = veri.Sayimlar.Count(s => s.Durum == SayimDurumu.Bekliyor);
            hazirlananRapor++;
        }

        public new string Ozet()
        {
            return string.Format("Gün sonu | {0:dd.MM.yyyy} | Net satış {1:N2} TL", Tarih, brut - iade);
        }

        public void Yaz()
        {
            Console.WriteLine(Metin());
        }

        public void Aktar(string yol)
        {
            File.WriteAllText(yol, Metin(), new UTF8Encoding(true));
        }

        private string Metin()
        {
            decimal ortalama = fisSayisi == 0 ? 0 : brut / fisSayisi;
            Rapor genel = this;
            StringBuilder metin = new StringBuilder();
            metin.AppendLine(genel.Ozet()).AppendLine(Ozet()).AppendLine(Ayirac);
            metin.AppendFormat("Fiş sayısı           {0}\n", fisSayisi);
            metin.AppendFormat("Brüt satış           {0:N2} TL\n", brut);
            metin.AppendFormat("İade toplamı         {0:N2} TL\n", iade);
            metin.AppendFormat("Net satış            {0:N2} TL\n", brut - iade);
            metin.AppendFormat("Ortalama fiş         {0:N2} TL\n", ortalama);
            metin.AppendFormat("Kritik raf (güncel)  {0}\n", kritik);
            metin.AppendFormat("Bekleyen sayım       {0}\n", bekleyen);
            metin.AppendFormat("Oturumdaki rapor     {0}", hazirlananRapor);
            return metin.ToString();
        }
    }
}
