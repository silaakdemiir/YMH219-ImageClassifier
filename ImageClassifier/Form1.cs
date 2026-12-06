namespace ImageClassifier;

public partial class Form1 : Form
{
    private string modelYolu = Path.Combine(AppContext.BaseDirectory, "model.zip");
    private ImagePredictor tahminci;

    private PictureBox pictureBox1 = new PictureBox();
    private Button btnEgit = new Button();
    private Button btnSec = new Button();
    private Label lblSonuc = new Label();

    public Form1()
    {
        InitializeComponent();
        ArayuzuOlustur();
        ModeliYuklemeyiDene();
    }

    private void ArayuzuOlustur()
    {
        this.Text = "ML.NET Görüntü Sınıflandırıcı";
        this.ClientSize = new Size(520, 520);

        btnEgit.Text = "Modeli Eğit";
        btnEgit.SetBounds(20, 15, 150, 35);
        btnEgit.Click += btnEgit_Click;

        btnSec.Text = "Görüntü Seç";
        btnSec.SetBounds(190, 15, 150, 35);
        btnSec.Click += btnSec_Click;

        pictureBox1.SetBounds(20, 65, 480, 360);
        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBox1.BorderStyle = BorderStyle.FixedSingle;

        lblSonuc.SetBounds(20, 440, 480, 60);
        lblSonuc.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        lblSonuc.Text = "Önce modeli eğitin ya da bir görüntü seçin.";

        this.Controls.Add(btnEgit);
        this.Controls.Add(btnSec);
        this.Controls.Add(pictureBox1);
        this.Controls.Add(lblSonuc);
    }

    private void ModeliYuklemeyiDene()
    {
        try
        {
            if (File.Exists(modelYolu))
            {
                tahminci = new ImagePredictor(modelYolu);
                lblSonuc.Text = "Model yüklendi. Bir görüntü seçin.";
            }
        }
        catch (Exception ex)
        {
            lblSonuc.Text = "Model yüklenemedi: " + ex.Message;
        }
    }

    private void btnEgit_Click(object sender, EventArgs e)
    {
        FolderBrowserDialog klasorSecici = new FolderBrowserDialog();
        klasorSecici.Description = "Kategori klasörlerini içeren veri klasörünü seçin";

        if (klasorSecici.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        lblSonuc.Text = "Model eğitiliyor, lütfen bekleyin...";
        lblSonuc.Refresh();
        this.Cursor = Cursors.WaitCursor;

        try
        {
            ModelTrainer egitici = new ModelTrainer();
            egitici.Egit(klasorSecici.SelectedPath, modelYolu);

            tahminci = new ImagePredictor(modelYolu);
            lblSonuc.Text = "Eğitim tamamlandı. Bir görüntü seçin.";
        }
        catch (Exception ex)
        {
            lblSonuc.Text = "Eğitim sırasında hata oluştu.";
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            this.Cursor = Cursors.Default;
        }
    }

    private void btnSec_Click(object sender, EventArgs e)
    {
        if (tahminci == null)
        {
            MessageBox.Show("Model bulunamadı. Önce 'Modeli Eğit' butonunu kullanın.",
                "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        OpenFileDialog dosyaSecici = new OpenFileDialog();
        dosyaSecici.Filter = "Görüntüler|*.jpg;*.jpeg;*.png";

        if (dosyaSecici.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            pictureBox1.Image = Image.FromFile(dosyaSecici.FileName);

          
            string etiket = tahminci.Tahmin(dosyaSecici.FileName);
            lblSonuc.Text = "Tahmin: " + etiket + "  (güven: %" + (tahminci.Guven * 100).ToString("F1") + ")";
        }
        catch (Exception ex)
        {
            lblSonuc.Text = "Tahmin yapılamadı.";
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}