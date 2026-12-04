# YMH219-ImageClassifier — Geliştirme ve İyileştirme Önerileri

Bu doküman, mevcut projenin kod yapısı incelenerek hangi modüllerde nelerin geliştirilebileceğini özetlemektedir.

---

## 1. Model ve Veri Seti Katmanı (`YMH219.ImageClassifier.Trainer`)

- **Derin Öğrenme / Transfer Learning Desteği (`Program.cs`):**
  - **Mevcut Durum:** Model, `ResizeImages (32x32)` → `ExtractPixels` → `LbfgsMaximumEntropy` hattıyla sentetik geometrik şekiller (`Daire`, `Kare`, `Ucgen`, `Yildiz`) üzerinde eğitilmektedir.
  - **Geliştirme:** Gerçek dünya fotoğraflarında (farklı ışık, açı, arka plan) yüksek doğruluk için `Microsoft.ML.Vision` (`ImageClassificationTrainer` — MobileNetV2 veya ResNetV2) tabanlı transfer öğrenme pipeline'ına geçilebilir.
- **Veri Artırma (Data Augmentation) ve Karmaşıklık Matrisi (`DatasetGenerator.cs`, `Program.cs`):**
  - **Geliştirme:** Tüm kategorilere rastgele döndürme, gürültü ve perspektif dönüşümleri eklenebilir; eğitim sonunda yalnızca `MicroAccuracy` / `MacroAccuracy` yerine sınıf bazlı karmaşıklık matrisi (Confusion Matrix) konsola veya bir rapora yazdırılabilir.
- **CLI Parametreleri (`Program.cs`):**
  - **Geliştirme:** Veri seti klasörü, kategori başına görsel sayısı ve çıktı model yolu komut satırı argümanı olarak alınabilir.

---

## 2. Çekirdek Servis Katmanı (`YMH219.ImageClassifier/Services`)

- **Alt Klasör Desteği (`MlNetImageClassifierService.cs`):**
  - **Mevcut Durum:** `PredictFolderAsync`, dosyaları `SearchOption.TopDirectoryOnly` ile aradığı için alt klasörlerdeki görüntüleri taramamaktadır.
  - **Geliştirme:** `includeSubdirectories` parametresi eklenerek `SearchOption.AllDirectories` seçeneği sunulabilir.
- **Toplu Tahmin Performansı (`MlNetImageClassifierService.cs`):**
  - **Mevcut Durum:** `Predict` ve `PredictFolderAsync` tek bir `PredictionEngine` üzerinde `lock (_syncLock)` ile sıralı çalışmaktadır.
  - **Geliştirme:** Büyük klasörlerde `mlContext.Data.LoadFromEnumerable` + `_model.Transform(...)` ile toplu (vektörel) çıkarım veya `PredictionEnginePool` kullanılarak çok çekirdekli performans artırılabilir.
- **Dışa Aktarma Seçenekleri (`PredictionResultExporter.cs`):**
  - **Mevcut Durum:** Yalnızca `;` ayraçlı `.csv` ve `.txt` çıktısı üretilmektedir.
  - **Geliştirme:** `.json` formatı desteği eklenebilir ve toplu tahmin sırasında atlanan hatalı dosyalar (`BatchPredictionReport.Errors`) da dışa aktarılan rapora eklenebilir.

---

## 3. Kullanıcı Arayüzü (`YMH219.ImageClassifier/Form1.cs`)

- **Toplu İşlem İptali:**
  - **Mevcut Durum:** `PredictFolderAsync` metodu `CancellationToken` kabul etmesine rağmen arayüzde bir **İptal Et** butonu yoktur.
  - **Geliştirme:** `CancellationTokenSource` ile uzun süren klasör taramalarını durdurabilen bir iptal butonu eklenebilir.
- **Tablo Filtreleme ve Düşük Güven Vurgusu (`dgvBatch`):**
  - **Geliştirme:** Toplu tahmin tablosunda kategoriye göre filtreleme, güven skoruna göre sıralama ve örneğin `%60` altındaki tahminlerin satır rengiyle vurgulanması kullanıcı deneyimini iyileştirir.
- **Ek Girdi Yöntemleri ve Ayar Kalıcılığı:**
  - **Geliştirme:** Panodan yapıştırma (`Ctrl+V`), alt klasör tarama onay kutusu ve son seçilen `.zip` model yolunun bir ayar dosyasında (`appsettings.json`) saklanması eklenebilir.

---

## 4. Test Katmanı (`YMH219.ImageClassifier.Tests`)

- **Ek Test Senaryoları (`ClassifierServiceTests.cs`):**
  - **Mevcut Durum:** 8 birim/entegrasyon testi model yükleme, geçersiz dosya/model istisnaları, 4 sınıf tahmini ve `.csv`/`.txt` dışa aktarmayı doğrulamaktadır.
  - **Geliştirme:** Boş klasörle `PredictFolderAsync` çağrısı, `CancellationToken` ile işlem iptali ve bozuk dosya içeren karışık klasörlerde `Errors` listesinin doğrulanması için ek testler yazılabilir.
