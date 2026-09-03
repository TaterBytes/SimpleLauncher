using SimpleLauncher;

public partial class Step3_ParentalPassword : UserControl
{
    public string Password => txtPassword.Text;

    private LauncherSettings settings;

    public Step3_ParentalPassword(LauncherSettings settings)
    {
        InitializeComponent();
        this.settings = settings;

        txtPassword.Text = settings.ParentalPin ?? string.Empty;
        txtConfirm.Text = settings.ParentalPin ?? string.Empty;
    }

    private void ValidatePasswordMatch()
    {
        lblError.Visible = txtPassword.Text != txtConfirm.Text;
    }

    private void txtPassword_TextChanged(object sender, EventArgs e) => ValidatePasswordMatch();
    private void txtConfirm_TextChanged(object sender, EventArgs e) => ValidatePasswordMatch();
}
