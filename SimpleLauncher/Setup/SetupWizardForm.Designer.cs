namespace SimpleLauncher
{
    partial class SetupWizardForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelStepContainer;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnNext;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelStepContainer = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.panelStepContainer.Location = new System.Drawing.Point(12, 12);
            this.panelStepContainer.Name = "panelStepContainer";
            this.panelStepContainer.Size = new System.Drawing.Size(460, 420);
            this.panelStepContainer.TabIndex = 0;

            this.btnBack.Location = new System.Drawing.Point(12, 440);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 30);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            this.btnNext.Location = new System.Drawing.Point(397, 440);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(75, 30);
            this.btnNext.TabIndex = 2;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);

            this.ClientSize = new System.Drawing.Size(484, 500);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.panelStepContainer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "SetupWizardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Simple Launcher Setup Wizard";
            this.ResumeLayout(false);
        }
    }
}
