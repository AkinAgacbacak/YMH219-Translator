# 🌍 YMH219 - Çok Dilli Sözlük ve Çeviri Uygulaması (API)

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![WinForms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![API](https://img.shields.io/badge/MyMemory%20API-2EA44F?style=for-the-badge&logo=googletranslate&logoColor=white)

Kullanıcının yazdığı metni seçilen dile çeviren Windows Forms uygulaması.
Çeviri, **MyMemory** web servisine **HttpClient** ile **asenkron** (`async/await`) istek atılarak yapılır;
servisten dönen **JSON** cevabı **System.Text.Json** ile çözümlenir. İstek sürerken arayüz donmaz.

<p align="center">
  <img src="screenshots/01_ceviri.png" width="720" alt="Çeviri ekranı">
</p>

## 📸 Ekran Görüntüleri

| Çeviri ve geçmiş listesi | Çevrimdışı / servis hatası |
|:---:|:---:|
| ![Çeviri](screenshots/01_ceviri.png) | ![Çevrimdışı hata](screenshots/02_cevrimdisi_hata.png) |

> İkinci görüntüde servis adresine ulaşılamadığında (internet yok) uygulamanın kapanmadan
> kırmızı bir uyarı gösterdiği görülüyor. Önceki çeviriler geçmişte durmaya devam ediyor.

## 🔌 Kullanılan API: MyMemory

| | |
|---|---|
| Servis | [MyMemory Translation API](https://mymemory.translated.net/doc/spec.php) |
| Adres | `GET https://api.mymemory.translated.net/get?q=METIN&langpair=tr\|en` |
| Anahtar | **Gerekmez** (ücretsiz, anahtarsız). Bu yüzden repoda gizli bir anahtar yoktur. |
| Sınır | Tek istekte en fazla 500 karakter, anahtarsız kullanımda günlük ücretsiz kota |

Örnek cevap (uygulamanın kullandığı alanlar):

```json
{
  "responseData": { "translatedText": "Hello world", "match": 0.99 },
  "responseStatus": 200,
  "responseDetails": "",
  "quotaFinished": false
}
```

## ✨ Özellikler

**Zorunlu istekler**
- Kaynak ve hedef dili **ComboBox**'tan seçip metin girme
- **Asenkron** API isteği: istek sürerken form donmaz, "Çevriliyor..." durumu ve ilerleme çubuğu görünür, **İptal** düğmesi isteği durdurur
- Çeviri sonucu ve eşleşme oranı (`match`) arayüzde gösterilir
- Ağ / servis hatalarında **anlaşılır Türkçe mesaj**, uygulama kapanmaz:
  - internet yok / sunucuya bağlanılamadı
  - zaman aşımı (15 sn)
  - HTTP hata kodu, günlük kota doldu (429)
  - bozuk / beklenmeyen JSON cevabı
- Girdi kontrolleri: boş metin, 500 karakter sınırı (canlı sayaç), aynı kaynak-hedef dil
- Çeviri işi ayrı bir servis sınıfında: **`CeviriServisi`**

**İsteğe bağlı geliştirmeler (hepsi yapıldı)**
- ✅ **Çeviri geçmişi** listesi (en yeni üstte; satıra çift tıklayınca çeviri geri yüklenir)
- ✅ Geçmişi **.txt dosyasına kaydetme**
- ✅ **Hazır dil listesi** (14 dil) ile kolay seçim, **⇄** ile dilleri ve metinleri yer değiştirme
- ✅ Çevrilen metni **sesli okutma** (System.Speech; hedef dilin sesi yüklüyse o sesle)

**Ek kolaylıklar:** `Ctrl+Enter` ile çevirme, çeviriyi panoya kopyalama, Temizle.

## 🧱 Proje ve Sınıf Yapısı

```
YMH219-Translator/
├── Translator.slnx
└── Translator/
    ├── Program.cs
    ├── MainForm.cs / MainForm.Designer.cs   → arayüz, olaylar, kullanıcı geri bildirimi
    ├── Models/
    │   ├── Dil.cs              → dil kodu + adı (record), hazır dil listesi
    │   └── CeviriSonucu.cs     → tamamlanmış bir çeviri (record)
    └── Services/
        ├── CeviriServisi.cs    → HttpClient ile API çağrısı, hata yönetimi, JSON çözümleme
        ├── MyMemoryCevap.cs    → JSON cevabının C# karşılığı ([JsonPropertyName])
        ├── CeviriHatasi.cs     → kullanıcıya gösterilecek özel exception
        ├── CeviriGecmisi.cs    → geçmiş listesi, dosyaya kaydetme
        └── SesliOkuyucu.cs     → SpeechSynthesizer ile sesli okuma
```

| Sınıf | Görevi |
|---|---|
| `CeviriServisi` | `CevirAsync(metin, kaynak, hedef, iptal)` → `Task<CeviriSonucu>`. Girdiyi kontrol eder, isteği atar, ağ hatalarını (`HttpRequestException`, zaman aşımı) ve HTTP/JSON hatalarını **`CeviriHatasi`**'na çevirir. `IDisposable`. |
| `MyMemoryCevap` | `JsonSerializer.Deserialize<MyMemoryCevap>(json)` ile doldurulan cevap modeli. `responseStatus` bazen sayı bazen metin geldiği için `JsonElement` olarak okunur. |
| `CeviriHatasi` | Form yalnızca bu türü yakalayıp mesajını gösterir; teknik ayrıntı `InnerException`'da kalır. |
| `CeviriGecmisi` | Çevirileri tutar, `Degisti` olayı ile formu haberdar eder, UTF-8 metin dosyasına yazar. |
| `SesliOkuyucu` | Hedef dilin kültürüne uygun yüklü sesi seçer, yoksa varsayılan sesle okur. |
| `Dil`, `CeviriSonucu` | Veri taşıyan `record` tipleri. |

**Akış:** `Çevir` → `MainForm.CevirAsync()` → `await _servis.CevirAsync(...)` (UI thread serbest) →
JSON çözümlenir → `CeviriSonucu` döner → metin kutusu + geçmiş güncellenir. Hata olursa `CeviriHatasi` yakalanır ve durum çubuğunda kırmızı mesaj gösterilir.

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 10 | `net10.0-windows` |
| Windows Forms | Arayüz |
| `System.Net.Http.HttpClient` | Web API çağrısı (.NET'e dahil) |
| `System.Text.Json` | JSON çözümleme (.NET'e dahil) |
| **System.Speech** (NuGet 11.0.1) | Sesli okuma |

## 🚀 Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download), **internet bağlantısı**, Visual Studio 2026 (veya `dotnet` CLI)

```bash
git clone https://github.com/AkinAgacbacak/YMH219-Translator.git
cd YMH219-Translator
dotnet run --project Translator
```

Visual Studio ile: `Translator.slnx` dosyasını açın → **F5**. NuGet paketi ilk derlemede otomatik indirilir.
API anahtarı veya ayar dosyası gerekmez.

**Kullanım:** Kaynak ve hedef dili seçin → metni yazın → **Çevir** (veya `Ctrl+Enter`).
Sesli okuma için **🔊 Sesli Oku**; geçmişi kaydetmek için **Geçmişi .txt Kaydet**.

## ⚠️ Bilinen Sınırlamalar / Geliştirme Notları

- Uygulama **internet bağlantısı gerektirir**. Çevrimdışıyken çeviri yapılamaz, ekranda hata mesajı görünür.
- MyMemory anahtarsız kullanımda **günlük kota** uygular ve tek istekte **500 karakter** kabul eder. Kota dolarsa uygulama bunu mesajla bildirir.
- MyMemory bir "çeviri belleği" servisidir. Bazı cümlelerde çeviri kalitesi değişken olabilir, nadiren metinde `#kelime#` gibi işaretler dönebilir.
- **Sesli okuma**, Windows'ta o dilin sesi yüklüyse doğru telaffuz eder. Çoğu sistemde yalnızca İngilizce (ve kurulu dil) sesleri vardır; diğer dillerde varsayılan sesle okunur ve kullanıcıya bilgi verilir.
- Geçmiş yalnızca uygulama açıkken bellekte tutulur. Kalıcı olması için .txt olarak kaydedilmelidir.
- Geliştirme fikirleri: dil otomatik algılama, anahtarlı bir API (ör. DeepL) için `appsettings.local.json` ile ayar (`.gitignore`'da), geçmişi açılışta geri yükleme.

## 👤 Öğrenci

| | |
|---|---|
| **Ad Soyad** | Akın Ağaçbacak |
| **Öğrenci No** | 250542018 |
| **Ders** | YMH 219 - Nesne Tabanlı Programlama |
