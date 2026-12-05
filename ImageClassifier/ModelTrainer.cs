using Microsoft.ML;
using Microsoft.ML.Vision;

namespace ImageClassifier;

public static class ModelTrainer
{
    private static readonly string[] Extensions = { ".jpg", ".jpeg", ".png" };

    public static void Train(string dataFolder, string modelPath)
    {
        if (!Directory.Exists(dataFolder))
            throw new DirectoryNotFoundException("Veri klasörü bulunamadı: " + dataFolder);

        var images = new List<ImageData>();
        foreach (var dir in Directory.GetDirectories(dataFolder))
        {
            string label = Path.GetFileName(dir);
            foreach (var file in Directory.GetFiles(dir))
            {
                if (Extensions.Contains(Path.GetExtension(file).ToLower()))
                    images.Add(new ImageData { ImagePath = file, Label = label });
            }
        }
        if (images.Count == 0)
            throw new InvalidOperationException("Klasörde görsel bulunamadı.");

        var mlContext = new MLContext(seed: 1);
        IDataView data = mlContext.Data.ShuffleRows(mlContext.Data.LoadFromEnumerable(images));

        var preprocess = mlContext.Transforms.Conversion
            .MapValueToKey("LabelKey", "Label")
            .Append(mlContext.Transforms.LoadRawImageBytes("Image", null, "ImagePath"));
        IDataView prepared = preprocess.Fit(data).Transform(data);
        var split = mlContext.Data.TrainTestSplit(prepared, testFraction: 0.2);

        var options = new ImageClassificationTrainer.Options
        {
            FeatureColumnName = "Image",
            LabelColumnName = "LabelKey",
            ValidationSet = split.TestSet,
            Arch = ImageClassificationTrainer.Architecture.ResnetV2101,
            Epoch = 20,
            BatchSize = 10,
            LearningRate = 0.01f,
            MetricsCallback = m => System.Diagnostics.Debug.WriteLine(m),
            ReuseTrainSetBottleneckCachedValues = true,
            ReuseValidationSetBottleneckCachedValues = true
        };

        var pipeline = mlContext.MulticlassClassification.Trainers.ImageClassification(options)
            .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

        ITransformer model = pipeline.Fit(split.TrainSet);
        mlContext.Model.Save(model, split.TrainSet.Schema, modelPath);
    }
}