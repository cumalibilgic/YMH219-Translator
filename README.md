# YMH219-Translator

Nesne Tabanlı Programlama (YMH 219) ek uygulama ödevi: **Çok Dilli Sözlük ve Çeviri Uygulaması**.
Kullanıcının girdiği metni, bir web servisine (API) asenkron istek göndererek seçilen dile çeviren bir Windows Forms uygulamasıdır.

## Kullanılan Teknolojiler
- C# / .NET 8, Windows Forms (Visual Studio 2022)
- `HttpClient` ile web API çağrısı, `async/await`
- `System.Text.Json` ile JSON çözümleme
- Çeviri servisi: [MyMemory Translation API](https://mymemory.translated.net/doc/spec.php) — **anahtarsız, ücretsiz** (API anahtarı gerekmez, bu yüzden repoda anahtar yoktur)
- Ek NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/cumalibilgic/YMH219-Translator.git`
2. `YMH219-Translator.csproj` dosyasını Visual Studio 2022 ile açın (.NET 8 SDK gerekir).
3. `F5` ile çalıştırın. İnternet bağlantısı gereklidir.

Komut satırından: `dotnet run`

## Temel Özellikler
- Kaynak ve hedef dil seçimi (10 hazır dil), diller arası hızlı değiştirme (⇄)
- Asenkron çeviri: istek sürerken arayüz donmaz, buton kilitlenir ve durum yazısı gösterilir
- Ağ / servis / zaman aşımı / boş giriş hatalarında anlaşılır mesaj; uygulama kapanmaz
- Çeviri geçmişi listesi ve geçmişi `.txt` dosyasına kaydetme
- `Ctrl+Enter` ile çevirme

## Proje Yapısı
| Klasör | İçerik |
|---|---|
| `Services/CeviriServisi.cs` | API çağrısı ve JSON çözümleme (kapsüllenmiş servis sınıfı) |
| `Services/CeviriHatasi.cs` | Kullanıcıya gösterilecek özel hata türü |
| `Services/GecmisDeposu.cs` | Geçmişi tutma ve dosyaya kaydetme |
| `Models/` | `Dil`, `CeviriKaydi` |
| `Forms/MainForm.cs` | Arayüz |

## Ekran Görüntüleri
| Çeviri | Hata durumu (çevrimdışı) |
|---|---|
| ![Çeviri](docs/ekran1-ceviri.png) | ![Hata](docs/ekran2-hata.png) |

## Bilinen Sınırlamalar
- MyMemory ücretsiz kullanımda tek istekte en fazla 500 karakter ve günlük istek sınırı vardır.
- Çeviri kalitesi servise bağlıdır; çevrimdışı çalışmaz.
- Sesli okutma özelliği eklenmemiştir.

## Öğrenci
**Cumali Bilgiç** — Öğrenci No: 250541008
