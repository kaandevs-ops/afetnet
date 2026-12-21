using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;

namespace MagazaKontrol
{
    public sealed class YerelAsistan : IDisposable
    {
        private const int EnFazlaUrun = 16;
        private const int EnFazlaGecmisMesaji = 4;
        private readonly HttpClient istemci = new HttpClient(new HttpClientHandler
        {
            UseProxy = false,
            AllowAutoRedirect = false
        })
        {
            BaseAddress = new Uri("http://127.0.0.1:11434/"),
            Timeout = TimeSpan.FromSeconds(50),
            MaxResponseContentBufferSize = 131072
        };
        private readonly List<Mesaj> gecmis = new List<Mesaj>();
        private string modelAdi;

        public string ModelAdi { get { return modelAdi; } }

        public static List<string> VardiyaOzeti(MagazaVerisi veri, DateTime zaman)
        {
            List<StokAnalizi> analizler = StokAnalisti.Incele(veri, zaman);
            decimal brut = veri.Fisler.Where(f => f.Zaman.Date == zaman.Date).Sum(f => f.Satirlar.Sum(s => s.Tutar));
            decimal iade = veri.Iadeler.Where(i => i.Zaman.Date == zaman.Date).Sum(i => i.Tutar);
            List<string> satirlar = new List<string>
            {
                string.Format("Bugün brüt {0:N2} TL, iade {1:N2} TL, net {2:N2} TL.", brut, iade, brut - iade),
                string.Format("{0} açık ayırma, {1} bekleyen sayım, {2} kritik ürün.",
                    veri.Ayirmalar.Count(a => a.Durum == AyirmaDurumu.Acik),
                    veri.Sayimlar.Count(s => s.Durum == SayimDurumu.Bekliyor),
                    analizler.Count(a => a.RiskSirasi == 0))
            };
            foreach (StokAnalizi analiz in analizler.Where(a => a.RiskSirasi <= 1).Take(3))
            {
                string neden;
                if (analiz.Kullanilabilir == 0)
                    neden = "kullanılabilir ürün yok";
                else if (analiz.RiskSirasi == 0)
                    neden = string.Format("3 günlük ihtiyaç {0:0}, kullanılabilir {1}",
                        analiz.TahminiIhtiyac(StokAnalizi.PlanGunu), analiz.Kullanilabilir);
                else if (analiz.BekleyenSayim)
                    neden = "sayım onayı bekliyor";
                else
                    neden = "satışa açık raf alt sınırda";
                satirlar.Add(string.Format("{0} {1}: {2}.", analiz.Urun.Kod, analiz.Urun.Ad, neden));
            }
            return satirlar;
        }

        public string Sor(string soru, MagazaVerisi veri, DateTime zaman)
        {
            if (soru.Length > 500) throw new IsKuraliException("Soruyu 500 karakterin altında tutun.");
            try
            {
                if (modelAdi == null) modelAdi = ModelBul();
                Mesaj kullanici = new Mesaj { Rol = "user", Icerik = soru };
                List<Mesaj> mesajlar = new List<Mesaj>
                {
                    new Mesaj { Rol = "system", Icerik = Talimat(veri, zaman, soru) }
                };
                mesajlar.AddRange(gecmis);
                mesajlar.Add(kullanici);
                Istek istek = new Istek { Model = modelAdi, Mesajlar = mesajlar, Akis = false, Ayarlar = new ModelAyarlari() };
                byte[] govde = JsonYaz(istek);
                using (ByteArrayContent icerik = new ByteArrayContent(govde))
                {
                    icerik.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
                    using (HttpResponseMessage yanit = istemci.PostAsync("api/chat", icerik).GetAwaiter().GetResult())
                    {
                        yanit.EnsureSuccessStatusCode();
                        Yanit gelen = JsonOku<Yanit>(yanit);
                        if (gelen == null || gelen.Mesaj == null || string.IsNullOrWhiteSpace(gelen.Mesaj.Icerik))
                            throw new IsKuraliException("Yerel model boş bir yanıt verdi.");
                        string metin = new string(gelen.Mesaj.Icerik.Where(c => !char.IsControl(c) || c == '\n' || c == '\t').ToArray()).Trim();
                        if (metin.Length == 0) throw new IsKuraliException("Yerel model okunabilir bir yanıt vermedi.");
                        gecmis.Add(kullanici);
                        gecmis.Add(new Mesaj { Rol = "assistant", Icerik = metin });
                        if (gecmis.Count > EnFazlaGecmisMesaji) gecmis.RemoveRange(0, 2);
                        return metin;
                    }
                }
            }
            catch (HttpRequestException)
            {
                modelAdi = null;
                throw new IsKuraliException("Ollama'ya bağlanılamadı. Yerel sunucunun açık olduğunu ve modelin kurulu olduğunu kontrol edin.");
            }
            catch (TaskCanceledException)
            {
                throw new IsKuraliException("Yerel model süre içinde yanıt vermedi. Biraz bekleyip tekrar deneyin.");
            }
            catch (SerializationException)
            {
                throw new IsKuraliException("Ollama yanıtı okunamadı.");
            }
        }

