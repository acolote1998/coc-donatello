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
            btnClose = new Button();
            lblMode = new Label();
            lblCountdown = new Label();
            lblShutdownKeys = new Label();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.AccessibleName = "Close Donatello";
            btnClose.BackColor = Color.FromArgb(53, 68, 44);
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(194, 153, 75);
            btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(105, 47, 37);
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(105, 47, 37);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(247, 231, 190);
            btnClose.Location = new Point(900, 18);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(42, 42);
            btnClose.TabIndex = 2;
            btnClose.Text = "×";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // lblMode
            // 
            lblMode.BackColor = Color.Transparent;
            lblMode.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            lblMode.ForeColor = Color.FromArgb(248, 241, 220);
            lblMode.Location = new Point(110, 211);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(740, 65);
            lblMode.TabIndex = 1;
            lblMode.Text = "Discord scanning";
            lblMode.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCountdown
            // 
            lblCountdown.BackColor = Color.Transparent;
            lblCountdown.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblCountdown.ForeColor = Color.FromArgb(247, 202, 105);
            lblCountdown.Location = new Point(110, 350);
            lblCountdown.Name = "lblCountdown";
            lblCountdown.Size = new Size(740, 48);
            lblCountdown.TabIndex = 0;
            lblCountdown.Text = "Cycle timer: --:--";
            lblCountdown.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblShutdownKeys
            //
            lblShutdownKeys.BackColor = Color.Transparent;
            lblShutdownKeys.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblShutdownKeys.ForeColor = Color.FromArgb(226, 185, 105);
            lblShutdownKeys.Location = new Point(22, 488);
            lblShutdownKeys.Name = "lblShutdownKeys";
            lblShutdownKeys.Size = new Size(420, 20);
            lblShutdownKeys.TabIndex = 3;
            lblShutdownKeys.Text = "Shutdown keys: Hold Ctrl + Shift";
            lblShutdownKeys.TextAlign = ContentAlignment.MiddleLeft;
            //
            // Donatello
            //
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(24, 38, 28);
            ClientSize = new Size(958, 523);
            Controls.Add(lblShutdownKeys);
            Controls.Add(btnClose);
            Controls.Add(lblCountdown);
            Controls.Add(lblMode);
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(0, 516);
            MaximizeBox = false;
            Name = "Donatello";
            StartPosition = FormStartPosition.Manual;
            Text = "Donatello";
            ResumeLayout(false);
        }

        #endregion

        private Button btnClose;
        private Label lblMode;
        private Label lblCountdown;
        private Label lblShutdownKeys;
    }
}
