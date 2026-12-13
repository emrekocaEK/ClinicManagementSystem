# ClinicManagement – Veteriner Kliniği Yönetim Sistemi

**Öğrenci Numarası:** B241210375  
**Ad Soyad:** Emre Koca  
**Ders Grubu:** 1. Öğretim B grubu Ahmet Şanslı 

---

# 1. Proje Hakkında

ClinicManagement, veteriner kliniklerinin günlük operasyonlarını dijital ortamda yönetebilmek amacıyla geliştirilmiş bir Veteriner Kliniği Yönetim Sistemi'dir.

Proje kapsamında klinik, veteriner, hayvan, hizmet, randevu, aşı ve kullanıcı işlemlerinin tek bir sistem üzerinden yürütülmesi hedeflenmiştir.

Sistem, farklı kullanıcı rollerine göre yetkilendirme sağlayarak kullanıcıların yalnızca yetkili oldukları işlemleri gerçekleştirmesine olanak tanır.

Uygulamanın temel amaçları şunlardır:

- Veteriner kliniklerinin ve sundukları hizmetlerin yönetilmesi.
- Veterinerlerin uzmanlık alanlarının, bağlı oldukları kliniklerin ve çalışma saatlerinin yönetilmesi.
- Hayvan sahiplerinin hayvanlarını sisteme kaydedebilmesi.
- Hayvanlara ait tür, ırk ve diğer bilgilerin yönetilmesi.
- Randevu taleplerinin oluşturulması, onaylanması ve reddedilmesi.
- Veterinerlerin muayene notlarını kaydedebilmesi.
- Aşı kayıtlarının ve sonraki aşı tarihlerinin takip edilmesi.
- Klinik hizmetleri ve veterinerler üzerinden gelir bilgilerinin görüntülenmesi.
- REST API aracılığıyla sistem verilerine erişilebilmesi.
- Gemini yapay zekâ modeli ve MCP entegrasyonu ile doğal dil üzerinden klinik işlemlerinin gerçekleştirilebilmesi.

Proje, gerçek bir veteriner kliniğinin ihtiyaçları dikkate alınarak geliştirilmiştir.

# 2. Kullanılan Teknolojiler

Projenin geliştirilmesinde aşağıdaki teknolojiler kullanılmıştır.

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Backend geliştirme dili |
| .NET 10 | Uygulama geliştirme platformu |
| ASP.NET Core MVC | Web uygulaması mimarisi |
| Razor Pages (.cshtml) | Dinamik kullanıcı arayüzleri |
| Entity Framework Core | ORM ve veritabanı işlemleri |
| PostgreSQL | İlişkisel veritabanı |
| EF Core Migrations | Code First veritabanı yönetimi |
| LINQ | Veritabanı sorguları |
| Bootstrap 5 | Responsive arayüz tasarımı |
| JavaScript / jQuery | İstemci tarafı etkileşimler ve doğrulamalar |
| REST API | Uygulama dışından veri erişimi |
| Model Context Protocol (MCP) | Yapay zekâ ile araç entegrasyonu |
| Gemini API | Yapay zekâ tabanlı asistan |
| HTTP Client | Gemini API iletişimi |
| ASP.NET Core Configuration | Uygulama yapılandırmaları ve User Secrets |

# 3. Sistem Mimarisi

Proje, ASP.NET Core MVC mimarisi temel alınarak geliştirilmiştir. İş mantığı, veri erişimi ve kullanıcı arayüzü birbirinden ayrılmıştır.

Uygulama içerisinde aşağıdaki klasör yapısı kullanılmaktadır:

```text
ClinicManagement/
│
├── Context/
│   └── AppDbContext.cs
│
├── Controllers/
│
├── DbConfigurations/
│
├── Definitions/
│
├── DTOs/
│
├── Enums/
│
├── Mappers/
│
├── Mcp/
│   └── Tools/
│
├── Migrations/
│
├── Models/
│
├── Properties/
│
├── Services/
│
├── Utility/
│
├── ViewModels/
│
├── Views/
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── lib/
│
├── appsettings.json
├── Program.cs
└── ClinicManagement.csproj
```

## 3.1. Models

