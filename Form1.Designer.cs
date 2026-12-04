namespace Donatello
{
    partial class Donatello
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblMode = new Label();
            lblCountdown = new Label();
            SuspendLayout();
            // 
            // lblMode
            // 
            lblMode.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblMode.Location = new Point(150, 205);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(674, 42);
            lblMode.TabIndex = 0;
            lblMode.Text = "Discord scanning";
            lblMode.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCountdown
            // 
            lblCountdown.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblCountdown.Location = new Point(150, 252);
            lblCountdown.Name = "lblCountdown";
            lblCountdown.Size = new Size(674, 30);
            lblCountdown.TabIndex = 1;
            lblCountdown.Text = "Tiempo restante: --:--";
            lblCountdown.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Donatello
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            Location = new Point(0, 516);
            Name = "Donatello";
            StartPosition = FormStartPosition.Manual;
            Text = "Donatello";
            Size = new Size(974, 523);
            Controls.Add(lblCountdown);
            Controls.Add(lblMode);
            ResumeLayout(false);
        }

        #endregion

        private Label lblMode;
        private Label lblCountdown;
    }
}
