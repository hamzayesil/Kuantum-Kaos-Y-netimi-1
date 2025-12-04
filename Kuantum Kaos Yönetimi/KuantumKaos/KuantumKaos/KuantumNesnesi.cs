using System;

namespace KuantumKaos
{
    // Tüm nesnelerin atası (Abstract Class)
    public abstract class KuantumNesnesi
    {
        public string ID { get; set; }
        public int TehlikeSeviyesi { get; set; }

        // Kapsülleme (Encapsulation)
        private double _stabilite;

        public double Stabilite
        {
            get { return _stabilite; }
            set
            {
                // 100'den büyükse 100'e sabitle
                if (value > 100)
                {
                    _stabilite = 100;
                }
                // 0 veya daha az ise HATA FIRLAT!
                else if (value <= 0)
                {
                    _stabilite = 0;
                    // Az önce oluşturduğumuz hata sınıfını kullanıyoruz
                    throw new KuantumCokusuException($"KRİTİK HATA! {ID} isimli nesnenin stabilitesi çöktü!");
                }
                else
                {
                    _stabilite = value;
                }
            }
        }

        // Kurucu Metot (Constructor)
        public KuantumNesnesi(string id, int tehlikeSeviyesi)
        {
            ID = id;
            TehlikeSeviyesi = tehlikeSeviyesi;
            Stabilite = 100; // Başlangıçta tam dolu başlasın
        }

        // Soyut Metot (Alt sınıflar doldurmak zorunda)
        public abstract void AnalizEt();

        // Bilgi veren metot
        public string DurumBilgisi()
        {
            return $"[ID: {ID}] - Stabilite: %{Stabilite:F2} - Tehlike: {TehlikeSeviyesi}";
        }
    }
}