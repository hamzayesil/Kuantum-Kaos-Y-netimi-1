using System;

namespace KuantumKaos
{
    // Hem miras alır (Inheritance) hem arayüzü uygular (Interface Implementation)
    public class KaranlikMadde : KuantumNesnesi, IKritik
    {
        public KaranlikMadde(string id) : base(id, 5) // Tehlike seviyesi 5
        {
        }

        public override void AnalizEt()
        {
            Stabilite -= 15; // Daha fazla zarar verir
            Console.WriteLine($"{ID} analiz edildi. DİKKAT: Karanlık madde radyasyonu! (Stabilite -15)");
        }

        // IKritik arayüzünden gelen metot
        public void AcilDurumSogutmasi()
        {
            Stabilite += 50; // Soğutma işlemi
            Console.WriteLine($"{ID} soğutuldu. Stabilite normale dönüyor. (+50)");
        }
    }
}