Veritabanındaki tabloları temsil eden entity sınıfları bu klasörde bulunmaktadır.

Her model, sistemdeki gerçek bir varlığı temsil edecek şekilde tasarlanmıştır.

## 3.2. Context

`AppDbContext`, Entity Framework Core üzerinden veritabanı bağlantısını ve entity ilişkilerini yönetmektedir.

Tablolar arasındaki ilişkiler, foreign key tanımlamaları, benzersiz alanlar, silme davranışları ve diğer veritabanı kuralları `OnModelCreating` içerisinde yapılandırılmıştır.

## 3.3. Services

Uygulamanın iş mantığını barındıran katmandır.

Controller, REST API ve MCP araçlarının doğrudan veritabanı işlemleri gerçekleştirmesi yerine gerekli işlemler ilgili Service sınıfları üzerinden yürütülmektedir.

Örnek servisler:

- UserServices
- ClinicServices
- ServiceServices
- VeterinarianServices
- VeterinarianAvailabilityServices
- AnimalServices
- AppointmentServices
- VaccinationRecordServices

Bu yapı sayesinde aynı iş kuralları farklı erişim kanallarında tekrar kullanılabilmektedir.

## 3.4. DTOs

Data Transfer Object sınıfları, uygulamaya dışarıdan gönderilen verilerin kontrollü biçimde taşınmasını sağlar.

Örneğin randevu oluşturma işlemlerinde entity yerine `CreateAppointmentRequestDto` kullanılmaktadır.

## 3.5. ViewModels

ViewModel sınıfları, Razor görünümlerine gerekli verileri taşımak ve kullanıcılardan form verilerini almak amacıyla kullanılmaktadır.

Örneğin veteriner oluşturma ekranında kullanıcı bilgileri, klinik seçimi, uzmanlık alanı ve çalışma saatleri tek bir ViewModel üzerinden yönetilmektedir.

## 3.6. Mappers

DTO, entity ve ViewModel dönüşümlerinin gerçekleştirildiği katmandır.

Bu sayede veri dönüşüm işlemleri Controller sınıflarına yüklenmeden ayrı tutulmuştur.

## 3.7. DbConfigurations

Uygulama başlangıcında gerekli başlangıç verilerinin oluşturulması için kullanılmaktadır.

Başlangıç verileri, uygulama başladıktan sonra dependency injection scope oluşturularak ilgili servisler aracılığıyla eklenmektedir.

## 3.8. Utility

Uygulamanın farklı bölümlerinde ortak kullanılan yardımcı sınıfları içerir.

Örneğin `TimeConverterUtility`, Türkiye yerel saatini UTC zamanına dönüştürmek için kullanılmaktadır.

# 4. Kullanıcı Rolleri ve Yetkilendirme

Sistemde üç temel kullanıcı rolü bulunmaktadır:

| Rol | Yetkiler |
|---|---|
| Admin | Sistem yönetimi, klinikler, hizmetler, veterinerler ve yönetim işlemleri |
| Veterinarian | Kendisine ait randevuları görüntüleme, randevu onaylama veya reddetme ve muayene notu oluşturma |
| Member | Hayvanlarını yönetme, hizmetleri görüntüleme ve randevu talebi oluşturma |

Kullanıcı hesapları `User` modeli üzerinden yönetilir.

Her kullanıcının bir rolü bulunmaktadır. Rol ilişkisi `RoleId` üzerinden kurulmaktadır.

Veteriner oluşturulurken ayrıca bir kullanıcı hesabı da oluşturulur. Veterinerin giriş bilgileri bu kullanıcı hesabı üzerinden yönetilir.

# 5. Veritabanı Tasarımı

Veritabanı PostgreSQL kullanılarak oluşturulmuştur.

Entity Framework Core Code First yaklaşımı benimsenmiş, veritabanı şeması Migrations üzerinden yönetilmiştir.

Veritabanındaki temel tablolar aşağıda açıklanmıştır.

## 5.1. User ve Role

**User:** Sisteme giriş yapan kullanıcıların bilgilerini tutar.

Temel alanlar:

- Id
- Name
- Surname
- Email
- Password
- PhoneNumber
- RoleId
- IsActivate
- CreatedAt

