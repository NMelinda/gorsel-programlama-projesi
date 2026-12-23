using System.Configuration;

namespace SiteYonetimiOtomasyonu
{
    // Bağlantı ayarı App.config dosyasından okunur; tüm formlar burayı kullanır.
    internal static class Veritabani
    {
        public static string BaglantiCumlesi
        {
            get { return ConfigurationManager.ConnectionStrings["PalmiyeKonaklari"].ConnectionString; }
        }
    }
}
