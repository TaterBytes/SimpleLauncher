partial class Step1_Welcome : UserControl
{
    
private Label lblWelcome;

private void InitializeComponent()
{
    this.lblWelcome = new Label();
    this.SuspendLayout();

    this.lblWelcome.Dock = DockStyle.Fill;
    this.lblWelcome.Font = new Font("Segoe UI", 12F);
    this.lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
    this.Controls.Add(this.lblWelcome);

    this.Name = "Step1_Welcome";
    this.Size = new Size(440, 300);
    this.Load += new EventHandler(this.Step1_Welcome_Load);
    this.ResumeLayout(false);
}
}