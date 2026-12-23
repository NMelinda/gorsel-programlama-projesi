# Görsel Programlama Dersi Projesi

**Konu:** Site Yönetimi Otomasyonu

Çok bloklu bir konut sitesinin daire, aidat, gider, personel ve güvenlik vardiyası kayıtlarını yöneten Windows masaüstü uygulaması. Beykent Üniversitesi Bilgisayar Programcılığı, Görsel Programlama dersi final projesi (Haziran 2025).

**Teknolojiler:** C#, Windows Forms (.NET Framework 4.7.2), ADO.NET, SQL Server

![Raporlama ekranı](ekran-goruntuleri/raporlama.png)

## Özellikler

- Blok ekleme, listeleme ve seçilen bloğun dairelerine geçiş
- Daire ekleme, dairenin aidatlarını görme ve ödeme kaydetme
- Personel ve gider ekleme, ada göre filtreleme
- Güvenlik vardiyası planlama; personel, gün ve vardiyaya göre filtreleme
- Toplam ve blok bazında aidat raporu, ödenmemiş aidat listesi, seçilen yıl için aylık gelir-gider grafiği
- Parametreli SQL sorguları, saklı yordamlar ve fonksiyonlar

## Ekranlar

| Daireler | Aidat |
|---|---|
| ![Daireler](ekran-goruntuleri/daireler.png) | ![Aidat](ekran-goruntuleri/aidat.png) |
| **Güvenlik vardiyası** | **Giderler** |
| ![Güvenlik vardiyası](ekran-goruntuleri/guvenlik-vardiya.png) | ![Giderler](ekran-goruntuleri/giderler.png) |

Ekranlardaki kişiler örnek veridir. Görüntüler Haziran 2025 sürümündendir; blok ekleme ve yıl seçimi sonradan eklendi.

## Kurulum

Gereksinimler: Windows, Visual Studio (.NET masaüstü geliştirme) ve SQL Server Express.

1. `SiteYonetimiOtomasyonu.sql` dosyasını SQL Server Management Studio'da açıp tamamını çalıştırın (F5). `PalmiyeKonaklari` veri tabanı örnek verilerle oluşur.
2. `SiteYonetimiOtomasyonu/SiteYonetimiOtomasyonu.sln` dosyasını Visual Studio'da açıp çalıştırın.
3. SQL Server adresiniz `.\SQLEXPRESS` değilse `App.config` içindeki `Data Source` değerini değiştirin.

## Dosyalar

| Yol | İçerik |
|---|---|
| `SiteYonetimiOtomasyonu/` | C# kaynak kodu |
| `SiteYonetimiOtomasyonu.sql` | Tablolar, fonksiyonlar, yordamlar ve örnek veriler |
| `Site Yönetimi Otomasyonu.docx` | Proje raporu |

Veri tabanı tasarımı için: [Veri Tabanı ve Yönetim Sistemleri projesi](https://github.com/NMelinda/veri-tabani-yonetim-sistemleri-projesi)
