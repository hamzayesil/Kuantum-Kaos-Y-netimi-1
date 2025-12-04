const readline = require('readline');

// Kullanıcıdan veri almak için ayar
const rl = readline.createInterface({
    input: process.stdin,
    output: process.stdout
});

// Soruyu sorup cevabı bekleyen yardımcı fonksiyon (Promise yapısı)
const soruSor = (soru) => {
    return new Promise((resolve) => {
        rl.question(soru, (cevap) => {
            resolve(cevap);
        });
    });
};

// 1. ÖZEL HATA SINIFI
class KuantumCokusuException extends Error {
    constructor(mesaj) {
        super(mesaj);
        this.name = "KuantumCokusuException";
    }
}

// 2. ANA SOYUT SINIF (ABSTRACT CLASS SİMÜLASYONU)
class KuantumNesnesi {
    constructor(id, tehlikeSeviyesi) {
        // Abstract Class kontrolü (Doğrudan bu sınıftan nesne üretilemez)
        if (this.constructor === KuantumNesnesi) {
            throw new Error("KuantumNesnesi soyut bir sınıftır, doğrudan üretilemez!");
        }

        this.id = id;
        this.tehlikeSeviyesi = tehlikeSeviyesi;
        this._stabilite = 100; // Private değişken simülasyonu (_)
    }

    // Getter
    get stabilite() {
        return this._stabilite;
    }

    // Setter (KAPSÜLLEME)
    set stabilite(deger) {
        if (deger > 100) {
            this._stabilite = 100;
        } else if (deger <= 0) {
            this._stabilite = 0;
            // Hata Fırlat
            throw new KuantumCokusuException(`KRİTİK HATA! ${this.id} patladı!`);
        } else {
            this._stabilite = deger;
        }
    }

    // Soyut metod (Alt sınıflar bunu ezmek zorunda)
    analizEt() {
        throw new Error("analizEt() metodu alt sınıfta doldurulmalıdır!");
    }

    durumBilgisi() {
        return `[ID: ${this.id}] - Stabilite: %${this.stabilite.toFixed(2)} - Tehlike: ${this.tehlikeSeviyesi}`;
    }
}

// 3. ALT SINIFLAR
class VeriPaketi extends KuantumNesnesi {
    constructor(id) {
        super(id, 1);
    }

    analizEt() {
        this.stabilite -= 5; // Setter çalışır
        console.log(`${this.id} analiz edildi. Güvenli. (Stabilite -5)`);
    }
}

class KaranlikMadde extends KuantumNesnesi {
    constructor(id) {
        super(id, 5);
    }

    analizEt() {
        this.stabilite -= 15;
        console.log(`${this.id} analiz edildi. DİKKAT: Radyasyon! (Stabilite -15)`);
    }

    // IKritik arayüzü (JavaScript'te interface yoktur, metodu direkt yazarız)
    acilDurumSogutmasi() {
        this.stabilite += 50;
        console.log(`${this.id} soğutuldu. (+50)`);
    }
}

class AntiMadde extends KuantumNesnesi {
    constructor(id) {
        super(id, 10);
    }

    analizEt() {
        this.stabilite -= 25;
        console.log(`${this.id} analiz... EVREN TİTRİYOR! (Stabilite -25)`);
    }

    acilDurumSogutmasi() {
        this.stabilite += 50;
        console.log(`${this.id} için acil soğutma yapıldı. (+50)`);
    }
}

// 4. OYNANIŞ DÖNGÜSÜ (MAIN FUNCTION)
async function main() {
    const envanter = [];
    
    console.log("--- JAVASCRIPT KUANTUM AMBARI ---");

    while (true) {
        console.log("\n1. Yeni Nesne Ekle");
        console.log("2. Listele");
        console.log("3. Analiz Et");
        console.log("4. Soğutma Yap");
        console.log("5. Çıkış");
        
        // Kullanıcı cevabını bekle (await)
        const secim = await soruSor("Seçim: ");

        try {
            switch (secim) {
                case "1":
                    const tip = Math.floor(Math.random() * 3) + 1; // 1-3 arası sayı
                    const yeniId = "R-" + Math.floor(Math.random() * 9000 + 1000);

                    if (tip === 1) {
                        envanter.push(new VeriPaketi(yeniId));
                        console.log("Veri Paketi eklendi.");
                    } else if (tip === 2) {
                        envanter.push(new KaranlikMadde(yeniId));
                        console.log("Karanlık Madde eklendi!");
                    } else {
                        envanter.push(new AntiMadde(yeniId));
                        console.log("ALARM: Anti Madde eklendi!");
                    }
                    break;

                case "2":
                    if (envanter.length === 0) {
                        console.log("Depo boş.");
                    } else {
                        envanter.forEach(nesne => {
                            console.log(nesne.durumBilgisi());
                        });
                    }
                    break;

                case "3":
                    const aId = await soruSor("Analiz ID: ");
                    const analizEdilecek = envanter.find(n => n.id === aId);

                    if (analizEdilecek) {
                        analizEdilecek.analizEt();
                    } else {
                        console.log("Bulunamadı.");
                    }
                    break;

                case "4":
                    const sId = await soruSor("Soğutma ID: ");
                    const sogutulacak = envanter.find(n => n.id === sId);

                    if (sogutulacak) {
                        // Type Checking: Nesnenin 'acilDurumSogutmasi' diye bir fonksiyonu var mı?
                        if (typeof sogutulacak.acilDurumSogutmasi === 'function') {
                            sogutulacak.acilDurumSogutmasi();
                        } else {
                            console.log("HATA: Bu nesne soğutulamaz!");
                        }
                    } else {
                        console.log("Bulunamadı.");
                    }
                    break;

                case "5":
                    console.log("Çıkılıyor...");
                    rl.close();
                    return; // Programdan çık

                default:
                    console.log("Geçersiz işlem.");
            }

        } catch (error) {
            // Hata Yakalama
            if (error.name === "KuantumCokusuException") {
                console.log("\n!!! SİSTEM ÇÖKTÜ !!!");
                console.log("Sebep: " + error.message);
                rl.close();
                return;
            } else {
                console.log("Beklenmeyen Hata: ", error);
            }
        }
    }
}

// Programı başlat
main();