**Role:** Sistemdeki kullanıcı rollerini tutar.

Örnek roller:

- Admin
- Veterinarian
- Member

Bir rol birden fazla kullanıcıya atanabilir.

## 5.2. Clinic

Veteriner kliniklerine ait bilgileri tutar.

Temel alanlar:

- Id
- Name
- Location
- Description
- ContactAddress
- Telephone
- IsActive

Klinikler, veterinerler ve sundukları hizmetlerle ilişkilidir.

## 5.3. Profession

Veterinerlerin uzmanlık alanlarını tutar.

Örneğin farklı veterinerlik uzmanlıkları bu tablo içerisinde saklanabilir.

Bir uzmanlık alanına birden fazla veteriner bağlanabilir.

## 5.4. Veterinarian

Veterinerlere ait mesleki bilgileri tutar.

Temel alanlar:

- Id
- UserId
- FullName
- ProfessionId
- ProfessionName
- LicenseNumber
- ClinicId

Her veteriner bir kullanıcı hesabıyla ilişkilidir. Ayrıca bir kliniğe ve uzmanlık alanına bağlıdır.

## 5.5. VeterinarianAvailability

Veterinerlerin haftalık çalışma saatlerini tutar.

Temel alanlar:

- Id
- VeterinarianId
- DayOfWeek
- StartTime
- EndTime
- IsActive

Çalışma saatleri `TimeOnly` veri tipiyle tutulmaktadır.

Aynı veteriner için aynı gün içerisinde birden fazla çalışma aralığı tanımlanabilmektedir.

Örneğin:

| Gün | Başlangıç | Bitiş |
|---|---|---|
| Pazartesi | 09:00 | 12:00 |
| Pazartesi | 13:00 | 17:00 |
| Salı | 09:00 | 12:00 |
| Salı | 13:00 | 17:00 |

Bu tasarım sayesinde öğle arası veya farklı çalışma aralıkları desteklenmektedir.

## 5.6. Service ve ilişki tabloları

**Service:** Kliniklerde sunulan hizmetlerin bilgilerini tutar.

Temel alanlar:

- Id
- Name
- Price
- Description
- Duration
- IsActive
- UpdatedAt

Hizmetin süresi dakika cinsinden tutulmaktadır.

**ClinicService:** Klinikler ile hizmetler arasındaki çoktan çoğa ilişkiyi sağlar.

**VeterinarianService:** Veterinerler ile sunabildikleri hizmetler arasındaki çoktan çoğa ilişkiyi sağlar.

Bu ilişkiler sayesinde bir klinik birçok hizmet sunabilir ve bir veteriner birden fazla hizmet gerçekleştirebilir.

## 5.7. Species ve Breed

Hayvan türleri ve ırkları ayrı tablolarda tutulmaktadır.

**Species:** Hayvan türlerini tutar.

**Breed:** Hayvan ırklarını tutar ve `SpeciesId` ile ilgili türe bağlanır.

Bir türün birden fazla ırkı bulunabilir.

Breed tablosunda aynı tür içerisinde aynı ırkın tekrar oluşturulmasını engellemek için `Name` ve `SpeciesId` alanları birlikte benzersiz tanımlanmıştır.

## 5.8. Animal

Hayvan sahiplerinin sisteme kaydettiği hayvanları temsil eder.

Temel alanları:

- Id
- Name
- OwnerId
- SpeciesId
- BreedId
- Birth
- Weight

Her hayvan bir kullanıcıya aittir. Tür ve ırk bilgileri ilgili tablolar üzerinden ilişkilendirilir.

## 5.9. Appointment

Randevu bilgilerini tutar.

Temel alanları:

- Id
- AnimalId
- VeterinarianId
- ClinicId
- ServiceId
- StartAt
- EndAt
- CreatedAt
- UpdatedAt
- PriceAtBooking
- State
- RejectReason
- ExaminationNote

Randevu oluşturulduğu anda hizmetin fiyatı `PriceAtBooking` alanına kaydedilir. Böylece hizmetin güncel fiyatı daha sonra değişse bile geçmiş randevunun fiyat bilgisi korunur.

