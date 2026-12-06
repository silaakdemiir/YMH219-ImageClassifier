# YMH219-ImageClassifier

ML.NET kullanarak bir görüntünün hangi kategoriye ait olduğunu (kedi / köpek) tahmin eden Windows Forms uygulaması.

## Kullanılan Teknolojiler
- C# / .NET (Windows Forms), Visual Studio
- NuGet paketleri: Microsoft.ML, Microsoft.ML.ImageAnalytics, Microsoft.ML.Vision, SciSharp.TensorFlow.Redist

## Veri Seti ve Eğitim Ortamı
- Veri seti: Kaggle "Cats and Dogs" (Marquis03)
- Kategori sayısı: 2 (kedi, köpek), her kategoriden yaklaşık 40 görsel
- Eğitim ortamı: Yerel CPU
- Model, Model Builder yerine kodla (`ModelTrainer` sınıfı) eğitilmiştir. Model Builder
  eklentisi Visual Studio'da hata verdiği için kod yolu seçildi. Microsoft.ML.Vision ile
  hazır MobileNetV2 modeli üzerinden transfer öğrenme kullanılmıştır
  (Epoch: 10, eğitim/test oranı %80/%20).

## Kurulum ve Çalıştırma
1. Repoyu klonlayın ve `ImageClassifier.slnx` dosyasını Visual Studio'da açın.
2. NuGet paketleri otomatik geri yüklenir.
3. Projeyi çalıştırın (F5).
4. **Modeli Eğit** butonuna basın ve alt klasörleri kategori olan veri klasörünü seçin
   (ör. `veri/kedi`, `veri/kopek`). İlk eğitimde hazır model internetten indirilir, bu
   yüzden internet bağlantısı gerekir. Eğitim bitince `model.zip` oluşur.
5. **Görüntü Seç** ile bir görsel seçin; tahmin ve güven skoru ekranda görünür.

## Temel Özellikler
- Kodla model eğitimi (`ModelTrainer`)
- Eğitilen modeli yükleyip tahmin alma (`ImagePredictor`)
- Seçilen görüntüyü PictureBox'ta gösterme
- Tahmin edilen etiket ve güven skorunu gösterme
- Dosya veya model bulunamadığında hata yönetimi (try-catch, MessageBox)

## Ekran Görüntüleri
![Kedi tahmini](screenshots/kedi-tahmin.png)
![Köpek tahmini](screenshots/kopek-tahmin.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Veri seti küçük olduğu (kategori başına yaklaşık 40 görsel) için model bazı
  görsellerde yanlış tahmin yapabilir.
- Eğitim sırasında arayüz kısa süre yanıt vermeyebilir.
- Eğitim ilerlemesi `egitim-log.txt` dosyasına yazılır (bin klasöründe oluşur).
- Geliştirme fikirleri: üç veya daha fazla kategori, toplu tahmin, sonuçları dosyaya kaydetme.

## Öğrenci
Sıla Akdemir - 260541319
