using SimpleLauncher;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public partial class Step4_UploadBackground : UserControl
{
    public string BackgroundPath { get; private set; }

    private LauncherSettings settings;

    public Step4_UploadBackground()
    {
        InitializeComponent();
    }

    public Step4_UploadBackground(LauncherSettings settings) : this()
    {
        this.settings = settings;

        if (!string.IsNullOrWhiteSpace(settings.BackgroundPath) && File.Exists(settings.BackgroundPath))
        {
            BackgroundPath = settings.BackgroundPath;
            picPreview.Image = Image.FromFile(BackgroundPath);
        }
    }

    private void btnUpload_Click(object sender, EventArgs e)
    {
        using OpenFileDialog ofd = new OpenFileDialog()
        {
            Filter = "Image Files (*.jpg;*.png)|*.jpg;*.png",
            Title = "Select background image"
        };
        if (ofd.ShowDialog() == DialogResult.OK)
        {
            BackgroundPath = ofd.FileName;
            picPreview.Image = Image.FromFile(ofd.FileName);
        }
    }
}