Randevu durumları:

| Durum | Açıklama |
|---|---|
| Pending | Veteriner onayı bekleniyor |
| Confirmed | Veteriner tarafından onaylandı |
| Rejected | Randevu reddedildi |
| Completed | Muayene tamamlandı |

## 5.10. VaccinationRecord

Hayvanlara uygulanan aşıların kayıtlarını tutar.

Aşı uygulama tarihi, sonraki doz tarihi, ilgili hayvan ve veteriner bilgileri ile randevu bağlantısı üzerinden takip yapılmaktadır.

## 5.11. SystemRecord

Sistemdeki kayıt ve sistem işlemlerine ilişkin bilgilerin tutulduğu modeldir.

## 5.12. ER Diyagramı

Aşağıdaki diyagram sistemin temel entity ilişkilerini göstermektedir.

```mermaid
erDiagram
    Role ||--o{ User : has
    User ||--o| Veterinarian : associated
    User ||--o{ Animal : owns

    Clinic ||--o{ Veterinarian : employs
    Profession ||--o{ Veterinarian : specializes

    Clinic ||--o{ ClinicService : offers
    Service ||--o{ ClinicService : included

    Veterinarian ||--o{ VeterinarianService : provides
    Service ||--o{ VeterinarianService : assigned

    Veterinarian ||--o{ VeterinarianAvailability : has

    Species ||--o{ Breed : contains
    Species ||--o{ Animal : classifies
    Breed ||--o{ Animal : classifies

    Animal ||--o{ Appointment : has
    Veterinarian ||--o{ Appointment : attends
    Clinic ||--o{ Appointment : hosts
    Service ||--o{ Appointment : uses

    Appointment ||--o{ VaccinationRecord : associated
    Animal ||--o{ VaccinationRecord : receives
    Veterinarian ||--o{ VaccinationRecord : applies
```

**Not:** Diyagram kavramsal ilişki görünümüdür. Teslimden önce `AppDbContext.OnModelCreating` içerisindeki gerçek foreign key ve delete davranışlarıyla karşılaştırılarak son hâli kontrol edilmelidir.

# 6. Uygulama Özellikleri ve Ekran Görüntüleri

Bu bölümde sistemin kullanıcı arayüzü ve temel işlemleri gösterilmektedir.

Ekran görüntüleri GitHub deposunda `screenshots/` klasörü altında saklanabilir.

Önerilen klasör yapısı:

```text
docs/
└── screenshots/
    ├── login.png
    ├── admin-dashboard.png
    ├── clinic-management.png
    ├── service-management.png
    ├── veterinarian-management.png
    ├── veterinarian-create.png
    ├── animal-management.png
    ├── species-management.png
    ├── breed-management.png
    ├── appointment-management.png
    ├── vaccination-management.png
    ├── revenue-management.png
    └── ai-assistant.png
```

## 6.1. Giriş Ekranı

Kullanıcılar sisteme kendilerine ait hesap bilgileriyle giriş yapmaktadır.

![Giriş Ekranı](screenshots/login.png)

## 6.2. Yönetim Paneli

Yönetim ekranları üzerinden klinik, hizmet, veteriner ve diğer sistem kayıtları yönetilmektedir.

![Yönetim Paneli](screenshots/admin-dashboard.png)

## 6.3. Klinik Yönetimi

Admin tarafından kliniklerin oluşturulması, listelenmesi, güncellenmesi ve uygun koşullarda silinmesi sağlanmaktadır.

![Klinik Yönetimi](screenshots/clinic-management.png)

## 6.4. Hizmet Yönetimi

Kliniklerde sunulan hizmetler, fiyatları ve süreleri yönetilmektedir.

![Hizmet Yönetimi](screenshots/service-management.png)

## 6.5. Veteriner Yönetimi

Veterinerlerin kullanıcı hesaplarıyla birlikte oluşturulması, uzmanlık alanlarının belirlenmesi ve kliniklere atanması sağlanmaktadır.

Veterinerlerin haftalık çalışma saatleri aynı gün içerisinde birden fazla aralık içerebilmektedir.

![Veteriner Yönetimi](screenshots/veterinarian-management.png)

