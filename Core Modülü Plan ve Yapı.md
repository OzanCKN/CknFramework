# Core Modülü: Detaylı Plan ve Yapı

## 1. Amaç ve Sorumluluklar
Core modülü, framework’ün temelini oluşturur ve diğer modüllerin üzerinde çalışacağı altyapıyı sağlar. Temel sorumlulukları:
- Servis yönetimi (Service Locator veya Dependency Injection)
- Oyun akışı yönetimi (Game State Manager)
- Event sistemi (Event Bus)

## 2. Dizin Yapısı
Assets/
Framework/
Core/
Services/    # Servisler için
Events/      # Olaylar için
Interfaces/  # Temel arayüzler için
Abstracts/   # Soyut sınıflar için
Enums/       # Enum tanımları için

## 3. Geliştirme Adımları
1. Temel Arayüzler ve Soyutlamalar
   - IService, IEventBus gibi temel arayüzleri tanımla.
   - ServiceLocator ve EventBus gibi sınıfları soyut olarak oluştur.
2. Servis Yönetimi
   - ServiceLocator sınıfını geliştirerek singleton hizmeti sağla.
   - Gerekirse Dependency Injection yapısını kur.
3. Event Sistemi
   - EventBus sınıfını geliştir.
   - Olay yayınlama ve abonelik mekanizmasını implemente et.
4. Oyun Akışı Yönetimi
   - GameStateManager sınıfını oluştur.
   - Oyun durumları arası geçişleri yönet.
5. Test ve Doğrulama
   - Her bileşen için birim testleri yaz.
   - Test senaryolarını gerçekleştirerek doğrula.

## 4. Bağımlılık Yönetimi
- Core modülü, diğer modüllere minimum bağımlılık ile tasarlanır.
- Oyun motoru bileşenlerine erişim için arayüzler üzerinden iletişim kurulur.

## 5. Core Modülünün Diğer Modüllerle Bağıntıları

### Genel Yaklaşım
- Core modülü, diğer modüllere doğrudan bağımlı değildir; bunun yerine arayüzler, servisler ve event sistemi üzerinden iletişim kurar.
- Modüller, ihtiyaç duydukları servisleri ServiceLocator üzerinden alır.
- Modüller arası veri ve durum değişimleri EventBus ile yönetilir.

### Modül Bazında Bağıntılar

#### Player Modülü
- Oyuncu hareketleri ve kontrolleri için Core’daki Input servisinden yararlanabilir.
- Oyun durumu değişimlerini (ör. Paused, GameOver) EventBus üzerinden dinler.
- ServisLocator ile gerekli servisleri alır.

#### Economy Modülü
- Oyun akışı ve oyuncu durumuna göre ekonomi işlemlerini tetiklemek için EventBus kullanır.
- Para birimi yönetimi için Core’daki servislerden faydalanabilir.

#### UI Modülü
- Oyun durumu değişimlerini EventBus ile dinler ve arayüzü günceller.
- UI servisleri, Core üzerinden yönetilebilir.

#### Level Modülü
- Seviye geçişleri ve sahne yönetimi için Core’daki GameFlowManager’dan bilgi alır.
- EventBus ile seviye değişimlerini diğer modüllere bildirir.

#### Audio Modülü
- Oyun ve seviye durumlarına göre ses efektlerini tetiklemek için EventBus kullanır.
- Audio servisleri Core üzerinden yönetilebilir.

#### SaveLoad Modülü
- Oyun akışı ve oyuncu verisi değişimlerini EventBus ile takip eder.
- Kayıt ve yükleme işlemleri için Core servislerinden yararlanır.

#### Utilities Modülü
- Core’daki singleton ve yardımcı servisleri kullanır.
- Diğer modüllerin işini kolaylaştıran uzantılar sağlar.

### Bağlantıların Temel Prensipleri
- Her modül, Core’daki servis ve event altyapısını kullanarak gevşek bağlı (loose coupling) şekilde çalışır.
- Modüller arası doğrudan referans yerine, arayüz ve event tabanlı iletişim tercih edilir.
- Bu yapı, modüllerin bağımsız geliştirilmesini ve test edilmesini kolaylaştırır.

## 6. Dokümantasyon
- Her sınıf ve metod için detaylı XML dokümantasyonu hazırla.
- Kullanım örnekleri ve entegrasyon bilgilerini içeren bir rehber oluştur.

## 7. Editor ve Yardımcı Araçlar
- Unity Editor için özel inspector ve editor script’leri geliştir.
- Modüllerin yüklenmesi ve güncellenmesi için araçlar oluştur.

## 8. Sürümleme ve Geliştirme Süreci
- Core modülünün ilk sürümünü tamamladıktan sonra diğer modüllerin entegrasyonuna başlanır.
- Geliştirme sürecinde sürekli entegrasyon (CI) ve sürekli dağıtım (CD) uygulamaları kullanılır.

---

Framework üzerinde çalışacak diğer modüller için detaylı plan ve yapı gerektiğinde benzer bir formatta oluşturulabilir.