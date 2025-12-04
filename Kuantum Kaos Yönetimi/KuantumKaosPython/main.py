import random
from abc import ABC, abstractmethod

# 1. ÖZEL HATA SINIFI
class KuantumCokusuException(Exception):
    def __init__(self, mesaj):
        super().__init__(mesaj)

# 2. ARAYÜZ (INTERFACE) BENZERİ YAPI
class IKritik(ABC):
    @abstractmethod
    def acil_durum_sogutmasi(self):
        pass

# 3. ANA SOYUT SINIF (ABSTRACT CLASS)
class KuantumNesnesi(ABC):
    def __init__(self, nesne_id, tehlike_seviyesi):
        self.id = nesne_id
        self.tehlike_seviyesi = tehlike_seviyesi
        self._stabilite = 100.0 # Gizli değişken (Encapsulation)

    # Stabilite Okuma (Getter)
    @property
    def stabilite(self):
        return self._stabilite

    # Stabilite Yazma (Setter) - KAPSÜLLEME BURADA
    @stabilite.setter
    def stabilite(self, value):
        if value > 100:
            self._stabilite = 100
        elif value <= 0:
            self._stabilite = 0
            # Hatayı fırlat
            raise KuantumCokusuException(f"KRİTİK HATA! {self.id} patladı!")
        else:
            self._stabilite = value

    @abstractmethod
    def analiz_et(self):
        pass

    def durum_bilgisi(self):
        return f"[ID: {self.id}] - Stabilite: %{self.stabilite:.2f} - Tehlike: {self.tehlike_seviyesi}"

# 4. ALT SINIFLAR
class VeriPaketi(KuantumNesnesi):
    def __init__(self, nesne_id):
        super().__init__(nesne_id, 1) # Tehlike seviyesi 1

    def analiz_et(self):
        # Setter tetiklenir
        self.stabilite -= 5
        print(f"{self.id} analiz edildi. Güvenli. (Stabilite -5)")

class KaranlikMadde(KuantumNesnesi, IKritik):
    def __init__(self, nesne_id):
        super().__init__(nesne_id, 5)

    def analiz_et(self):
        self.stabilite -= 15
        print(f"{self.id} analiz edildi. DİKKAT: Radyasyon! (Stabilite -15)")

    def acil_durum_sogutmasi(self):
        self.stabilite += 50
        print(f"{self.id} soğutuldu. (+50)")

class AntiMadde(KuantumNesnesi, IKritik):
    def __init__(self, nesne_id):
        super().__init__(nesne_id, 10)

    def analiz_et(self):
        self.stabilite -= 25
        print(f"{self.id} analiz... EVREN TİTRİYOR! (Stabilite -25)")

    def acil_durum_sogutmasi(self):
        self.stabilite += 50
        print(f"{self.id} için acil soğutma yapıldı. (+50)")

# 5. OYNANIŞ DÖNGÜSÜ (MAIN)
def main():
    envanter = [] # Python Listesi
    
    print("--- PYTHON KUANTUM AMBARI ---")

    while True:
        print("\n1. Yeni Nesne Ekle")
        print("2. Listele")
        print("3. Analiz Et")
        print("4. Soğutma Yap")
        print("5. Çıkış")
        
        secim = input("Seçim: ")

        try:
            if secim == "1":
                tip = random.randint(1, 3)
                yeni_id = f"R-{random.randint(1000, 9999)}"

                if tip == 1:
                    envanter.append(VeriPaketi(yeni_id))
                    print("Veri Paketi eklendi.")
                elif tip == 2:
                    envanter.append(KaranlikMadde(yeni_id))
                    print("Karanlık Madde eklendi!")
                else:
                    envanter.append(AntiMadde(yeni_id))
                    print("ALARM: Anti Madde eklendi!")

            elif secim == "2":
                if not envanter:
                    print("Depo boş.")
                else:
                    for nesne in envanter:
                        print(nesne.durum_bilgisi())

            elif secim == "3":
                a_id = input("Analiz ID: ")
                # Python'da bulma işlemi (Tek satırda döngü)
                bulunan = next((x for x in envanter if x.id == a_id), None)

                if bulunan:
                    bulunan.analiz_et()
                else:
                    print("Bulunamadı.")

            elif secim == "4":
                s_id = input("Soğutma ID: ")
                sogutulacak = next((x for x in envanter if x.id == s_id), None)

                if sogutulacak:
                    # Type Checking (isinstance)
                    if isinstance(sogutulacak, IKritik):
                        sogutulacak.acil_durum_sogutmasi()
                    else:
                        print("HATA: Bu nesne soğutulamaz!")
                else:
                    print("Bulunamadı.")

            elif secim == "5":
                print("Çıkılıyor...")
                break
            
            else:
                print("Geçersiz işlem.")

        except KuantumCokusuException as ex:
            print("\n!!! SİSTEM ÇÖKTÜ !!!")
            print(f"Sebep: {ex}")
            break # Oyunu bitir
        except Exception as e:
            print(f"Beklenmeyen Hata: {e}")

if __name__ == "__main__":
    main()