![Veteriner Ekleme](screenshots/veterinarian-create.png)

## 6.6. Hayvan Yönetimi

Kullanıcılar kendilerine ait hayvanları sisteme kaydedebilir ve hayvan bilgilerini yönetebilir.

![Hayvan Yönetimi](screenshots/animal-management.png)

## 6.7. Tür ve Irk Yönetimi

Hayvan türleri ve ırkları birbirleriyle ilişkili şekilde yönetilmektedir.

![Tür Yönetimi](screenshots/species-management.png)

![Irk Yönetimi](screenshots/breed-management.png)

## 6.8. Randevu Yönetimi

Kullanıcılar hayvanları için klinik, hizmet, veteriner ve uygun zaman aralığı seçerek randevu talebi oluşturabilir.

Veterinerler kendilerine ait bekleyen randevu taleplerini onaylayabilir veya reddedebilir.

![Randevu Yönetimi](screenshots/appointment-management.png)

## 6.9. Aşı Yönetimi

Hayvanların aşı kayıtları ve sonraki doz tarihleri takip edilmektedir.

![Aşı Yönetimi](screenshots/vaccination-management.png)

## 6.10. Gelir Yönetimi

Klinik hizmetleri ve veterinerler üzerinden gelir bilgileri görüntülenebilmektedir.

![Gelir Yönetimi](screenshots/revenue-management.png)

# 7. Randevu Yönetim Süreci

Randevu sistemi, veterinerlerin çalışma saatleri ve sunabildikleri hizmetler dikkate alınarak tasarlanmıştır.

## 7.1. Randevu Talebi Oluşturma

Randevu oluşturulurken aşağıdaki kontroller yapılmaktadır:

1. Seçilen hizmetin mevcut ve aktif olması.
2. Hizmet fiyatının ve süresinin geçerli olması.
3. Hayvan kaydının bulunması.
4. Veterinerin ilgili hizmeti sunabiliyor olması.
5. Veterinerin seçilen gün için çalışma saatinin bulunması.
6. Randevu başlangıç ve bitiş saatlerinin hesaplanması.
7. Aynı veterinerin bekleyen veya onaylanmış başka bir randevusuyla çakışma olmaması.

Randevu oluşturulduğunda başlangıç durumu `Pending` olarak kaydedilir.

## 7.2. Uygun Saatlerin Hesaplanması

Veterinerin çalışma saatleri `VeterinarianAvailability` tablosundan alınır.

Hizmetin süresi dikkate alınarak çalışma aralıkları içerisindeki uygun başlangıç saatleri hesaplanır.

Ayrıca mevcut `Pending` ve `Confirmed` durumundaki randevular kontrol edilerek çakışan saatler listeden çıkarılır.

Örneğin çalışma aralığı 09:00-12:00 ve hizmet süresi 30 dakika ise uygun başlangıç saatleri hizmetin tamamının çalışma aralığına sığması şartıyla hesaplanır.

## 7.3. Randevuyu Onaylama ve Reddetme

Veteriner yalnızca kendisine ait randevu taleplerini yönetebilir.

- `Pending` durumundaki randevu onaylandığında `Confirmed` olur.
- Reddedilen randevuların gerekçesi `RejectReason` alanında tutulur.
- Geçmiş tarihli randevular yeni bir onay için kabul edilmez. Bugünün saati geçmiş olsa bile veterinerin onay vermesine izin verilebilir.
- Geçmiş saatli ve onay bekleyen talepler, uygun iş kuralı kapsamında reddedilebilir.

## 7.4. Muayene İşlemi

Randevu onaylandıktan sonra veteriner muayene notunu ekleyebilir.

Muayene tamamlandığında randevunun durumu `Completed` olarak güncellenir.

Muayene işlemi başlamamış, gelecekteki bir randevuda tamamlanamaz.

# 8. REST API

Uygulamada MVC arayüzünün yanında REST API aracılığıyla da verilere erişim sağlanmaktadır.

API işlemleri Service katmanındaki iş mantığını tekrar kullanacak şekilde tasarlanmıştır.

API geliştirilirken:

