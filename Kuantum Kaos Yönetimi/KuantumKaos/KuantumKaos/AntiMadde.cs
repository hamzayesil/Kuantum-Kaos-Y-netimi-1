using System;

namespace KuantumKaos
{
    public class AntiMadde : KuantumNesnesi, IKritik
    {
        public AntiMadde(string id) : base(id, 10) // Tehlike seviyesi MAX (10)
        {
        }

        public override void AnalizEt()
        {
            Stabilite -= 25; // Çok hızlı düşer!
            Console.WriteLine($"{ID} analiz ediliyor... UYARI: Evrenin dokusu titriyor! (Stabilite -25)");
        }

        public void AcilDurumSogutmasi()
        {
            Stabilite += 50;
            Console.WriteLine($"{ID} için acil durum soğutması uygulandı. (+50)");
        }
    }
}