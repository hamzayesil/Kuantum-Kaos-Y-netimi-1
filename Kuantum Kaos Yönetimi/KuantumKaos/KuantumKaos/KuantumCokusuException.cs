using System;

namespace KuantumKaos
{
    // Hata sınıfımız
    public class KuantumCokusuException : Exception
    {
        public KuantumCokusuException(string message) : base(message)
        {
        }
    }
}