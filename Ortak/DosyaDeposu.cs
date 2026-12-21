using System;
using System.IO;
using System.Xml.Serialization;

namespace MagazaKontrol
{
    public interface IVeriDeposu
    {
        MagazaVerisi Oku();
        void Kaydet(MagazaVerisi veri);
    }

    public sealed class DosyaDeposu : IVeriDeposu, IDisposable
    {
        private static readonly XmlSerializer Serilestirici = new XmlSerializer(typeof(MagazaVerisi));
        private readonly string yol;
        private readonly FileStream kilit;

        public DosyaDeposu(string yol)
        {
            this.yol = Path.GetFullPath(yol);
            Directory.CreateDirectory(Path.GetDirectoryName(this.yol));
            kilit = new FileStream(this.yol + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        }

        public MagazaVerisi Oku()
        {
            try
            {
                using (FileStream dosya = File.OpenRead(yol))
                {
                    MagazaVerisi veri = (MagazaVerisi)Serilestirici.Deserialize(dosya);
                    if (veri == null || veri.Surum != 1)
                        throw new IsKuraliException("Veri dosyasının sürümü desteklenmiyor.");
                    return veri;
                }
            }
            catch (FileNotFoundException)
            {
                return null;
            }
            catch (InvalidOperationException)
            {
                throw new IsKuraliException("Veri dosyası okunamadı. Mevcut dosya korunuyor.");
            }
        }

        public void Kaydet(MagazaVerisi veri)
        {
            string gecici = yol + ".tmp";
            try
            {
                using (FileStream dosya = File.Create(gecici))
                {
                    Serilestirici.Serialize(dosya, veri);
                    dosya.Flush(true);
                }
                if (File.Exists(yol))
                    File.Replace(gecici, yol, null);
                else
                    File.Move(gecici, yol);
            }
            finally
            {
                if (File.Exists(gecici))
                    File.Delete(gecici);
            }
        }

        public void Dispose()
        {
            kilit.Dispose();
        }
    }
}
