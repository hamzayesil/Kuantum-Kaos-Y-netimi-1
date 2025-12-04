import java.util.ArrayList;
import java.util.Random;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        
        ArrayList<KuantumNesnesi> envanter = new ArrayList<>();
        Scanner scanner = new Scanner(System.in);
        Random rnd = new Random();

        System.out.println("--- JAVA KUANTUM AMBARI ---");

        while (true) {
            System.out.println("\n1. Yeni Nesne Ekle");
            System.out.println("2. Listele");
            System.out.println("3. Analiz Et");
            System.out.println("4. Soğutma Yap");
            System.out.println("5. Çıkış");
            System.out.print("Seçim: ");

            String secim = scanner.nextLine();

            try {
                // UYARI 1 ve 2 ÇÖZÜMÜ: Modern Switch (Ok İşareti ->) kullanımı
                switch (secim) {
                    case "1" -> {
                        int tip = rnd.nextInt(3) + 1;
                        String yeniId = "R-" + rnd.nextInt(9999);

                        if (tip == 1) {
                            envanter.add(new VeriPaketi(yeniId));
                            System.out.println("Veri Paketi eklendi.");
                        } else if (tip == 2) {
                            envanter.add(new KaranlikMadde(yeniId));
                            System.out.println("Karanlık Madde eklendi!");
                        } else {
                            envanter.add(new AntiMadde(yeniId));
                            System.out.println("ALARM: Anti Madde eklendi!");
                        }
                    }
                    case "2" -> {
                        if (envanter.isEmpty()) {
                            System.out.println("Depo boş.");
                        } else {
                            for (KuantumNesnesi n : envanter) {
                                System.out.println(n.durumBilgisi());
                            }
                        }
                    }
                    case "3" -> {
                        System.out.print("Analiz ID: ");
                        String aId = scanner.nextLine();
                        
                        KuantumNesnesi bulunan = null;
                        for (KuantumNesnesi n : envanter) {
                            if (n.getId().equals(aId)) {
                                bulunan = n;
                                break;
                            }
                        }

                        if (bulunan != null) bulunan.analizEt();
                        else System.out.println("Bulunamadı.");
                    }
                    case "4" -> {
                        System.out.print("Soğutma ID: ");
                        String sId = scanner.nextLine();

                        KuantumNesnesi sogutulacak = null;
                        for (KuantumNesnesi n : envanter) {
                            if (n.getId().equals(sId)) {
                                sogutulacak = n;
                                break;
                            }
                        }

                        if (sogutulacak != null) {
                            // UYARI 3 ÇÖZÜMÜ: Pattern Matching (Otomatik dönüştürme)
                            // "Eğer sogutulacak bir IKritik ise, ona 'kritikNesne' ismini ver ve içeri gir"
                            if (sogutulacak instanceof IKritik kritikNesne) {
                                kritikNesne.acilDurumSogutmasi();
                            } else {
                                System.out.println("HATA: Bu nesne soğutulamaz!");
                            }
                        } else {
                            System.out.println("Bulunamadı.");
                        }
                    }
                    case "5" -> {
                        System.out.println("Çıkılıyor...");
                        scanner.close();
                        return;
                    }
                    default -> System.out.println("Geçersiz.");
                }

            } catch (KuantumCokusuException ex) {
                System.out.println("\n!!! SİSTEM ÇÖKTÜ !!!");
                System.out.println("Sebep: " + ex.getMessage());
                return;
            } catch (Exception e) {
                System.out.println("Hata: " + e.getMessage());
            }
        }
    }
}