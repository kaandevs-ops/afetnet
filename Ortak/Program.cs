using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace MagazaKontrol
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
            CultureInfo.CurrentUICulture = CultureInfo.CurrentCulture;

            try
            {
                bool analizDemosu = args.Contains("--analiz-demo");
                bool demo = args.Contains("--demo") || analizDemosu;
                string klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MagazaKontrol");
                string yol = Path.Combine(klasor, analizDemosu ? "analiz-demo.xml" : demo ? "demo.xml" : "magaza.xml");
                for (int i = 0; i < args.Length; i++)
                {
                    if (args[i] == "--demo" || args[i] == "--analiz-demo") continue;
                    if (args[i] == "--veri" && i + 1 < args.Length)
                    {
                        yol = args[++i];
                        continue;
                    }
                    throw new IsKuraliException("Kullanım: MagazaKontrol [--demo | --analiz-demo] [--veri DOSYA]");
                }
                yol = Path.GetFullPath(yol);
                using (DosyaDeposu depo = new DosyaDeposu(yol))
                {
                    Magaza magaza = new Magaza(depo, () => DateTime.Now, demo, analizDemosu);
                    if (demo)
                    {
                        Urun ornek = magaza.Oku().Urunler.FirstOrDefault();
                        if (ornek != null) Console.WriteLine("Örnek ürün: " + ornek.Kod + " · " + ornek.Ad);
                    }
                    new KonsolMenu(magaza, Path.GetDirectoryName(yol), demo).Baslat();
                }
                return 0;
            }
            catch (EndOfStreamException) { return 0; }
            catch (IsKuraliException hata) { Console.WriteLine(hata.Message); }
            catch (IOException) { Console.WriteLine("Veri dosyasına erişilemedi. Başka bir oturumun açık olup olmadığını kontrol edin."); }
            catch (UnauthorizedAccessException) { Console.WriteLine("Veri klasörüne erişim izni yok."); }
            return 1;
        }
    }
}
