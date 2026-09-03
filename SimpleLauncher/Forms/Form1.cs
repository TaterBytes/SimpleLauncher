using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using SimpleLauncher.Utils;
using SimpleLauncher.Config;

namespace SimpleLauncher.Forms1
{
    public class Form1 : Form
    {
        private IntPtr hwndDesktop;
        private LauncherSettings _settings;

        [DllImport("user32.dll")]
        private static extern int FindWindow(string className, string windowTitle);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        private const uint SWP_NOZORDER = 0x0004;
        private const uint SWP_SHOWWINDOW = 0x0040;

        public Form1(LauncherSettings settings)
        {
            _settings = settings;

            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;

            ApplySettings();

            UIUtils.CreateExitButton(this, settings);
            UIUtils.CreateParentButton(this, settings);
            UIUtils.CreateSetupWizardButton(this, settings);

            TaskbarUtils.HideTaskbar();
            WinKeyInterceptor.Enable();

            hwndDesktop = (IntPtr)FindWindow("Progman", null);

            this.Shown += Form1_Shown;
        }


        private void ApplySettings()
        {
            Controls.Clear();
            UIUtils.SetBackgroundImage(this, _settings);
            ShortcutUtils.LoadShortcutsFromSettings(this, _settings);

            UIUtils.CreateExitButton(this, _settings);
            UIUtils.CreateParentButton(this, _settings);
            UIUtils.CreateSetupWizardButton(this, _settings);

            this.Invalidate();
            this.Update();
        }

            public void ReloadSettings()
        {
            _settings = LauncherSettings.Load();
            ApplySettings();
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_SYSCOMMAND = 0x112;
            const int SC_MINIMIZE = 0xF020;
            const int SC_CLOSE = 0xF060;
            const int WM_KEYDOWN = 0x100;
            const int VK_F4 = 0x73;

            if (m.Msg == WM_SYSCOMMAND && (m.WParam.ToInt32() == SC_MINIMIZE || m.WParam.ToInt32() == SC_CLOSE))
                return;

            if (m.Msg == WM_KEYDOWN && m.WParam.ToInt32() == VK_F4)
                return;

            base.WndProc(ref m);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            TaskbarUtils.ShowTaskbar();
            WinKeyInterceptor.Disable();
            base.OnFormClosing(e);
        }

        private void UpdateAlwaysOnTop()
        {
            SetWindowPos(this.Handle, hwndDesktop, 0, 0, 0, 0, SWP_NOZORDER | SWP_SHOWWINDOW);
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            if (!_settings.SetupCompleted)
            {
                RunSetupWizard();
            }
        }

        private void RunSetupWizard()
        {
            using (var wizard = new SetupWizardForm(_settings))
            {
                var result = wizard.ShowDialog();

                if (result == DialogResult.OK)
                {
                    _settings.SetupCompleted = true;
                    _settings.Save();

                    ReloadSettings();
                }
                else
                {
                    MessageBox.Show("Setup must be completed to use this application.");
                    this.Close();
                }
            }
        }
    }
}
