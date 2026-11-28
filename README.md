# YMH219-NotepadApp

Notları bilgisayarda kalıcı olarak saklayan basit bir not defteri uygulaması. Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak geliştirilmiştir. Notlar JSON dosyasına serileştirilerek kaydedilir, uygulama açılınca otomatik geri yüklenir.

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms
- System.IO (dosya işlemleri)
- System.Text.Json (serileştirme)
- Ekstra NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu indir veya klonla: `git clone https://github.com/KULLANICI_ADIN/YMH219-NotepadApp.git`
2. `NotepadApp.sln` dosyasını Visual Studio 2026 ile aç.
3. **F5** tuşuna basarak uygulamayı çalıştır.

## Temel Özellikler

- Başlık ve içerikten oluşan not ekleme
- Notları listeleme, düzenleme (güncelleme) ve silme
- Notların `notlar.json` dosyasına otomatik kaydedilmesi ve açılışta geri yüklenmesi
- Seçili notu `.txt` dosyası olarak dışa aktarma
- Her notun oluşturma ve düzenleme tarihinin tutulması
- Dosya bulunamadığında veya bozuk olduğunda hata yönetimi
- Boş başlık, seçilmemiş not ve silme onayı gibi kullanıcı uyarıları

## Ekran Görüntüleri

![Ana ekran](screenshots/ana-ekran.png)

![Not güncelleme](screenshots/not-guncelleme.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Notlar, uygulamanın çalıştığı klasördeki `notlar.json` dosyasına kaydedilir.
- Arama/filtreleme, kategori ve zengin metin biçimlendirme henüz eklenmemiştir.

## Öğrenci Bilgileri

- Ad Soyad: Ülkü Tuanna Kara 
- Öğrenci No: 250541077