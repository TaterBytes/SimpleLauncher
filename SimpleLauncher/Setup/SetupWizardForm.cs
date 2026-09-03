using System;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using Microsoft.Win32;
using System.Windows.Forms;
using System.Drawing;


namespace SimpleLauncher
{
    public partial class SetupWizardForm : Form
    {
        private int currentStep = 0;
        private UserControl[] steps;
        private LauncherSettings settings;

        public SetupWizardForm(LauncherSettings existingSettings)
        {
            InitializeComponent();
            settings = existingSettings ?? LauncherSettings.Load();
            var step2 = new Step2_Shortcuts(settings);
            var step3 = new Step3_ParentalPassword(settings);

            steps = new UserControl[]
            {
                new Step1_Welcome(),
                step2,
                step3,
                new Step4_UploadBackground(settings),
                new Step5_StartupOption(settings)
            };
            LoadStep(0);
        }

        private void LoadStep(int Step)
        {
            currentStep = Step;
            panelStepContainer.Controls.Clear();
            panelStepContainer.Controls.Add(steps[currentStep]);
            UpdateNavigationButtons();
        }

        private void UpdateNavigationButtons()
        {
            btnBack.Enabled = currentStep > 0;
            btnNext.Text = currentStep == steps.Length - 1 ? "Finish" : "Next";
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            switch (currentStep)
            {
                case 1:
                    var step2Control = (Step2_Shortcuts)steps[currentStep];
                    var shortcuts = new List<LauncherSettings.Shortcut>();

                    for (int i = 0; i < 12; i++)
                    {
                        var entry = step2Control.SelectedShortcuts[i];
                        if (!string.IsNullOrWhiteSpace(entry.Path))
                        {
                            shortcuts.Add(new LauncherSettings.Shortcut
                            {
                                Path = entry.Path,
                                Name = Path.GetFileNameWithoutExtension(entry.Path),
                                RequiresCode = entry.RequiresCode
                            });
                        }
                    }

                    settings.Shortcuts = shortcuts;
                    break;
                case 2:
                    var step3 = (Step3_ParentalPassword)steps[currentStep];
                    if (step3.Password != step3.Controls.OfType<TextBox>().Last().Text)
                    {
                        MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    settings.ParentalPin = step3.Password;

                    break;

                case 3:
                    var step4 = (Step4_UploadBackground)steps[currentStep];
                    string newSource = step4.BackgroundPath;
                    if (!string.IsNullOrWhiteSpace(newSource) && File.Exists(newSource))
                    {
                        if (!string.IsNullOrWhiteSpace(settings.BackgroundPath) 
                            && File.Exists(settings.BackgroundPath))
                        {
                            try { File.Delete(settings.BackgroundPath); }
                            catch { /* log if you want */ }
                        }

                        string ext = Path.GetExtension(newSource);
                        string uniqueName = $"background_{Guid.NewGuid()}{ext}";
                        string dest = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, uniqueName);
                        try
                        {
                            File.Copy(newSource, dest);
                            settings.BackgroundPath = dest;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Failed to install background: {ex.Message}",
                                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    break;


                case 4:
                    var step5 = (Step5_StartupOption)steps[currentStep];
                    settings.LaunchOnStartup = step5.EnableStartup;
                    ApplyStartupSetting(step5.EnableStartup);
                    break;
            }

            settings.Save();

            if (currentStep < steps.Length - 1)
            {
                currentStep++;
                LoadStep(currentStep);
            }
            else
            {
                MessageBox.Show("Setup complete!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (currentStep > 0)
                LoadStep(currentStep - 1);
        }

        private string HashPassword(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToBase64String(bytes);
        }
        
        private void ApplyStartupSetting(bool enable)
        {
            string runKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
            string exePath = Application.ExecutablePath;

            using var key = Registry.CurrentUser.OpenSubKey(runKey, true);
            if (enable)
                key.SetValue("SimpleLauncher", $"\"{exePath}\"");
            else
                key.DeleteValue("SimpleLauncher", false);
        }

    }
}
