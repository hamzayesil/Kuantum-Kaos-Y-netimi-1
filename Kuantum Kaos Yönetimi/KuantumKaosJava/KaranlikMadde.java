// 'implements' anahtar kelimesine dikkat
public class KaranlikMadde extends KuantumNesnesi implements IKritik {
    
    public KaranlikMadde(String id) {
        super(id, 5);
    }

    @Override
    public void analizEt() {
        setStabilite(getStabilite() - 15);
        System.out.println(getId() + " analiz edildi. DİKKAT: Radyasyon! (Stabilite -15)");
    }

    @Override
    public void acilDurumSogutmasi() {
        setStabilite(getStabilite() + 50);
        System.out.println(getId() + " soğutuldu. (+50)");
    }
}