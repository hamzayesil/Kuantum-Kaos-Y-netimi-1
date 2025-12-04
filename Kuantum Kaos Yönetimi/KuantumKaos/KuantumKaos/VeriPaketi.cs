using System;

namespace KuantumKaos
{
    // VeriPaketi sadece KuantumNesnesi'nden miras alır.
    // Tehlikeli olmadığı için IKritik arayüzünü ALMAZ.
    public class VeriPaketi : KuantumNesnesi
    {
        // Yapıcı metot (Constructor): Base (ata) sınıfa ID ve Tehlike Seviyesini gönderir.
        public VeriPaketi(string id) : base(id, 1) // Tehlike seviyesi sabit 1
        {
        }

        // Abstract metodu doldurmak zorundayız (Override)
        public override void AnalizEt()
        {
            // Stabiliteyi 5 azalt
            Stabilite -= 5;
            Console.WriteLine($"{ID} analiz edildi. Veri içeriği güvenli. (Stabilite -5)");
        }
    }
}