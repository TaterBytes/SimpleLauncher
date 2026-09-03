public partial class Step1_Welcome : UserControl
{
    public Step1_Welcome()
    {
        InitializeComponent();
    }

    private void Step1_Welcome_Load(object sender, EventArgs e)
    {
        lblWelcome.Text = "Welcome to Simple Launcher v3\n\nThis wizard will guide you through the initial setup.";
    }
}
