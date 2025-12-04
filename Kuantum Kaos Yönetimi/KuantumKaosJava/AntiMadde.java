public class AntiMadde extends KuantumNesnesi implements IKritik {
    
    public AntiMadde(String id) {
        super(id, 10);
    }

    @Override
    public void analizEt() {
        setStabilite(getStabilite() - 25);
        System.out.println(getId() + " analiz... EVREN TİTRİYOR! (Stabilite -25)");
    }

    @Override
    public void acilDurumSogutmasi() {
        setStabilite(getStabilite() + 50);
        System.out.println(getId() + " için acil soğutma yapıldı. (+50)");
    }
}