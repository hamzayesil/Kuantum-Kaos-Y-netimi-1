public class VeriPaketi extends KuantumNesnesi {
    
    public VeriPaketi(String id) {
        super(id, 1); // Parent constructor'ı çağır
    }

    @Override
    public void analizEt() {
        // Java'da 'Stabilite -= 5' diyemeyiz, set ve get kullanmalıyız:
        setStabilite(getStabilite() - 5);
        System.out.println(getId() + " analiz edildi. Güvenli. (Stabilite -5)");
    }
}