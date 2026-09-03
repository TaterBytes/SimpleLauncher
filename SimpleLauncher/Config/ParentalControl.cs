using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;

namespace SimpleLauncher.Config
{
    public static class ParentalControl
    {
        public static string PromptForCode()
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 300;
                prompt.Height = 150;
                prompt.Text = "Enter Code";

                Label textLabel = new Label { Left = 20, Top = 20, Text = "Enter the code:" };
                TextBox inputBox = new TextBox { Left = 20, Top = 50, Width = 240, PasswordChar = '*' };
                Button confirmationButton = new Button { Text = "OK", Left = 180, Width = 80, Top = 80, DialogResult = DialogResult.OK };

                prompt.Controls.Add(textLabel);
                prompt.Controls.Add(inputBox);
                prompt.Controls.Add(confirmationButton);
                prompt.AcceptButton = confirmationButton;

                prompt.TopMost = true;

                return prompt.ShowDialog() == DialogResult.OK ? inputBox.Text : null;
            }
        }

    public static bool VerifyPin(string enteredPin, string storedPin)
    {
        if (string.IsNullOrEmpty(enteredPin) || string.IsNullOrEmpty(storedPin))
            return false;

        return enteredPin == storedPin;
        }
    }
}
