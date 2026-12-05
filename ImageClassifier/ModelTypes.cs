namespace ImageClassifier;

public class ImageData
{
    public string ImagePath { get; set; } = "";
    public string Label { get; set; } = "";
}

public class ModelInput
{
    public byte[] Image { get; set; } = Array.Empty<byte>();
    public uint LabelKey { get; set; }
    public string ImagePath { get; set; } = "";
    public string Label { get; set; } = "";
}

public class ModelOutput
{
    public string PredictedLabel { get; set; } = "";
    public float[] Score { get; set; } = Array.Empty<float>();
}