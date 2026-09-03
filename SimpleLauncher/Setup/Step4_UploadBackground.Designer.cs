partial class Step4_UploadBackground : UserControl
{

private PictureBox picPreview;
private Button btnUpload;

private void InitializeComponent()
{
    this.picPreview = new PictureBox();
    this.btnUpload = new Button();

    this.picPreview.Location = new Point(20, 20);
    this.picPreview.Size = new Size(300, 150);
    this.picPreview.SizeMode = PictureBoxSizeMode.Zoom;

    this.btnUpload.Text = "Upload Background";
    this.btnUpload.Location = new Point(20, 180);
    this.btnUpload.Click += new EventHandler(this.btnUpload_Click);

    this.Controls.Add(picPreview);
    this.Controls.Add(btnUpload);
    this.Name = "Step4_UploadBackground";
    this.Size = new Size(440, 250);
}
}