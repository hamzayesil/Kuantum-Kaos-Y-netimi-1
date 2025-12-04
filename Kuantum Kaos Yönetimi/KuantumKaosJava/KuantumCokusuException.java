// C#'taki gibi özel hata sınıfımız
public class KuantumCokusuException extends RuntimeException {
    public KuantumCokusuException(String message) {
        super(message);
    }
}