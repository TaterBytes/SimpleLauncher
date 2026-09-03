using SimpleLauncher;

public partial class Step2_Shortcuts : UserControl
{
    public ShortcutSelection[] SelectedShortcuts { get; private set; } = new ShortcutSelection[12];

    public Step2_Shortcuts()
    {
        InitializeComponent();

        for (int i = 0; i < 12; i++)
        {
            SelectedShortcuts[i] = new ShortcutSelection();

            var checkbox = FindControlRecursive(this, $"chkCode{i}") as CheckBox;
            if (checkbox != null)
            {
                int index = i;
                checkbox.CheckedChanged += (sender, e) =>
                {
                    SelectedShortcuts[index].RequiresCode = checkbox.Checked;
                };
            }
        }
    }

    public class ShortcutSelection
    {
        public string Path { get; set; }
        public bool RequiresCode { get; set; }
    }

    private void Browse_Click(object sender, EventArgs e)
    {
        int index = (int)((Button)sender).Tag;
        using OpenFileDialog ofd = new OpenFileDialog()
        {
            Filter = "Applications (*.exe;*.lnk)|*.exe;*.lnk",
            Title = "Select a shortcut"
        };

        if (ofd.ShowDialog() == DialogResult.OK)
        {
            SelectedShortcuts[index].Path = ofd.FileName;

            ((Label)this.Controls.Find($"lblShortcut{index}", true)[0]).Text =
                Path.GetFileNameWithoutExtension(ofd.FileName);
        }
    }

    public Step2_Shortcuts(LauncherSettings settings) : this()
    {
        if (settings?.Shortcuts == null) return;

        for (int i = 0; i < settings.Shortcuts.Count && i < 12; i++)
        {
            var shortcut = settings.Shortcuts[i];
            SelectedShortcuts[i].Path = shortcut.Path;

            var checkbox = FindControlRecursive(this, $"chkCode{i}") as CheckBox;
            if (checkbox != null)
            {
                checkbox.Checked = shortcut.RequiresCode;
                SelectedShortcuts[i].RequiresCode = shortcut.RequiresCode;
            }

            var label = this.Controls.Find($"lblShortcut{i}", true).FirstOrDefault() as Label;
            if (label != null)
            {
                label.Text = Path.GetFileNameWithoutExtension(shortcut.Path);
            }
        }
    }

    private Control FindControlRecursive(Control parent, string name)
    {
        foreach (Control child in parent.Controls)
        {
            if (child.Name == name)
                return child;

            var found = FindControlRecursive(child, name);
            if (found != null)
                return found;
        }
        return null;
    }
}
