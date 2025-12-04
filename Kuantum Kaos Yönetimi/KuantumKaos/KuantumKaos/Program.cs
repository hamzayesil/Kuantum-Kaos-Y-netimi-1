using System;
using System.Collections.Generic;

namespace KuantumKaos
{
    class Program
    {
        static void Main(string[] args)
        {
            List<KuantumNesnesi> envanter = new List<KuantumNesnesi>();
            Random rnd = new Random();

            Console.WriteLine("--- OMEGA SEKTÖRÜ KUANTUM AMBARINA HOŞ GELDİNİZ ---");

            while (true)
            {
                Console.WriteLine("\n--- KONTROL PANELİ ---");
                Console.WriteLine("1. Yeni Nesne Ekle");
                Console.WriteLine("2. Tüm Envanteri Listele");
                Console.WriteLine("3. Nesneyi Analiz Et");
                Console.WriteLine("4. Acil Durum Soğutması Yap (Sadece Kritik!)");
                Console.WriteLine("5. Çıkış");
                Console.Write("Seçiminiz: ");

                // DEĞİŞİKLİK 1: ?? "" ekledik. (Boş gelirse boş tırnak kabul et demek)
                string secim = Console.ReadLine() ?? "";

                try
                {
                    switch (secim)
                    {
                        case "1":
                            int tip = rnd.Next(1, 4);
                            string yeniId = "R-" + rnd.Next(1000, 9999);

                            if (tip == 1)
                            {
                                envanter.Add(new VeriPaketi(yeniId));
                                Console.WriteLine(">> Yeni VERİ PAKETİ depoya alındı.");
                            }
                            else if (tip == 2)
                            {
                                envanter.Add(new KaranlikMadde(yeniId));
                                Console.WriteLine(">> UYARI: KARANLIK MADDE tespit edildi!");
                            }
                            else
                            {
                                envanter.Add(new AntiMadde(yeniId));
                                Console.WriteLine(">> ALARM: ANTİ MADDE girişi yapıldı!");
                            }
                            break;

                        case "2":
                            Console.WriteLine("\n--- GÜNCEL ENVANTER ---");
                            if (envanter.Count == 0) Console.WriteLine("Depo boş.");

                            foreach (var nesne in envanter)
                            {
                                Console.WriteLine(nesne.DurumBilgisi());
                            }
                            break;

                        case "3":
                            Console.Write("Analiz edilecek ID'yi girin: ");
                            // DEĞİŞİKLİK 2: ?? "" ekledik
                            string analizId = Console.ReadLine() ?? "";

                            // DEĞİŞİKLİK 3: Türün sonuna '?' koyduk (KuantumNesnesi?)
                            // Bu, "Bu değişken null (boş) olabilir" demektir.
                            KuantumNesnesi? analizEdilecek = envanter.Find(x => x.ID == analizId);

                            if (analizEdilecek != null)
                            {
                                analizEdilecek.AnalizEt();
                            }
                            else
                            {
                                Console.WriteLine("HATA: Böyle bir ID bulunamadı!");
                            }
                            break;

                        case "4":
                            Console.Write("Soğutulacak ID'yi girin: ");
                            // DEĞİŞİKLİK 4: ?? "" ekledik
                            string sogutmaId = Console.ReadLine() ?? "";

                            // DEĞİŞİKLİK 5: Türün sonuna '?' koyduk
                            KuantumNesnesi? sogutulacak = envanter.Find(x => x.ID == sogutmaId);

                            if (sogutulacak != null)
                            {
                                if (sogutulacak is IKritik kritikNesne)
                                {
                                    kritikNesne.AcilDurumSogutmasi();
                                }
                                else
                                {
                                    Console.WriteLine("HATA: Bu nesne sıradan bir veri paketidir, soğutulamaz!");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Nesne bulunamadı.");
                            }
                            break;

                        case "5":
                            Console.WriteLine("Sistem kapatılıyor...");
                            return;

                        default:
                            Console.WriteLine("Geçersiz işlem!");
                            break;
                    }
                }
                catch (KuantumCokusuException ex)
                {
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("\n************************************************");
                    Console.WriteLine("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
                    Console.WriteLine($"SEBEP: {ex.Message}");
                    Console.WriteLine("************************************************");
                    Console.ResetColor();
                    return;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Beklenmeyen bir hata oluştu: {ex.Message}");
                }
            }
        }
    }
}