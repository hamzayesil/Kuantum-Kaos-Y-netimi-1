public abstract class KuantumNesnesi {
    // Değişkenler (Private - Dışarıya kapalı)
    private String id;
    private int tehlikeSeviyesi;
    private double stabilite;

    // Kurucu Metot (Constructor)
    public KuantumNesnesi(String id, int tehlikeSeviyesi) {
        this.id = id;
        this.tehlikeSeviyesi = tehlikeSeviyesi;
        this.stabilite = 100; // Başlangıç değeri
    }

    // ID'yi okumak için
    public String getId() {
        return id;
    }

    // Tehlikeyi okumak için
    public int getTehlikeSeviyesi() {
        return tehlikeSeviyesi;
    }

    // Stabiliteyi okumak için
    public double getStabilite() {
        return stabilite;
    }

    // KAPSÜLLEME BURADA YAPILIYOR (Setter)
    public void setStabilite(double value) {
        if (value > 100) {
            this.stabilite = 100;
        } else if (value <= 0) {
            this.stabilite = 0;
            // Hatayı fırlatıyoruz!
            throw new KuantumCokusuException("KRİTİK HATA! " + this.id + " patladı!");
        } else {
            this.stabilite = value;
        }
    }

    // Soyut Metot
    public abstract void analizEt();

    // Bilgi Metodu
    public String durumBilgisi() {
        // String.format = C#'taki $"" yapısı
        return String.format("[ID: %s] - Stabilite: %% %.2f - Tehlike: %d", id, stabilite, tehlikeSeviyesi);
    }
}