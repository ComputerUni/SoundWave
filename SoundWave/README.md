# 🎵 SoundWave - Müzik Streaming Platformu

SoundWave, modern web teknolojileri kullanılarak geliştirilen, kapsamlı özelliklere sahip bir müzik streaming uygulamasıdır. Spotify benzeri bir arayüz sunarak kullanıcıların müzik keşfetmesine, çalma listeleri oluşturmasına ve farklı abonelik seviyelerine uygun hizmetler almasına olanak tanır.

---

## 📋 İçindekiler

1. [Sistem Mimarisi](#sistem-mimarisi)
2. [Teknoloji Yığını](#teknoloji-yığını)
3. [Veritabanı Tasarımı](#veritabanı-tasarımı)
4. [Temel Özellikler](#temel-özellikler)
5. [Kullanıcı Rolleri ve Yetkilendirme](#kullanıcı-rolleri-ve-yetkilendirme)
6. [Abonelik Seviyeleri](#abonelik-seviyeleri)
7. [Ekran Görüntüleri](#ekran-görüntüleri)

---

## 🏗️ Sistem Mimarisi

SoundWave, **katmanlı mimari (Layered Architecture)** prensiplerine göre tasarlanmış bir ASP.NET Core MVC uygulamasıdır:

```
┌─────────────────────────────────────┐
│   SoundWave.WebUI (Presentation)    │
│  Razor Pages, Controllers, Views    │
└─────────────────────────────────────┘
			  ↓
┌─────────────────────────────────────┐
│   SoundWave.Business (Logic)        │
│  Servisler, İş Kuralları            │
└─────────────────────────────────────┘
			  ↓
┌─────────────────────────────────────┐
│   SoundWave.DataAccess (Data Layer) │
│  Repository Pattern                 │
└─────────────────────────────────────┘
			  ↓
┌─────────────────────────────────────┐
│   SoundWave.Entity (Domain Model)   │
│  Entity Sınıfları, Enumerasyonlar   │
└─────────────────────────────────────┘
			  ↓
┌─────────────────────────────────────┐
│   SoundWave.DTO (Data Transfer)     │
│  Veri Transfer Nesneleri             │
└─────────────────────────────────────┘
			  ↓
┌─────────────────────────────────────┐
│   SQL Server Veritabanı             │
│  Müzik, Sanatçı, Playlist Verileri  │
└─────────────────────────────────────┘
```

### Katmanlar Hakkında:
- **Presentation (WebUI)**: Razor Pages ve MVC Controllers ile HTTP isteklerini işler
- **Business Logic**: İş kurallarını, validasyonları ve müzik işlemlerini yönetir
- **Data Access**: Veritabanı işlemleri için Generic Repository Pattern kullanır
- **Entity & DTO**: Domain modellerini ve veri taşıyıcı nesnelerini tanımlar
- **Database**: SQL Server ile persistent veri depolaması

---

## 💾 Teknoloji Yığını

### Backend:
- **Çerçeve**: ASP.NET Core (Razor Pages & MVC)
- **.NET Versiyonu**: .NET 10
- **Veri Tabanı**: SQL Server
- **ORM**: Entity Framework Core
- **Kimlik Doğrulama**: ASP.NET Core Identity + JWT Token
- **Validasyon**: FluentValidation / Data Annotations

### Frontend:
- **HTML5 / CSS3**: Sayfa yapısı ve özel animasyonlar
- **Tailwind CSS**: Modern ve responsive arayüz tasarımı
- **Vanilla JavaScript (ES6+)**: İnteraktif müzik oynatıcı, canlı kart önizlemeleri, DOM manipülasyonu ve Fetch API işlemleri
- **Font Awesome**: İkon seti

### Geliştirme Araçları:
- Visual Studio 2026
- Git & GitHub
- NuGet Package Manager

---

## 🗄️ Veritabanı Tasarımı

SoundWave, aşağıdaki 8 ana entity ile çalışır:

### 1. **AppUser** - Kullanıcılar
```
- UserId (PK)
- UserName
- Email
- PasswordHash
- SubscriptionLevel (Free, Standard, Premium, Diamond)
- ProfilePicture
- IsActive
- IsDeleted (Soft Delete)
- CreatedAt (Audit Trail)
```
- Kimlik doğrulama ve abonelik yönetimi için temel tablo

### 2. **AppRole** - Kullanıcı Rolleri
```
- RoleId (PK)
- RoleName (User, Admin, Moderator)
```
- Rol tabanlı erişim kontrolü (RBAC) için kullanılır

### 3. **Artist** - Sanatçılar
```
- ArtistId (PK)
- Name
- Biography / Bio
- ImageUri (Profil Resmi URL'i)
- IsDeleted (Soft Delete)
- CreatedAt
```
- Müzisyenleri ve sanatçıları temsil eder
- Çok sayıda albüm ve şarkı ile ilişkili

### 4. **Album** - Albümler
```
- AlbumId (PK)
- Title
- CoverImageUri
- ReleaseYear
- ArtistId (FK)
- IsDeleted (Soft Delete)
- CreatedAt
```
- Sanatçılara ait albümleri temsil eder
- Her albüm bir sanatçıya aittir (Many-to-One)

### 5. **Song** - Şarkılar
```
- SongId (PK)
- Title
- Duration (Saniye cinsinden)
- AudioUri (Ses dosyası URL'i)
- PlayCount (Oynatılma sayısı)
- SubscriptionLevel (Hangi abonelik seviyesinin görebileceği)
- AlbumId (FK)
- IsDeleted (Soft Delete)
- CreatedAt
```
- Müzik parçalarını temsil eder
- Abonelik seviyelerine göre erişim kontrolü sağlar
- Oynatılma sayısı istatistiği tutar

### 6. **Playlist** - Çalma Listeleri
```
- PlaylistId (PK)
- Name
- Description
- CoverImageUri
- AppUserId (FK)
- IsDeleted (Soft Delete)
- CreatedAt
```
- Kullanıcılar tarafından oluşturulan çalma listeleri
- Her kullanıcı birden fazla çalma listesi oluşturabilir

### 7. **PlaylistSong** - Çalma Listesi-Şarkı İlişkisi (Junction Table)
```
- PlaylistSongId (PK)
- PlaylistId (FK)
- SongId (FK)
- IsDeleted (Soft Delete)
- CreatedAt
```
- Many-to-Many ilişkiyi gerçekleştirir
- Çalma listesindeki şarkıların yönetimi

### 8. **AppRole_AppUser** - Rol-Kullanıcı İlişkisi (Junction Table)
```
- UserId (FK)
- RoleId (FK)
```
- Kullanıcılara rolleri atamak için

### Veritabanı İlişkileri:
```
┌──────────┐         ┌─────────┐
│ AppUser  │◀─────1──►Playlist │
└──────────┘  1    N └─────────┘
	 │                    │
	 │           N    ┌───────────────┐
	 │─────────────────│PlaylistSong   │
	 │        1    N   └───────────────┘
	 │                     │
	 │               N     │
  ┌──────────┐        │    │
  │AppRole   │        └──────────┐
  └──────────┘                   │
						   ┌─────────┐
					┌──────│  Song   │
					│      └─────────┘
					│            │
				   1│      N     │
			  ┌──────────┐       │
			  │ Album    │◀──────┘
			  └──────────┘
					│
				   1│
			  ┌──────────┐
			  │  Artist  │
			  └──────────┘
```

### Soft Delete Mekanizması:
Tüm tablolarda `IsDeleted` alanı bulunur:
- Veri fiziksel olarak silinmez
- Sadece `IsDeleted = true` işaretlenir
- Veri geri kurtarılabilir
- Audit trail için önemlidir

---

## ✨ Temel Özellikler

### 1. **Kimlik Doğrulama ve Yetkilendirme**
- 🔐 Kayıt ve Giriş sistemi
- 🔑 JWT Token tabanlı kimlik doğrulama
- 👥 Role-Based Access Control (RBAC)
  - **User**: Normal kullanıcılar
  - **Admin**: Yönetim paneli erişimi
- 🔒 Hesap kilitlenmesi mekanizması
- ✅ Email doğrulama

### 2. **Müzik Keşfi ve Arama**
- 🎵 Şarkı, sanatçı ve albüm kataloğu
- 🔍 Gelişmiş arama ve filtreleme
- 📊 Popüler müzikleri görüntüleme (PlayCount'a göre)
- 🎨 Sanatçı profil sayfaları
- 💿 Albüm detay sayfaları
- 📝 Sanatçı biyografisi ve resmi

### 3. **Çalma Listeleri**
- ➕ Kullanıcı tarafından özel çalma listeleri oluşturma
- 🎶 Şarkıları çalma listelerine ekleme/çıkarma
- 📋 Çalma listesi yönetimi (düzenleme, silme)
- 🖼️ Özel kapak resmi ayarlama
- 💬 Çalma listesi açıklaması ekleme

### 4. **Müzik Oynatıcı**
- ▶️ HTML5 audio oynatıcı
- ⏭️ İleri/Geri sarma
- 🔊 Ses seviyesi kontrolü
- 🔁 Tekrar çalma seçenekleri
- 📊 Gerçek zamanlı ilerleme göstergesi
- 🎵 Şarkı toplam ve anlık süre gösterimi

### 5. **Abonelik Yönetimi**
- 💎 Dört katmanlı abonelik modeli (Free, Standard, Premium, Diamond)
- 🎯 Abonelik seviyesine göre müzik erişimi
- 👤 Kullanıcıların abonelik seviyesine göre erişim kontrolü

### 6. **Admin Paneli**
- 👨‍💼 Dashboard ve analitikler
- 🎤 Sanatçı yönetimi (CRUD Operasyonları)
- 💿 Albüm yönetimi (CRUD Operasyonları)
- 🎵 Şarkı yönetimi (CRUD Operasyonları)
- 👥 Kullanıcı yönetimi ve abonelik ataması
- 📤 Ses dosyası yükleme
- 🖼️ Kapak resmi yönetimi

---

## 👥 Kullanıcı Rolleri ve Yetkilendirme

Projede iki ana kullanıcı rolü bulunmaktadır:

### **1. Regular User (Standart Kullanıcı)**
- ✅ Müzik dinleme (abonelik seviyesine göre)
- ✅ Sanatçı ve albüm bilgisi görüntüleme
- ✅ Çalma listesi oluşturma ve yönetme
- ✅ Kişisel profil yönetimi
- ✅ Arama ve filtreleme
- ❌ Admin paneli erişimi

### **2. Admin (Yönetici)**
- ✅ Tüm regular user özellikleri
- ✅ Dashboard ve analitikler
- ✅ Sanatçı, albüm ve şarkı yönetimi (CRUD)
- ✅ Kullanıcı yönetimi
- ✅ Abonelik ataması
- ✅ İçerik silme ve recovery
- ✅ Sistem ayarları

---

## 💳 Abonelik Seviyeleri

SoundWave, dört farklı abonelik seviyesi sunarak farklı kullanıcı segmentlerine hizmet eder:

### Abonelik Seviyeleri ve İçerik Erişimi:

| Abonelik Seviyesi | Erişim Durumu |
|------|------|
| **Free** | Temel müzik içeriğine erişim |
| **Standard** | Standart kaliteli müziklere ve bazı premium içeriğe erişim |
| **Premium** | Tüm müzik kütüphanesine ve eksklusif içeriğe tam erişim |
| **Diamond** | Tüm premium özellikler + gelişmiş imkanlar |

### İçerik Erişim Kuralları:
- **Free Kullanıcılar**: Sınırlı müzik kataloğuna erişim
- **Standard Kullanıcılar**: Daha geniş müzik aralığına erişim
- **Premium Kullanıcılar**: Maksimum premium özelliklere erişim
- **Diamond Kullanıcılar**: Tüm müziklere sınırsız erişim

---

## 📸 Ekran Görüntüleri

Uygulamanın çeşitli sayfalarını ve işlevlerini gösteren ekran görüntüleri şunlardır:

![Ekran görüntüsü 2026-12-01 115333](screenshots/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-01%20115333.png)
![Ekran görüntüsü 2026-12-01 115509](screenshots/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-01%20115509.png)
![Ekran görüntüsü 2026-12-01 115623](screenshots/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-01%20115623.png)
![Ekran görüntüsü 2026-12-01 115710](screenshots/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-01%20115710.png)
![Ekran görüntüsü 2026-12-01 115802](screenshots/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-01%20115802.png)
![Ekran görüntüsü 2026-12-01 120006](screenshots/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-01%20120006.png)
![Ekran görüntüsü 2026-12-01 162001](screenshots/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-01%20162001.png)
![Ekran görüntüsü 2026-12-01 162045](screenshots/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-01%20162045.png)
![Ekran görüntüsü 2026-12-01 162104](screenshots/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-01%20162104.png)
![Ekran görüntüsü 2026-12-01 162152](screenshots/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-01%20162152.png)
![Ekran görüntüsü 2026-12-01 162212](screenshots/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-01%20162212.png)
![Ekran görüntüsü 2026-12-01 162251](screenshots/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-01%20162251.png)
![Ekran görüntüsü 2026-12-01 162503](screenshots/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-01%20162503.png)
![Ekran görüntüsü 2026-12-01 163520](screenshots/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-01%20163520.png)
![Ekran görüntüsü 2026-12-01 163612](screenshots/Ekran%20g%C3%B6r%C3%BCnt%C3%BCs%C3%BC%202026-12-01%20163612.png)

---

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler:
- Visual Studio 2026 veya sonrası
- SQL Server 2019 veya sonrası
- .NET 10 SDK
- Git

### Kurulum Adımları:
1. Repository klonla
   ```bash
   git clone https://github.com/ComputerUni/SoundWave.git
   ```

2. Bağlantı string'ini `appsettings.json`'da güncelle
   ```json
   "ConnectionStrings": {
	   "DefaultConnection": "Server=.;Database=SoundWave;Integrated Security=true;Encrypt=false"
   }
   ```

3. Veritabanı migrationlarını çalıştır
   ```bash
   Update-Database
   ```

4. Projeyi çalıştır
   ```bash
   dotnet run
   ```

5. Tarayıcıda aç
   ```
   https://localhost:7000
   ```

---

## 🔐 Güvenlik Özellikleri

- ✅ **Şifre Hashleme**: ASP.NET Core Identity PasswordHasher ile güvenli şifre saklama
- ✅ **JWT Token**: HMAC-SHA256 imzalı token tabanlı kimlik doğrulama
- ✅ **Role-Based Access**: Granüler yetkilendirme
- ✅ **SQL Injection Koruması**: Entity Framework parametreli sorgular
- ✅ **HTTPS Zorunluluğu**: TLS şifreleme
- ✅ **CSRF Koruması**: Anti-forgery tokens
- ✅ **Soft Delete**: Veri kurtarılabilirliği

---

## 🎯 Teknik Yetenekler

### Backend Teknikleri:
- **Dependency Injection**: Loosely coupled architecture
- **Repository Pattern**: Data access abstraction
- **Async/Await**: Non-blocking operations
- **LINQ**: Type-safe queries
- **Entity Framework Core**: ORM işlemleri
- **Seed Data**: Örnek veri yükleme

### Frontend Teknikleri:
- **Responsive Design**: Mobile-first approach
- **Modal Dialogs**: User-friendly interactions
- **AJAX Requests**: Seamless updates
- **Form Validation**: Client + Server-side
- **Component Architecture**: Reusable ViewComponents

---

## 📦 Proje Yapısı

```
SoundWave/
│
├── SoundWave.Entity/                 # Domain Models
│   ├── Entities/                     # Database entities
│   ├── Enums/                        # SubscriptionLevel vs.
│   └── Common/                       # BaseEntity
│
├── SoundWave.DataAccess/            # Data Access Layer
│   ├── Context/                      # DbContext
│   ├── Repositories/                 # CRUD operations
│   └── Migrations/                   # Database schemas
│
├── SoundWave.DTO/                    # Data Transfer Objects
│   ├── UserDTOs
│   ├── SongDTOs
│   ├── PlaylistDTOs
│   └── ArtistDTOs
│
├── SoundWave.Business/              # Business Logic Layer
│   ├── Services/                     # Business logic
│   └── Validators/                   # FluentValidation
│
└── SoundWave.WebUI/                 # Presentation Layer
	├── Areas/Admin/                  # Admin panel
	├── Controllers/                  # MVC controllers
	├── Views/                        # Razor pages
	├── wwwroot/
	│   ├── audio/                    # Ses dosyaları
	│   ├── images/albums/            # Albüm kapakları
	│   ├── css/                      # Stil dosyaları
	│   └── js/                       # JavaScript
	└── Program.cs                    # Entry point
```

---


