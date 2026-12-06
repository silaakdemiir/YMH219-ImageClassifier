using Microsoft.ML;
using Microsoft.ML.Vision;

namespace ImageClassifier;

public class ModelTrainer
{
    public void Egit(string veriKlasoru, string modelYolu)
    {
        if (!Directory.Exists(veriKlasoru))
        {
            throw new DirectoryNotFoundException("Veri klasörü bulunamadı: " + veriKlasoru);
        }

        // 1) Her kategori klasöründeki görselleri listeye ekle (klasör adı = etiket)
        List<ImageData> gorseller = new List<ImageData>();
        string[] kategoriKlasorleri = Directory.GetDirectories(veriKlasoru);

        foreach (string klasor in kategoriKlasorleri)
        {
            string etiket = Path.GetFileName(klasor);
            string[] dosyalar = Directory.GetFiles(klasor);

            foreach (string dosya in dosyalar)
            {
                string uzanti = Path.GetExtension(dosya).ToLower();
                if (uzanti == ".jpg" || uzanti == ".jpeg" || uzanti == ".png")
                {
                    ImageData veri = new ImageData();
                    veri.ImagePath = dosya;
                    veri.Label = etiket;
                    gorseller.Add(veri);
                }
            }
        }

        if (gorseller.Count == 0)
        {
            throw new InvalidOperationException("Klasörde görsel bulunamadı.");
        }

        // 2) Veriyi hazırla ve karıştır
        MLContext mlContext = new MLContext(seed: 1);
        IDataView veriSeti = mlContext.Data.LoadFromEnumerable(gorseller);
        veriSeti = mlContext.Data.ShuffleRows(veriSeti);

        // 3) Etiketi sayıya çevir, görselleri byte olarak yükle
        var hazirlik = mlContext.Transforms.Conversion.MapValueToKey("LabelKey", "Label")
            .Append(mlContext.Transforms.LoadRawImageBytes("Image", null, "ImagePath"));
        IDataView hazirVeri = hazirlik.Fit(veriSeti).Transform(veriSeti);

        // 4) %80 eğitim, %20 test
        var bolunmus = mlContext.Data.TrainTestSplit(hazirVeri, testFraction: 0.2);

        // 5) Eğitim ayarları (küçük hazır model: MobileNetV2)
        string logYolu = Path.Combine(AppContext.BaseDirectory, "egitim-log.txt");
        File.WriteAllText(logYolu, "Eğitim başladı: " + DateTime.Now + Environment.NewLine);

        ImageClassificationTrainer.Options ayarlar = new ImageClassificationTrainer.Options();
        ayarlar.FeatureColumnName = "Image";
        ayarlar.LabelColumnName = "LabelKey";
        ayarlar.ValidationSet = bolunmus.TestSet;
        ayarlar.Arch = ImageClassificationTrainer.Architecture.MobilenetV2;
        ayarlar.Epoch = 10;
        ayarlar.BatchSize = 10;
        ayarlar.LearningRate = 0.01f;
        // İlerlemeyi dosyaya yazar, takılıp takılmadığını buradan görürüz
        ayarlar.MetricsCallback = (m) => File.AppendAllText(logYolu, m.ToString() + Environment.NewLine);

        var egitimHatti = mlContext.MulticlassClassification.Trainers.ImageClassification(ayarlar)
            .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

        // 6) Eğit ve kaydet
        ITransformer model = egitimHatti.Fit(bolunmus.TrainSet);
        mlContext.Model.Save(model, bolunmus.TrainSet.Schema, modelYolu);
    }
}