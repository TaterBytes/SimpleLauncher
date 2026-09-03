using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SimpleLauncher.Config;
using System.Diagnostics;
using SimpleLauncher.Forms1;

namespace SimpleLauncher.Utils
{
    public static class UIUtils
    {
        public static void SetBackgroundImage(Form form, LauncherSettings settings)
        {
            if (!string.IsNullOrWhiteSpace(settings.BackgroundPath)
                && File.Exists(settings.BackgroundPath))
            {
                try
                {
                    using var fs = new FileStream(settings.BackgroundPath, FileMode.Open, FileAccess.Read);
                    using var img = Image.FromStream(fs);
                    form.BackgroundImage?.Dispose();
                    form.BackgroundImage = new Bitmap(img);
                    form.BackgroundImageLayout = ImageLayout.Stretch;
                    return;
                }
                catch { /* fallback below */ }
            }

            form.BackgroundImage = Image.FromFile(Paths.BackgroundImagePath);
            form.BackgroundImageLayout = ImageLayout.Stretch;
        }


        public static void CreateExitButton(Form form, LauncherSettings settings)
        {
            Button exitButton = new Button
            {
                Text = "Exit",
                Location = new Point(form.ClientSize.Width - 80, 10),
                Size = new Size(70, 30),
                BackColor = Color.Red,
                ForeColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            exitButton.Click += (s, e) =>
            {
                string inputCode = ParentalControl.PromptForCode();
                if (inputCode == settings.ParentalPin)
                {
                    TaskbarUtils.ShowTaskbar();
                    form.Close();
                }
                else
                {
                    MessageBox.Show("Incorrect code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            form.Controls.Add(exitButton);
        }

        public static void CreateParentButton(Form form, LauncherSettings settings)
        {
            Button parentButton = new Button
            {
                Text = "Parent",
                Size = new Size(70, 30),
                BackColor = Color.Blue,
                ForeColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                Location = new Point(10, 10)
            };

            parentButton.Click += (s, e) =>
            {
                string inputCode = ParentalControl.PromptForCode();
                if (inputCode != settings.ParentalPin)
                {
                    MessageBox.Show("Incorrect code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (Directory.Exists(Paths.ParentAppsFolder))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = Paths.ParentAppsFolder,
                        UseShellExecute = true
                    });
                }
                else
                {
                    MessageBox.Show("Folder not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            form.Controls.Add(parentButton);
        }

        public static void CreateSetupWizardButton(Form form, LauncherSettings settings)
        {
            Button setupWizardButton = new Button
            {
                Text = "Setup Wizard",
                Size = new Size(100, 30),
                BackColor = Color.Green,
                ForeColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                Location = new Point(80, 10)
            };

            setupWizardButton.Click += (s, e) =>
            {
                string inputCode = ParentalControl.PromptForCode();
                if (inputCode != settings.ParentalPin)
                {
                    MessageBox.Show("Incorrect code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (var wizard = new SetupWizardForm(settings))
                {
                    var result = wizard.ShowDialog();

                    if (result == DialogResult.OK && form is Form1 mainForm)
                    {
                        mainForm.ReloadSettings();
                    }
                }
            };

            form.Controls.Add(setupWizardButton);
        }
    }
}
