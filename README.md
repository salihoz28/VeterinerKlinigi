# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci numarası, adı soyadı** — [Doldurulacak]
- **Ders grubu** — [Doldurulacak]
- **GitHub bağlantısı** — [Doldurulacak]

ASP.NET Core MVC ile geliştirilen tek klinikli uygulama, klinik hizmetlerini, hekimlerin çalışma saatlerini, evcil hayvanların sağlık kayıtlarını ve randevuları yönetmeyi hedefler. İlk sürümde hizmet kataloğu için örnek veriler görüntülenir.

## Çalıştırma

.NET 10 SDK yüklüyken proje klasöründe:

```sh
dotnet run --urls http://localhost:5080
```

Tarayıcıda http://localhost:5080/ adresini açın. Genel muayene, aşı uygulaması ve tırnak bakımı satırlarını kontrol edin. Menü bağlantısı aynı hizmet listesine gitmelidir.

## İlk ekranın ders notlarıyla bağlantısı

| Ders notu | Projedeki karşılığı |
| --- | --- |
| H01, ASP.NET Core’a giriş | `Program.cs` MVC hizmetlerini ekler ve uygulamayı başlatır. |
| H02, MVC ve routing | `GET /` isteği `HizmetlerController.Index` metoduna gider. Action, modeli `View(hizmetler)` ile görünüme verir. |
| H03, Razor ve layout | `Index.cshtml` listeyi `@model` ile alır ve `@foreach` ile satırları oluşturur. Ortak sayfa yapısı `_Layout.cshtml` dosyasındadır. |
| H05, Tag Helper’lar | Menü bağlantısı `asp-controller` ve `asp-action` ile üretilir. |

## Geliştirme sırası

1. SQLite ve EF Core Code First ile veri modelini ve ilk migration’ı oluştur. Hizmet ekleme ve düzenleme formlarında H04, H05 ve H06’daki GET/POST, Tag Helper ve doğrulama örneklerini kullan. Listeleme ve silme ile Hizmet CRUD işlemlerini tamamla.
2. Identity, kayıt ekranı ve Admin, Veteriner, Üye rollerini ekle. Klinik çalışma saatlerini, hekimleri, uzmanlıkları ve müsaitlikleri tanımla. Hayvan ve aşı kayıtlarını kullanıcıya göre sınırla.
3. Randevu servisini yaz. Hizmet süresini müsaitlik ve çakışma kontrolüne kat. Randevuyu Bekliyor durumunda oluştur. Onay, ret ve tamamlanan randevuya muayene notu ekleme akışlarını bağla.
4. LINQ ile filtrelenen REST API’yi DTO’lar ve HTTP durum kodlarıyla sun. Aynı servis katmanını kullanan yetkili MCP ucuna uygun saat, aşı takvimi ve randevu oluşturma araçlarını ekle.
5. Bootstrap 5 ile ekranları tamamla. README’ye ER diyagramını, ekran görüntülerini, örnek REST isteği ve cevabını, MCP istemcisinden araç çağrısı ekran görüntüsünü ekle.

## GitHub ve teslim

İlk commit bu README’yi içermeli. Bireysel projede 10 farklı günde en az 10 commit gerekiyor. İki kişilik projede toplam 20 commit dengeli dağılmalı. Bağlantı parolalarını ve API anahtarlarını depoya ekleme. Teslim tarihini SABİS’ten kontrol et. SABİS’e yüklenen TXT, sırasıyla öğrenci numarası, ad soyad ve herkese açık GitHub depo adresinden oluşmalı.