- Entity yerine DTO kullanılması,
- LINQ ile veritabanı sorgularının gerçekleştirilmesi,
- CRUD işlemlerinin desteklenmesi,
- Uygun HTTP durum kodlarının kullanılması,
- Gelen verilerin doğrulanması

esas alınmıştır.

## 8.1. MCP Server Endpoint Listesi

MCP sunucusu, Streamable HTTP transport kullanarak tek bir endpoint üzerinden hizmet vermektedir.

| HTTP Method | Endpoint | Açıklama |
|---|---|---|
| POST | `/mcp` | MCP sunucusuna araç çağrısı gönderme |
| GET | `/mcp` | Streamable HTTP üzerinden sunucu iletişimi |
| DELETE | `/mcp` | MCP oturumunu sonlandırma |

## 8.1.1 MCP Tool Listesi

| Tool Name | İşlem Türü | Açıklama |
|---|---|---|
| `klinik_hizmetleri` | Read | Kayıtlı klinikleri ve sundukları aktif hizmetleri listeler. |
| `uygun_saatler` | Read | Seçilen klinik ve hizmet için uygun veterinerleri ve randevu saatlerini getirir. |
| `randevu_olustur` | Write | Uygun bir veterinere randevu talebi oluşturur. |
| `veteriner_ile_randevu_olustur` | Write | Belirtilen veterinere randevu talebi oluşturur. |

**MCP Server Address:** `https://localhost:7216/mcp`

## 8.2. Örnek API İsteği

Randevu oluşturma işlemi için kullanılan DTO yapısı aşağıdaki alanları içermektedir:

- AnimalId
- ClinicId
- VeterinarianId
- ServiceId
- StartAt

Örnek JSON:

```json
{
  "animalId": 1,
  "clinicId": 1,
  "veterinarianId": 1,
  "serviceId": 2,
  "startAt": "2026-12-15T10:00:00"
}
```

Örnek istek:

```http
POST [GERÇEK RANDEVU API ENDPOINT]
Content-Type: application/json
```

```json
{
  "animalId": 1,
  "clinicId": 1,
  "veterinarianId": 1,
  "serviceId": 2,
  "startAt": "2026-12-15T10:00:00"
}
```

**Önemli:** Bu örnek DTO alanlarını göstermek amacıyla hazırlanmıştır. Endpoint adresi, tarih formatı ve başarılı işlemde dönen HTTP durum kodu mevcut API Controller uygulamasına göre doğrulanmalıdır.

## 8.3. API Yanıtı

Gerçek API çağrısından alınan başarılı yanıt aşağıdaki alana eklenmelidir.

**HTTP Status Code:** `[GERÇEK STATUS CODE]`

```json
[{"id":16,"animalName":"Fox","veterinarianName":"Elif Çelik","serviceName":"Genel Muayene","startAt":"2026-12-17T06:00:00Z","endAt":"2026-12-17T06:30:00Z","priceAtBooking":750,"state":"Pending"}]
```

## 8.4. API Ekran Görüntüsü

API çağrısının Postman, Swagger veya kullanılan diğer istemci üzerinden alınmış ekran görüntüsü:

![REST API Testi](screenshots/rest-api-test.png)

# 9. Yapay Zekâ Entegrasyonu ve MCP

Projede doğal dil üzerinden klinik işlemlerinin gerçekleştirilebilmesi amacıyla Gemini API ve Model Context Protocol (MCP) entegrasyonu geliştirilmiştir.

Bu entegrasyon sayesinde kullanıcılar sistemle doğrudan teknik parametreler kullanmak yerine günlük konuşma diliyle iletişim kurabilmektedir.

Örneğin:

"Max için Mavi Pati Veteriner Kliniği'nden 15 Aralık tarihinde Diş Muayenesi randevusu oluştur."

Asistan, gerekli bilgileri kullanıcıdan alır, mevcut klinik ve hizmetleri sorgular, uygun veterineri ve saatleri belirler ve randevu talebini oluşturur.

## 9.1. Gemini Entegrasyonu

Gemini API, uygulamanın yapay zekâ asistanı olarak kullanılmaktadır.

`GeminiAssistantServices`, aşağıdaki işlemleri gerçekleştirmektedir:

