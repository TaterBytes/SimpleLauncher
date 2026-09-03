partial class Step5_StartupOption : UserControl
{

private CheckBox chkStartup;

private void InitializeComponent()
{
    this.chkStartup = new CheckBox();
    this.chkStartup.Text = "Start Simple Launcher with Windows";
    this.chkStartup.Location = new Point(20, 30);
    this.chkStartup.AutoSize = true;

    this.Controls.Add(chkStartup);
    this.Name = "Step5_StartupOption";
    this.Size = new Size(440, 100);
}
}