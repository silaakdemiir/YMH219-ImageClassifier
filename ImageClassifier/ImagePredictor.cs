using Microsoft.ML;

namespace ImageClassifier;

public class ImagePredictor
{
    private PredictionEngine<ModelInput, ModelOutput> tahminMotoru;

    public float Guven;

    public ImagePredictor(string modelYolu)
    {
        if (!File.Exists(modelYolu))
        {
            throw new FileNotFoundException("Model dosyası bulunamadı. Önce modeli eğitin.", modelYolu);
        }

        MLContext mlContext = new MLContext();
        DataViewSchema sema;
        ITransformer model = mlContext.Model.Load(modelYolu, out sema);
        tahminMotoru = mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(model);
    }
    public string Tahmin(string gorselYolu)
    {
        if (!File.Exists(gorselYolu))
        {
            throw new FileNotFoundException("Görüntü dosyası bulunamadı.", gorselYolu);
        }

        ModelInput girdi = new ModelInput();
        girdi.Image = File.ReadAllBytes(gorselYolu);
        girdi.ImagePath = gorselYolu;

        ModelOutput cikti = tahminMotoru.Predict(girdi);

        // En yüksek skoru bul
        float enYuksek = 0;
        foreach (float skor in cikti.Score)
        {
            if (skor > enYuksek)
            {
                enYuksek = skor;
            }
        }
        Guven = enYuksek;

        return cikti.PredictedLabel;
    }
}