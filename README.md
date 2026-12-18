# HappyPet · Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci numarası** — B241210034
- **Adı ve soyadı** — Muhammed Salih Özdemir
- **Ders grubu** — 1.A
- **GitHub** — [salihoz28/VeterinerKlinigi](https://github.com/salihoz28/VeterinerKlinigi)
- **Ders** — Web Programlama, 2026–2027 Güz · Bireysel proje

## Projenin amacı

HappyPet tek bir veteriner kliniğinin randevularını, aşı takvimini ve muayene geçmişini yönetir. Hayvan sahibi hayvanını, hizmeti ve tarihi seçer. Uygulama hizmetin tamamına yetecek boş zamanları hekim adıyla birlikte tek bir listede gösterir. Hekim veya yönetici talebi değerlendirir. Hekim muayeneyi tamamladığında hayvan sahibi notu Randevularım ekranında görebilir.

| Rol | Erişebildiği işlemler |
| --- | --- |
| Üye | Birden fazla hayvan ve aşı kaydı yönetme, kendi randevularını görüntüleme, oluşturma, düzenleme, iptal etme ve uygun kayıtları silme, aşı hatırlatmalarını ve sağlık karnesini görüntüleme |
| Veteriner | Kendisine atanmış talepleri onaylama veya reddetme, muayeneyi notla tamamlama ve kendi geçmiş muayenelerini inceleme |
| Admin | Klinik saatleri, hizmetler, hekimler, uzmanlıklar ve müsaitlikleri yönetme, Klinik paneli menüsünden randevu taleplerini değerlendirme ve randevu istatistiklerini inceleme |

![HappyPet üye ana sayfası ve hızlı erişim bağlantıları](docs/ekranlar/ana-sayfa.webp)

## Uygulama ekranları

### Üye işlemleri

**Aşı hatırlatmaları** ana sayfada tarihi geçmiş dozları, bugünkü dozları ve önümüzdeki yedi gün içinde planlananları gösterir. Örnekte Pıttık’ın 20 Aralık 2026 tarihli dozuna iki gün kalmıştır. Üye, “Aşı geçmişi” bağlantısıyla ilgili hayvanın kayıtlarına ulaşabilir.

![20 Aralık 2026 tarihli sonraki doza iki gün kaldığını gösteren ana sayfa uyarısı](docs/ekranlar/asi-hatirlatma.webp)

**Hayvanlarım** ekranında üye, hesabına bağlı hayvanların bilgilerini düzenleyebilir ve aşı geçmişini açabilir. Örnek kayıtta Pamuk, 28 Aralık 2024 doğumlu ve 4,25 kg ağırlığında bir tekir kedidir.

![Pamuk’un Hayvanlarım ekranındaki kaydı](docs/ekranlar/hayvanlar.webp)

**Sağlık karnesi** seçilen hayvanın profilini, aşı geçmişini ve tamamlanan muayenelerini bir araya getirir. Pıttık’ın karnesinde 6 Aralık 2026 tarihli aşı kaydı ile 14 Aralık 2026 tarihli diş kontrolü ve hekimin notu yer alır. Üye, tarayıcının yazdırma ekranından karneyi yazdırabilir veya PDF olarak kaydedebilir.

![Pıttık’ın sağlık karnesinde bir aşı kaydı ve bir tamamlanmış muayene](docs/ekranlar/saglik-karnesi.webp)

**Randevu al** ekranında üye hayvanı, hizmeti ve tarihi seçer. Uygun saatleri sorguladıktan sonra hekimi ve saati tek listeden seçerek talebini gönderir.

![Hayvan, hizmet ve tarih seçim alanları](docs/ekranlar/randevu-al.webp)

**Randevularım** ekranında her satırın işlem seçenekleri randevunun durumuna ve zamanına bağlıdır. Pamuk’un 12 numaralı talebi henüz onay beklediği için düzenlenebilir veya iptal edilebilir. İptal edilen 11 numaralı kayıtta silme seçeneği, tamamlanan 4 numaralı kayıtta ise hekimin notu görünür.

![Üyenin randevu durumları, muayene notları ve işlem seçenekleri](docs/ekranlar/randevular.webp)

### Klinik yönetimi

**Hizmetler.** Yönetici hizmetlerin süresini ve ücretini belirler. Örnekte diş kontrolü 35 dakika ve 500 TL, genel muayene 30 dakika ve 600 TL olarak tanımlanmıştır. Bu süreler uygun saatlerin hesaplanmasında kullanılır.

![Hizmet ekleme, düzenleme ve silme seçenekleri](docs/ekranlar/hizmetler.webp)

**Çalışma saatleri.** Yönetici her gün için ayrı açılış ve kapanış saati belirleyebilir. Görselde pazartesi 10.00–15.00 arası açıktır. Çarşamba ve cuma günleri kapalı olduğu için saat alanları devre dışıdır. Değişiklikler önceden alınmış randevuları korur.

![Kliniğin haftalık çalışma saatleri ve kapalı günleri](docs/ekranlar/saatler.webp)

**Veteriner hekimler.** Yönetici hekimin uzmanlık alanını kaydeder, verebildiği hizmetleri seçer ve müsaitlik aralıklarını tanımlar.

![Hekimlerin uzmanlıkları, hizmet atamaları ve müsaitlik işlemleri](docs/ekranlar/hekimler.webp)

**Randevu onayları.** Yönetici farklı hekimlere atanmış talepleri birlikte inceleyebilir. Görselde 7, 8 ve 9 numaralı kayıtlarla birlikte Pamuk’un Salih Özdemir’e atanmış 12 numaralı diş kontrolü talebi de yer alır.

![Klinik genelinde onay bekleyen dört talep](docs/ekranlar/yonetim-onay.webp)

**Randevu istatistikleri** randevuları Türkiye saatine göre başlangıç tarihleriyle gruplar. 18 Aralık 2026 için randevu yoktur. Aralık ayındaki 12 randevunun 5’i onay bekliyor, 1’i onaylanmış, 2’si tamamlanmış, 3’ü iptal edilmiş ve 1’i reddedilmiştir. Aylık toplam, ayın ilerleyen günlerindeki randevuları da kapsar.

![18 Aralık 2026 tarihli yönetici panelinde günlük ve aylık randevu dağılımı](docs/ekranlar/randevu-istatistikleri.webp)

### Veteriner işlemleri

**Hekime ait talepler.** Veteriner yalnızca kendisine atanmış randevuları onaylayabilir veya reddedebilir. Aşağıdaki listede aynı hekime ait 7, 8 ve 9 numaralı talepler görünür.

![Tek hekime ait üç randevunun onay ve ret seçenekleri](docs/ekranlar/hekim-onay.webp)

**Güncel muayeneler.** Hekim 2 numaralı randevuda hayvanın türünü, ırkını, kilosunu ve randevu bilgilerini birlikte görür. Daha önce bu hayvanı muayene etmediği bilgisi not alanının üstünde gösterilir. Hekim bulgularını kaydederek muayeneyi tamamlar.

![Güncel muayene kartı ve muayene notu alanı](docs/ekranlar/guncel.webp)

**Geçmiş muayeneler.** Tamamlanan kayıtlar hayvana göre gruplanır. Pamuk’un 10 Aralık 2026 tarihli 4 numaralı muayenesinde “Kontrol muayenesi tamamlandı.” notu yer alır. Aynı not üyenin Randevularım ekranında da görünür.

![Pamuk’un geçmiş muayenesi ve kayıtlı hekim notu](docs/ekranlar/gecmis.webp)

## Teknoloji ve mimari

Uygulama C# ve ASP.NET Core MVC ile .NET 10 üzerinde çalışır. PostgreSQL veritabanını Entity Framework Core Code First ve migration ile yönetir. Üyelik ve roller için ASP.NET Core Identity, arayüz için Razor, Bootstrap 5, HTML, CSS, JavaScript ve jQuery kullanılır. MCP sunucusu ModelContextProtocol.AspNetCore paketiyle çalışır.

- [RandevuServisi](VeterinerKlinigi/Services/RandevuServisi.cs) hekim müsaitliğini, klinik saatlerini, hizmet süresini, hayvan sahipliğini ve çakışmaları kontrol eder. MVC, REST API ve MCP uygun saatler için aynı servisi çağırır. MVC ve MCP randevu kaydında da aynı metodu kullanır.
- [AsiTakvimiServisi](VeterinerKlinigi/Services/AsiTakvimiServisi.cs) aşıları üye ve hayvana göre LINQ ile süzer. Yaklaşan dozları Türkiye tarihine göre sıralar.
- Kimlik bilgisi oturumdan okunur. Üyenin görebileceği kayıtlar sahip kimliğiyle, hekimin işlem yapabileceği randevular hekim hesabıyla sınırlandırılır. Form verileri sunucuda yeniden doğrulanır.

## Randevu kuralları

1. Klinik ve hekim saatleri Türkiye saatine göre değerlendirilir. Randevunun başlangıcı ve bitişi veritabanında UTC olarak saklanır.
2. İki çalışma aralığının kesişiminde 15 dakika arayla seçenek üretilir. Örneğin klinik 18.00’de kapanıyorsa 30 dakikalık hizmet 17.30’da başlayabilir. 17.45’te başlayamaz.
3. Aynı hekim veya aynı hayvan için bekleyen ve onaylanan randevular süreleriyle birlikte dikkate alınır. Bir randevunun bittiği anda diğeri başlayabilir. Kaydetme sırasında uygunluk tekrar denetlenir.
4. Yeni talep **Bekliyor** durumunda açılır. Üye yaklaşan bir randevunun tarihini, saatini veya hekimini değiştirince ilk ücret ve süre korunur. Talep yeniden onaya gider. İptal edilmiş veya reddedilmiş, muayene notu bulunmayan kayıtlar ikinci bir onayla silinebilir.
5. Başlama zamanı gelmiş ve onaylanmış randevuyu yalnız ilgili hekim muayene notuyla tamamlayabilir. Randevuya bağlı hayvan, hekim ve hizmetin silinmesi engellenir.

Yönetici, **Klinik paneli → Klinik çalışma saatleri** bölümünden haftanın açık günlerini belirler. **Veteriner hekimler → Müsaitlik** ekranında hekim için seçilen aralığın tamamı o günün klinik saatlerine sığmalıdır. Örneğin 09.00–18.00 arasında açık bir klinikte 08.30–12.00 aralığı kabul edilmez. Klinik saatleri sonradan daraltılırsa sınır dışında kalan eski aralıklar işaretlenir. Yeni randevu seçenekleri güncel çalışma saatlerine göre hesaplanır.

## Veritabanı modeli

Aşağıdaki ER diyagramı uygulama tablolarını ve ilgili Identity ilişkilerini gösterir. Tablolardaki temel alanlar gösterilmiştir.

```mermaid
erDiagram
    AspNetUsers ||--o{ AspNetUserRoles : alir
    AspNetRoles ||--o{ AspNetUserRoles : atar
    AspNetUsers ||--o{ EvcilHayvanlar : sahiplenir
    AspNetUsers ||--o| VeterinerHekimler : hesap
    EvcilHayvanlar ||--o{ AsiKayitlari : izler
    EvcilHayvanlar ||--o{ Randevular : alir
    VeterinerHekimler ||--o{ VeterinerMusaitlikleri : tanimlar
    VeterinerHekimler ||--o{ VeterinerHizmetleri : sunar
    Hizmetler ||--o{ VeterinerHizmetleri : atanir
    Hizmetler ||--o{ Randevular : secilir
    VeterinerHekimler ||--o{ Randevular : yurutur

    AspNetUsers {
        string Id PK
        string Email
    }
    AspNetRoles {
        string Id PK
        string Name
    }
    AspNetUserRoles {
        string UserId PK,FK
        string RoleId PK,FK
    }
    EvcilHayvanlar {
        int Id PK
        string SahipId FK
        string Ad
        string Tur
        string Irk
        date DogumTarihi
        decimal Kilo
    }
    AsiKayitlari {
        int Id PK
        int EvcilHayvanId FK
        string AsiAdi
        date UygulamaTarihi
        date SonrakiDozTarihi
    }
    VeterinerHekimler {
        int Id PK
        string KullaniciId FK,UK
        string AdSoyad
        string UzmanlikAlani
    }
    Hizmetler {
        int Id PK
        string Ad
        int SureDakika
        decimal Ucret
    }
    VeterinerHizmetleri {
        int VeterinerHekimId PK,FK
        int HizmetId PK,FK
    }
    VeterinerMusaitlikleri {
        int Id PK
        int VeterinerHekimId FK
        int Gun
        time BaslangicSaati
        time BitisSaati
    }
    KlinikCalismaSaatleri {
        int Gun PK
        bool Acik
        time Acilis
        time Kapanis
    }
    Randevular {
        int Id PK
        int EvcilHayvanId FK
        int VeterinerHekimId FK
        int HizmetId FK
        timestamp BaslangicUtc
        timestamp BitisUtc
        int SureDakika
        decimal Ucret
        int Durum
        string MuayeneNotu
    }
```

Bir kullanıcı birden fazla hayvana sahip olabilir. Her aşı kaydı bir hayvana bağlıdır. Hekim ve hizmet arasındaki çoktan çoğa ilişkiyi `VeterinerHizmetleri` tablosu kurar. Randevu bir hayvanı, bir hekimi ve bir hizmeti birbirine bağlar. Randevuda ücret ve süre ayrıca saklanır. Böylece hizmet tarifesi değişse bile önceki kayıt korunur.

`KlinikCalismaSaatleri` tablosunda haftanın her günü için bir kayıt vardır. Tek klinik kullanıldığı için bu tablo bağımsızdır. Servis, randevu tarihinin haftadaki gününe göre ilgili satırı bulur. Yönetici bir hekim için aynı gün içinde birden fazla müsaitlik aralığı tanımlayabilir.

## REST API ve test sonuçları

Geliştirme ortamındaki `/ApiTest` sayfası Üye oturumuyla iki GET işlemini çağırır. Sorgular veritabanını değiştirmez. Denetleyiciler, veritabanı nesnelerinin tamamı yerine istemcinin kullanacağı alanları içeren DTO listeleri döndürür.

| İstek | Sonuç |
| --- | --- |
| `GET /api/hayvanlar/{hayvanId}/asi-takvimi` | Üyenin hayvanına ait aşılar. `sadeceYaklasan=true` ile sonraki doz tarihi bugün veya daha sonra olan kayıtlar seçilir. |
| `GET /api/randevular/uygun-saatler` | `hayvanId`, `hizmetId` ve `tarih` için uygun hekim ve saatler. Uygun aralık yoksa sonuç boş listedir. |

### 1. Pamuk’un aşı geçmişi · HTTP 200

```http
GET /api/hayvanlar/2/asi-takvimi?sadeceYaklasan=false HTTP/1.1
Host: localhost:7116
```

```json
[
  {
    "id": 1,
    "asiAdi": "Kısırlık Aşısı",
    "uygulamaTarihi": "2026-12-06",
    "sonrakiDozTarihi": null
  }
]
```

Pamuk için bir kayıt döndü. Sonraki doz tarihi girilmediğinden JSON yanıtındaki değer `null`, tablodaki gösterim ise çizgidir. Yaklaşan doz filtresi açıldığında bu kayıt listelenmez.

![Pamuk için aşı geçmişi ve JSON yanıtı](docs/ekranlar/api-asi.webp)

### 2. Uygun randevu saatleri · HTTP 200

```http
GET /api/randevular/uygun-saatler?hayvanId=2&hizmetId=2&tarih=2026-12-24 HTTP/1.1
Host: localhost:7116
```

24 Aralık 2026 tarihinde **Genel** hizmeti için 22 uygun başlangıç saati bulundu. Aşağıda listenin ilk iki kaydı gösterilmiştir.

```json
[
  {"hekimId": 3, "hekimAdi": "ahmet hakan", "baslangic": "09:00:00", "bitis": "09:30:00"},
  {"hekimId": 3, "hekimAdi": "ahmet hakan", "baslangic": "09:15:00", "bitis": "09:45:00"}
]
```

Bu iki seçenek aynı hekimin 30 dakikalık hizmeti için alternatif başlangıçlardır. İlk aralık kaydedildiğinde 09.15 seçeneği aynı hekimle çakışır.

![Genel hizmeti için 22 uygun saat ve JSON listesinin başlangıcı](docs/ekranlar/api-saatler.webp)

### 3. Geçersiz hayvan numarası · HTTP 400

Test sayfasındaki **Geçersiz istek dene** düğmesi hayvan numarasını sıfır gönderir. Sunucu `GET /api/hayvanlar/0/asi-takvimi?sadeceYaklasan=false` isteğinde numarayı sorgudan önce denetler.

```json
{"mesaj":"Geçerli bir hayvan numarası gir."}
```

![Sıfır numaralı hayvan sorgusunda HTTP 400 yanıtı](docs/ekranlar/api-gecersiz.webp)

### 4. Oturum kapsamında bulunamayan hayvan

`GET /api/hayvanlar/2/asi-takvimi?sadeceYaklasan=false` için ayrı bir denemede aşağıdaki yanıt alındı.

```json
{"mesaj":"Hayvan bulunamadı."}
```

[API denetleyicisi](VeterinerKlinigi/Controllers/AsiTakvimiApiController.cs) bu durumda HTTP 404 döndürür. Servis hem hayvan numarasını hem üye kimliğini kontrol eder. Kayıt yoksa veya başka bir üyeye aitse aynı mesajı verir. Görüntüde yalnızca yanıt gövdesi görüldüğü için bu iki olasılık ayırt edilemez.

![Tarayıcıda hayvan bulunamadı yanıtı](docs/ekranlar/api-bulunamadi.webp)

## MCP sunucusu ve istemci çağrıları

`/mcp` ucu Streamable HTTP üzerinden çalışır ve kimlik doğrulaması gerektirir. Geliştirme ortamındaki `/McpTest` sayfası oturum açmış bir üyeyle bağlantıyı başlatır, `tools/list` ile araçları alır ve `tools/call` ile seçilen aracı çağırır.

| Araç | Parametreler | Görevi |
| --- | --- | --- |
| `asi_takvimini_getir` | `hayvanId`, `sadeceYaklasan` | Üyenin hayvanına ait aşıları okur. |
| `uygun_randevu_saatlerini_getir` | `hayvanId`, `hizmetId`, `tarih` | Seçilebilecek hekim ve saatleri okur. |
| `randevu_olustur` | `hayvanId`, `hekimId`, `hizmetId`, `tarih`, `saat` | Üye rolünü ve uygunluğu kontrol eder. Başarılı işlemde yeni randevuyu Bekliyor durumunda kaydeder. |

### 1. Aşı takvimi

İstemcinin gönderdiği çağrının `params` bölümü aşağıdadır.

```json
{
  "name": "asi_takvimini_getir",
  "arguments": {"hayvanId": 2, "sadeceYaklasan": false}
}
```

Pamuk’un 6 Aralık 2026 tarihli kaydı hem REST hem MCP yanıtında yer alır. MCP sonucunda ayrıca hayvanın adı gösterilir.

![MCP tools/call ile Pamuk’un aşı takvimi](docs/ekranlar/mcp-asi.webp)

### 2. Hekim ve saat seçimi

Pamuk için 21 Aralık 2026 tarihindeki **Diş kontrolü** hizmeti sorgulandığında 18 uygun saat listelendi. İlk seçenek 10.00–10.35 aralığıdır. REST örneğindeki hizmet ve tarih farklı olduğundan iki sorgunun sonuç sayıları da farklıdır.

![Bağlantı, üç araç ve diş kontrolü için 18 uygun saat](docs/ekranlar/mcp-saatler.webp)

### 3. Randevu oluşturma öncesinde üye onayı

Üye 12.45–13.20 aralığını seçtiğinde istemci hayvanı, hizmeti, hekimi ve tarihi yeniden gösterir. **Tamam** seçimi yazma çağrısını başlatır. Başarılı bir kayıt daha sonra yönetici veya ilgili hekim tarafından değerlendirilir. Bu görüntü, veritabanına yazılmadan önceki onay aşamasını gösterir.

![Pamuk için 21 Aralık saat 12.45 randevusunun kayıt onayı](docs/ekranlar/mcp-onay.webp)

### 4. Talebin uygulamadaki karşılığı

MCP istemcisinde seçilen hayvan, hizmet, hekim ve saat bilgileri [üyenin randevu listesinde](docs/ekranlar/randevular.webp) ve [kliniğin onay ekranında](docs/ekranlar/yonetim-onay.webp) **12 numaralı kayıt** ile eşleşir. Pamuk’un 21 Aralık 2026 tarihli diş kontrolü 12.45–13.20 aralığını kapsar. Ücret 500 TL, kayıt durumu **Bekliyor** olarak görünür. Üyenin kayıt işlemine onay vermesinden sonra klinik kararı ayrıca beklenir.

## MCP Inspector ile harici istemci testi



### 1. Aşı takvimi

`asi_takvimini_getir` aracı, `hayvanId = 2` ve yaklaşan aşı filtresi kapalıyken Pamuk için bir kayıt döndürdü. Uygulama tarihi 6 Aralık 2026 olarak görünüyor. Sonraki doz tarihi boş (`null`). Bu sonuç REST API’deki kayıtla eşleşiyor.

![MCP Inspector – Aşı takvimi](docs/ekranlar/inspector-asi.webp)

### 2. Uygun randevu saatleri

`uygun_randevu_saatlerini_getir` ile Pamuk için 21 Aralık 2026 tarihindeki diş kontrolü saatleri sorgulandı. Yanıtta Salih Özdemir için ilk üç seçenek 10.00–10.35, 10.15–10.50 ve 10.30–11.05 olarak listelendi. Her seçenek hizmet kartındaki 35 dakikalık süreyle uyumlu.

![MCP Inspector – Uygun randevu saatleri](docs/ekranlar/inspector-saat.webp)

### 3. Randevu oluşturma formu

`randevu_olustur` formunda hayvan numarası 2, hekim ve hizmet numaraları 1 olarak girildi. Seçilen tarih 21 Aralık 2026, başlangıç saati 12.00 idi. Görsel yalnızca giriş değerlerini gösteriyor. Bu saat için kayıt oluştuğunu doğrulayan bir araç yanıtı görünmüyor.

![MCP Inspector – Randevu oluşturma formu](docs/ekranlar/inspector-randevu.webp)

## Yerel kurulum

1. .NET 10 SDK ve PostgreSQL kurulu olmalıdır. Depo kökündeki `VeterinerKlinigi.slnx` dosyasını açın. Etkin uygulama `VeterinerKlinigi/VeterinerKlinigi.csproj` içindedir.
2. Visual Studio’da bu projenin **Kullanıcı Gizli Dizilerini Yönet** menüsünü açın. `ConnectionStrings:KlinikBaglantisi` anahtarına yerel PostgreSQL bağlantı dizesini kaydedin. Gizli değerleri depoya eklemeyin.
3. Visual Studio Paket Yöneticisi Konsolu’nda varsayılan proje olarak `VeterinerKlinigi` seçin. Veritabanını güncelleyin.

```powershell
Update-Database -Project VeterinerKlinigi -StartupProject VeterinerKlinigi
```

4. HTTPS profiliyle başlatın. İlk kurulumda yönetici olacak hesabı kaydedin. Mevcut hesap için yerel `AdminAyarlari:Eposta` değerini tanımlayın. Uygulamayı yeniden başlatıp hesabı tekrar açın. Hesap henüz kayıtlı değilse bu anahtarı ilk açılışta boş bırakın.
5. Klinik panelinde çalışma saatlerini ve hizmetleri tanımlayın. Kayıtlı bir hesaba veteriner görevi verin. Hekimin hizmetlerini ve müsaitliklerini seçin. Bir Üye hesabında hayvan kaydettikten sonra randevu talebi oluşturun.

Veritabanı hazırlandıktan sonra depo kökünden komut satırıyla da çalıştırılabilir.

```powershell
dotnet build VeterinerKlinigi/VeterinerKlinigi.csproj
dotnet run --project VeterinerKlinigi/VeterinerKlinigi.csproj --launch-profile https
```