- Gemini API ile HTTP üzerinden iletişim kurma.
- Konuşma geçmişini Gemini formatına dönüştürme.
- MCP sunucusundaki mevcut araçları keşfetme.
- Araç şemalarını Gemini Function Declaration formatına aktarma.
- Gemini tarafından seçilen fonksiyonları MCP üzerinden çalıştırma.
- MCP sonuçlarını tekrar Gemini modeline iletme.
- Sonuçları kullanıcıya doğal dilde sunma.

Modelin araç seçimini gerçekleştirebilmesi için Function Calling mekanizması kullanılmaktadır.

## 9.2. Model Context Protocol

MCP, yapay zekâ modelinin uygulamadaki servis ve işlevlere standart bir araç arayüzü üzerinden erişmesini sağlamaktadır.

Projedeki MCP sunucusu, Streamable HTTP transport üzerinden çalışmaktadır.

MCP araçları keşfedilerek Gemini'ye tanıtılmaktadır.

Böylece Gemini, kullanıcının isteğine uygun aracı seçerek ilgili işlemi gerçekleştirebilir.

## 9.3. Geliştirilen MCP Araçları

### 1. klinik_hizmetleri

Kayıtlı klinikleri ve kliniklere bağlı aktif hizmetleri listeler.

Kullanıcı belirli bir klinikte hangi hizmetlerin sunulduğunu sorduğunda kullanılır.

### 2. uygun_saatler

Belirli bir klinik, hizmet ve tarih için uygun veterinerleri ve randevu saatlerini sorgular.

Veterinerlerin hizmet ilişkileri, haftalık çalışma saatleri ve mevcut randevuları dikkate alınır.

### 3. randevu_olustur

Hayvan, klinik, hizmet ve tarih bilgilerini kullanarak uygun bir veterinerin ilk uygun saatinde randevu talebi oluşturur.

Belirli bir veteriner seçimi yapılmamışsa uygun veteriner sistem tarafından belirlenir.

### 4. veteriner_ile_randevu_olustur

Kullanıcının belirli bir veterineri tercih ettiği durumlarda kullanılır.

Seçilen veterinerin belirtilen hizmeti sunup sunmadığı ve ilgili tarihte uygunluğu kontrol edilir.

## 9.4. MCP Güvenlik ve Yetkilendirme

MCP araçları çalıştırılırken oturum açmış kullanıcının kimliği ve yetkileri dikkate alınır.

Özellikle hayvan üzerinden randevu oluşturma işleminde kullanıcının sahip olduğu hayvan kayıtları kontrol edilir.

Gemini ve MCP arasındaki iletişimde kullanıcı Cookie bilgisi yalnızca aynı origin üzerindeki MCP endpoint'ine aktarılır.

MCP araçları doğrudan veritabanı işlemleri yapmak yerine ilgili Service sınıflarını kullanır.

Bu sayede MVC, REST API ve MCP tarafındaki iş kuralları ortak servis katmanı üzerinden yönetilebilir.

## 9.5. MCP Kullanım Örneği

Örnek kullanıcı konuşması:

**Kullanıcı:**

Max için bir randevu oluşturur musun? Uygun şekilde ayın 15'inde Mavi Pati Kliniği'nden.

**Asistan:**

Hangi hizmet için randevu oluşturmak istediğini sorar ve kliniğin sunduğu hizmetleri listeler.

**Kullanıcı:**

Diş muayenesi.

**Asistan:**

Uygun veteriner ve saat bilgilerini sorgulayarak randevu talebi oluşturur.

Örnek başarılı sonuç:

> Max için 15 Aralık 2026 tarihinde saat 10:00'da Mavi Pati Veteriner Kliniği'nde Mehmet Kaya ile Diş Muayenesi randevu talebiniz oluşturulmuştur. Randevunuz veteriner onayı beklemektedir.

Bu işlem gerçekleştirildiğinde Appointment tablosuna `Pending` durumunda yeni bir kayıt eklenmektedir.

## 9.6. MCP Ekran Görüntüleri

MCP entegrasyonunun çalıştığını göstermek amacıyla aşağıdaki ekran görüntüleri eklenmelidir:

**MCP araçlarının listelenmesi:**

