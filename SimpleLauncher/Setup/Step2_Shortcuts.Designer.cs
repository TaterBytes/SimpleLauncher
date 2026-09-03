partial class Step2_Shortcuts : UserControl
{

private void InitializeComponent()
{
    this.SuspendLayout();
    for (int i = 0; i < 12; i++)
    {
        int yOffset = 10 + i * 30;

        var label = new Label
        {
            Name = $"lblShortcut{i}",
            Text = $"Slot {i + 1}: None",
            Location = new Point(10, yOffset),
            Width = 250
        };

        var browseButton = new Button
        {
            Text = "Browse...",
            Tag = i,
            Location = new Point(260, yOffset),
            Width = 80
        };
        browseButton.Click += Browse_Click;

        var checkBox = new CheckBox
        {
            Text = "Require Code",
            Name = $"chkCode{i}",
            Location = new Point(350, yOffset),
            Width = 120
        };
        checkBox.CheckedChanged += (s, e) =>
        {
            int idx = (int)((Control)s).Tag;
            SelectedShortcuts[idx].RequiresCode = ((CheckBox)s).Checked;
        };
        checkBox.Tag = i;

        this.Controls.Add(label);
        this.Controls.Add(browseButton);
        this.Controls.Add(checkBox);
    }

    this.Name = "Step2_Shortcuts";
    this.Size = new Size(440, 460);
    this.ResumeLayout(false);
}
}