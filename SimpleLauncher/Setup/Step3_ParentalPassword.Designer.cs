partial class Step3_ParentalPassword : UserControl
{

private TextBox txtPassword;
private TextBox txtConfirm;
private Label lblError;

private void InitializeComponent()
{
    this.txtPassword = new TextBox();
    this.txtConfirm = new TextBox();
    this.lblError = new Label();

    this.txtPassword.PasswordChar = '*';
    this.txtConfirm.PasswordChar = '*';

    this.txtPassword.Location = new Point(20, 30);
    this.txtPassword.Width = 200;
    this.txtPassword.TextChanged += txtPassword_TextChanged;

    this.txtConfirm.Location = new Point(20, 70);
    this.txtConfirm.Width = 200;
    this.txtConfirm.TextChanged += txtConfirm_TextChanged;

    this.lblError.Location = new Point(20, 100);
    this.lblError.Text = "Passwords do not match!";
    this.lblError.ForeColor = Color.Red;
    this.lblError.Visible = false;

    this.Controls.Add(new Label() { Text = "Enter Password:", Location = new Point(20, 10) });
    this.Controls.Add(txtPassword);
    this.Controls.Add(new Label() { Text = "Confirm Password:", Location = new Point(20, 50) });
    this.Controls.Add(txtConfirm);
    this.Controls.Add(lblError);

    this.Name = "Step3_ParentalPassword";
    this.Size = new Size(440, 200);
}
}