# YMH219-ImageClassifier

**Nesne Tabanlı Programlama (YMH 219)** dersi ek uygulama ödevi kapsamında geliştirilmiş, **ML.NET** tabanlı C# / Windows Forms görüntü sınıflandırma uygulaması.

## Proje Amacı

Kullanıcının seçtiği (veya sürükleyip bıraktığı) bir görüntüyü eğitilmiş bir **ML.NET** modeli kullanarak kategorize etmek; tahmin edilen sınıfı, güven skorunu ve tüm sınıflara ait olasılık dağılımını kullanıcı dostu bir Windows Forms arayüzünde sunmaktır. Ayrıca klasör bazlı toplu tahmin ve sonuçların `.csv` / `.txt` olarak dışa aktarılması desteklenmektedir.

---

## Kullanılan Teknolojiler ve NuGet Paketleri

- **Platform:** .NET 8 (`net8.0-windows`) · C# 12 · Windows Forms
- **Makine Öğrenmesi:** `Microsoft.ML` (`3.0.1`), `Microsoft.ML.ImageAnalytics` (`3.0.1`)
- **Test:** `xUnit` (`2.5.3`), `Microsoft.NET.Test.Sdk` (`17.8.0`)

---

## Veri Seti ve Eğitim Ortamı

- **Kategoriler (4 Sınıf):** `Daire`, `Kare`, `Ucgen`, `Yildiz`
- **Veri Seti Boyutu:** Kategori başına 200 sentetik görüntü (toplam **800** eğitim görüntüsü, `128x128` PNG; farklı renkler, arka planlar, boyutlar, konumlar, dolu/çizgili varyasyonlar) + test için `SampleImages/` klasöründe 12 örnek görüntü.
- **Eğitim Ortamı:** CPU (yerel makine)
- **Pipeline:** `MapValueToKey` → `LoadImages` → `ResizeImages (32x32)` → `ExtractPixels` → `LbfgsMaximumEntropy` → `MapKeyToValue`
- **Doğrulama Metrikleri (%80 eğitim / %20 test):**
  - **MicroAccuracy:** %95,33
  - **MacroAccuracy:** %95,52
  - **LogLoss:** 0,2063
  - **Eğitim Süresi:** ~8,6 saniye

---

## Kurulum ve Çalıştırma Adımları

1. **Depoyu klonlayın:**
   ```bash
   git clone https://github.com/fatih-mhmt1702/YMH219-ImageClassifier.git
   cd YMH219-ImageClassifier
   ```
2. **Bağımlılıkları yükleyin ve çözümü derleyin:**
   ```bash
   dotnet restore
   dotnet build
   ```
3. **Uygulamayı başlatın:**
   ```bash
   dotnet run --project YMH219.ImageClassifier
   ```
   > Hazır eğitilmiş model `YMH219.ImageClassifier/Assets/image-classifier-model.zip` konumunda projeyle birlikte gelir ve uygulama açılışında otomatik olarak yüklenir.
4. **(İsteğe Bağlı) Modeli yeniden eğitmek için:**
   ```bash
   dotnet run --project YMH219.ImageClassifier.Trainer
   ```
5. **Birim testlerini çalıştırmak için:**
   ```bash
   dotnet test
   ```

---

## Uygulamanın Temel Özellikleri

- **Tekli Görüntü Sınıflandırma:** Dosya seçme penceresi veya sürükle-bırak (`Drag & Drop`) ile görüntü yükleme ve `PictureBox` üzerinde önizleme.
- **Tüm Sınıfların Güven Skorları:** Sadece en yüksek tahmini değil, 4 kategorinin tamamının güven yüzdesini tablo halinde listeleme ve ilerleme çubuğu ile gösterme.
- **Klasörden Toplu Tahmin:** Seçilen klasördeki tüm desteklenen görüntüleri (`.png`, `.jpg`, `.jpeg`, `.bmp`, `.gif`) asenkron olarak analiz etme, ilerleme çubuğu ile takip etme ve satıra tıklandığında ilgili görüntüyü önizleme.
- **Sonuçları Dosyaya Kaydetme:** Tekli veya toplu tahmin sonuçlarını `.csv` veya `.txt` raporu olarak kaydetme.
- **Özel Model Yükleme:** Arayüz üzerinden farklı bir `.zip` ML.NET modeli seçip yükleyebilme.
- **Hata Yönetimi:** Eksik/bozuk model (`ModelNotFoundException`), geçersiz/desteklenmeyen/bozuk görüntü (`InvalidImageFileException`) ve eksik klasör durumları için kullanıcı dostu uyarılar ve durum çubuğu geri bildirimi.

---

## Ekran Görüntüleri

### 1. Tekli Görüntü Tahmini ve Tüm Sınıf Skorları
![Tekli Görüntü Tahmini](docs/screenshots/screenshot_single.png)

### 2. Klasörden Toplu Tahmin ve Önizleme
![Toplu Klasör Tahmini](docs/screenshots/screenshot_batch.png)

---

## Proje Yapısı (Nesne Tabanlı Mimari)

- `YMH219.ImageClassifier/` — Windows Forms masaüstü uygulaması
  - `Exceptions/ClassifierExceptions.cs` — `ModelNotFoundException`, `InvalidImageFileException`
  - `Models/PredictionModels.cs` — `ClassScore`, `ImagePredictionResult`, `BatchPredictionReport`
  - `Services/IImageClassifierService.cs` & `MlNetImageClassifierService.cs` — ML.NET model yükleme ve tahmin servisi
  - `Services/PredictionResultExporter.cs` — CSV/TXT dışa aktarma servisi
  - `Form1.cs` / `Form1.Designer.cs` — Ana kullanıcı arayüzü
- `YMH219.ImageClassifier.Trainer/` — Sentetik veri seti üreticisi ve ML.NET model eğitim konsol uygulaması
- `YMH219.ImageClassifier.Tests/` — xUnit birim ve entegrasyon testleri
- `SampleImages/` — Test için 12 adet örnek görüntü

---

## Bilinen Sınırlamalar ve Geliştirme Notları

- Model, sentetik geometrik şekiller (`Daire`, `Kare`, `Ucgen`, `Yildiz`) üzerinde `32x32` piksel öznitelikleriyle eğitilmiştir; gerçek dünya fotoğrafları için `Microsoft.ML.Vision` (transfer learning / MobileNetV2 veya ResNetV2) tabanlı bir modelle yeniden eğitilebilir.
- Çok büyük klasörlerde toplu tahmin yapılırken iptal (`CancellationToken`) butonu eklenerek kullanıcı kontrolü daha da artırılabilir.

---

## Öğrenci Bilgileri

- **Ad Soyad:** Fatih Albayrak
- **Öğrenci No:** *(Öğrenci numaranızı buraya ekleyin)*
- **Ders:** YMH 219 — Nesne Tabanlı Programlama
