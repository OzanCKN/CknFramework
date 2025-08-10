Sürümleme ve Geliştirme Süreci
Framework’ün sürdürülebilir ve profesyonel şekilde yönetilmesi için temel sürümleme ve geliştirme süreci adımlarını aşağıda bulabilirsin.
1. Sürümleme
•	Her ana modül ve önemli değişiklik için Git üzerinde etiket (tag) kullan.
•	Sürüm numaralandırmasını (örn. v1.0.0, v1.1.0) semantik versiyonlama (semver) ile yap.
2. Sürekli Entegrasyon (CI)
•	GitHub Actions, Azure DevOps veya benzeri bir CI aracı ile otomatik test ve derleme süreçleri kur.
•	Her commit/pull request sonrası testler otomatik çalışsın.
3. Sürekli Dağıtım (CD)
•	Gerekirse paketleme ve dağıtım için NuGet veya Unity Asset Store entegrasyonu planla.
•	Her ana sürümde otomatik paket oluşturulup yayınlansın.
4. Kod Kalitesi ve İnceleme
•	Code review süreçleri ile kodun kalitesini ve sürdürülebilirliğini artır.
•	Static analysis ve linting araçları ile kodun standartlara uygunluğunu kontrol et.
5. Dokümantasyon ve Değişiklik Takibi
•	Her sürümde CHANGELOG.md dosyası ile yapılan değişiklikleri kaydet.
•	Kullanıcı ve geliştirici dokümantasyonunu güncel tut.