using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SimpleLauncher.Config;
using System.Diagnostics;

namespace SimpleLauncher.Utils
{
    public static class ShortcutUtils
    {
        public static void LoadShortcutsFromSettings(Form form, LauncherSettings settings)
        {
            Point[] shortcutPositions = new Point[]
            {
                new Point(100, 200),
                new Point(300, 200),
                new Point(500, 200),
                new Point(700, 200),
                new Point(100, 400),
                new Point(300, 400),
                new Point(500, 400),
                new Point(700, 400),
                new Point(100, 600),
                new Point(300, 600),
                new Point(500, 600),
                new Point(700, 600),
            };

            for (int i = 0; i < settings.Shortcuts.Count; i++)
            {
                var shortcut = settings.Shortcuts[i];
                var location = i < shortcutPositions.Length ? shortcutPositions[i] : new Point(20, 20 + i * 120);

                Panel shortcutPanel = new Panel
                {
                    Location = location,
                    Size = new Size(100, 120),
                    BackColor = Color.Transparent
                };

                PictureBox iconBox = new PictureBox
                {
                    Image = GetFileIcon(shortcut.Path),
                    Size = new Size(100, 100),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Dock = DockStyle.Top,
                    Tag = shortcut
                };

                iconBox.Click += (s, e) =>
                {
                    var sData = (LauncherSettings.Shortcut)((PictureBox)s).Tag;

                    if (sData.RequiresCode)
                    {
                        string enteredCode = ParentalControl.PromptForCode();

                    if (!ParentalControl.VerifyPin(enteredCode, settings.ParentalPin))
                    {
                        MessageBox.Show("Incorrect parental code.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    
                    }

                    try
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = sData.Path,
                            Arguments = sData.Arguments,
                            UseShellExecute = true
                        });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Failed to launch shortcut {sData.Name}: {ex.Message}");
                    }
                };

                Label shortcutLabel = new Label
                {
                    Text = shortcut.Name,
                    Dock = DockStyle.Bottom,
                    TextAlign = ContentAlignment.MiddleCenter,
                    AutoEllipsis = true,
                    BackColor = Color.Transparent,
                    ForeColor = Color.White,
                    Height = 20
                };

                shortcutPanel.Controls.Add(iconBox);
                shortcutPanel.Controls.Add(shortcutLabel);
                form.Controls.Add(shortcutPanel);
            }
        }

        private static Image GetFileIcon(string path)
        {
            try
            {
                return Icon.ExtractAssociatedIcon(path)?.ToBitmap() ?? SystemIcons.Application.ToBitmap();
            }
            catch
            {
                return SystemIcons.Application.ToBitmap();
            }
        }
    }
}