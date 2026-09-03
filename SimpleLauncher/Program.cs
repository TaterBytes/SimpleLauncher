using System;
using System.Windows.Forms;
using SimpleLauncher;
using SimpleLauncher.Forms1;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        var settings = LauncherSettings.Load();
        Application.Run(new Form1(settings));
    }
}