![MCP Araç Listesi](screenshots/mcp-tools-list.png)

**Klinik ve hizmet sorgulama:**

![MCP Klinik ve Hizmet Sorgusu](screenshots/mcp-clinic-services.png)

**Uygun saatlerin sorgulanması:**

![MCP Uygun Saatler](screenshots/mcp-available-slots.png)

**Randevu oluşturma:**

![MCP Randevu Oluşturma](screenshots/mcp-appointment-create.png)

# 10. Güvenlik ve Yapılandırma

Uygulamanın veritabanı bağlantı bilgileri ve Gemini API anahtarı gibi hassas yapılandırma değerleri ASP.NET Core User Secrets kullanılarak saklanmaktadır.

Bu değerler GitHub deposuna eklenmemektedir.

Örnek yapılandırma anahtarları:

```text
ConnectionStrings:DefaultConnection
Gemini:ApiKey
Gemini:Model
Mcp:Endpoint
```

Projeyi farklı bir bilgisayarda çalıştırmak için ilgili User Secrets değerlerinin yeniden tanımlanması gerekmektedir.

Örnek:

```bash
dotnet user-secrets init

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_CONNECTION_STRING"

dotnet user-secrets set "Gemini:ApiKey" "YOUR_GEMINI_API_KEY"
```

Gerçek API anahtarları ve veritabanı parolaları kaynak kod içerisinde tutulmamalıdır.

# 11. Projenin Kurulumu ve Çalıştırılması

Projeyi yerel bilgisayarda çalıştırmak için aşağıdaki adımlar uygulanabilir.

### Gereksinimler

- .NET 10 SDK
- PostgreSQL
- Git
- Gerekli NuGet paketleri
- Gemini API anahtarı (yapay zekâ entegrasyonu için)

### 1. Projeyi klonlama

```bash
git clone [GITHUB_REPOSITORY_URL]
```

### 2. Proje dizinine geçme

```bash
cd ClinicManagement
```

### 3. Paketleri yükleme

```bash
dotnet restore
```

### 4. User Secrets yapılandırması

```bash
dotnet user-secrets init

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_CONNECTION_STRING"

dotnet user-secrets set "Gemini:ApiKey" "YOUR_GEMINI_API_KEY"
```

### 5. Veritabanını oluşturma ve güncelleme

```bash
dotnet ef database update
```

### 6. Uygulamayı çalıştırma

```bash
dotnet run
```

Uygulama, yapılandırılmış yerel adres üzerinden kullanılabilir.

# 12. Sonuç ve Değerlendirme

ClinicManagement projesi kapsamında veteriner kliniklerinin temel yönetim ihtiyaçlarını karşılamaya yönelik bir web uygulaması geliştirilmiştir.

Projede yalnızca temel CRUD işlemleri değil, gerçek bir klinik yönetim sürecinde karşılaşılabilecek iş kuralları da ele alınmıştır.

Özellikle randevu yönetiminde veterinerlerin hizmet ilişkileri, çalışma saatleri, hizmet süreleri ve mevcut randevular birlikte değerlendirilmiştir.

DTO, ViewModel, Mapper ve Service katmanlarının ayrılmasıyla uygulamanın farklı bölümleri arasında daha düzenli ve sürdürülebilir bir yapı oluşturulmuştur.

REST API ile uygulamanın farklı istemciler tarafından kullanılabilmesi sağlanmış, Gemini ve MCP entegrasyonu sayesinde doğal dil üzerinden klinik işlemlerinin gerçekleştirilebildiği bir asistan geliştirilmiştir.

Bu proje ile ASP.NET Core MVC, Entity Framework Core, PostgreSQL, REST API, katmanlı yazılım mimarisi, yapay zekâ entegrasyonu ve Model Context Protocol konularında uygulamalı deneyim kazanılmıştır.

---

**Proje:** ClinicManagement – Veteriner Kliniği Yönetim Sistemi  
**Geliştirme Platformu:** .NET 10 / ASP.NET Core MVC  
**Veritabanı:** PostgreSQL  
**Yapay Zekâ:** Gemini API  
**Araç Entegrasyonu:** Model Context Protocol (MCP)