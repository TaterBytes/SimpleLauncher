using SimpleLauncher;
using System.Windows.Forms;

public partial class Step5_StartupOption : UserControl
{
    public bool EnableStartup => chkStartup.Checked;

    public Step5_StartupOption()
    {
        InitializeComponent();
    }

    public Step5_StartupOption(LauncherSettings settings) : this()
    {
        chkStartup.Checked = settings.LaunchOnStartup;
    }
}