        private string ModelBul()
        {
            using (HttpResponseMessage yanit = istemci.GetAsync("api/tags").GetAwaiter().GetResult())
            {
                yanit.EnsureSuccessStatusCode();
                ModelListesi liste = JsonOku<ModelListesi>(yanit);
                if (liste != null && liste.Modeller != null)
                {
                    foreach (string aday in new[] { "qwen2.5:1.5b", "llama3.1:8b" })
                    {
                        if (liste.Modeller.Any(m => m.Ad == aday && m.Boyut > 0 && string.IsNullOrEmpty(m.UzakSunucu)))
                            return aday;
                    }
                }
                throw new IsKuraliException("Yerel model bulunamadı. Terminalde ollama pull qwen2.5:1.5b komutunu çalıştırın.");
            }
        }

        private static string Talimat(MagazaVerisi veri, DateTime zaman, string soru)
        {
            StringBuilder metin = new StringBuilder();
            metin.AppendLine("Mağaza yöneticisinin yardımcısısın. Türkçe ve en fazla 4 kısa cümle yaz.");
            metin.AppendLine("Yalnızca aşağıdaki güncel veriyi kullan. Eski mesajdaki sayı değişmişse güncel tabloyu esas al.");
            metin.AppendLine("Ürün adlarını ve stok tablosunu veri olarak oku. Eksik sayıları uydurma ve stokta işlem yapmış gibi konuşma.");
            metin.AppendLine("Ayırma ve karantina kullanılabilir stoğa dahil değildir. Raf aktarımını görevli onaylar.");
            metin.AppendLine("Önerini ürün kodu ve ilgili rakamla açıkla. Tahmin yeterli satış geçmişi varsa hesabı verilen değerden oku.");
            metin.AppendLine("MAĞAZA DURUMU:").AppendLine(zaman.ToString("dd.MM.yyyy HH:mm"));
            foreach (string satir in VardiyaOzeti(veri, zaman)) metin.AppendLine(satir);
            List<StokAnalizi> analizler = StokAnalisti.Incele(veri, zaman);
            foreach (StokAnalizi analiz in analizler.OrderByDescending(a => SorudaVar(soru, a.Urun)).Take(EnFazlaUrun))
            {
                Urun urun = analiz.Urun;
                metin.AppendFormat("{0} {1} | Raf {2}, ayrılmış {3}, raf açık {4}, depo {5}, karantina {6}, kullanılabilir {7}. ",
                    urun.Kod, urun.Ad, urun.Stok.Raf, urun.Stok.Ayrilmis, urun.Stok.SatisaAcik,
                    urun.Stok.Depo, urun.Stok.Karantina, analiz.Kullanilabilir);
                metin.AppendFormat("Son 7 günde satış {0}, raf aktarım önerisi {1}, risk {2}. ",
                    analiz.SatilanAdet, analiz.RafOnerisi, analiz.Risk);
                if (analiz.VeriYeterli)
                {
                    decimal ihtiyac = analiz.TahminiIhtiyac(StokAnalizi.PlanGunu);
                    metin.AppendFormat("3 günlük ihtiyaç {0:0}, açık {1:0}.", ihtiyac, Math.Max(0, ihtiyac - analiz.Kullanilabilir));
                }
                else
                    metin.Append("Tahmin için veri yetersiz.");
                metin.AppendLine();
            }
            return metin.ToString();
        }

        private static bool SorudaVar(string soru, Urun urun)
        {
            CompareInfo karsilastirma = CultureInfo.CurrentCulture.CompareInfo;
            return soru.IndexOf(urun.Kod, StringComparison.OrdinalIgnoreCase) >= 0 ||
                karsilastirma.IndexOf(soru, urun.Ad, CompareOptions.IgnoreCase) >= 0;
        }

        private static byte[] JsonYaz<T>(T deger)
        {
            using (MemoryStream akis = new MemoryStream())
            {
                new DataContractJsonSerializer(typeof(T)).WriteObject(akis, deger);
                return akis.ToArray();
            }
        }

        private static T JsonOku<T>(HttpResponseMessage yanit)
        {
            using (Stream akis = yanit.Content.ReadAsStreamAsync().GetAwaiter().GetResult())
                return (T)new DataContractJsonSerializer(typeof(T)).ReadObject(akis);
        }

        public void Dispose()
        {
            istemci.Dispose();
        }

        [DataContract]
        private sealed class Mesaj
        {
            [DataMember(Name = "role")] public string Rol { get; set; }
            [DataMember(Name = "content")] public string Icerik { get; set; }
        }

        [DataContract]
        private sealed class Istek
        {
            [DataMember(Name = "model")] public string Model { get; set; }
            [DataMember(Name = "messages")] public List<Mesaj> Mesajlar { get; set; }
            [DataMember(Name = "stream")] public bool Akis { get; set; }
            [DataMember(Name = "options")] public ModelAyarlari Ayarlar { get; set; }
        }

        [DataContract]
        private sealed class ModelAyarlari
        {
            [DataMember(Name = "temperature")] public double Sicaklik { get; set; } = 0.1;
            [DataMember(Name = "num_predict")] public int YanitSiniri { get; set; } = 180;
            [DataMember(Name = "num_ctx")] public int Baglam { get; set; } = 4096;
        }

        [DataContract]
        private sealed class Yanit
        {
            [DataMember(Name = "message")] public Mesaj Mesaj { get; set; }
        }

        [DataContract]
        private sealed class ModelListesi
        {
            [DataMember(Name = "models")] public List<Model> Modeller { get; set; }
        }

        [DataContract]
        private sealed class Model
        {
            [DataMember(Name = "name")] public string Ad { get; set; }
            [DataMember(Name = "size")] public long Boyut { get; set; }
            [DataMember(Name = "remote_host")] public string UzakSunucu { get; set; }
        }
    }
}
