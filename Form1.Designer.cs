namespace Donatello
{
    partial class Donatello
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnDonationGreenBox = new Button();
            lblR = new Label();
            lblG = new Label();
            lblB = new Label();
            lblDonationGreenBox = new Label();
            btnTroopBlueBg = new Button();
            lblTroopBlueBg = new Label();
            btnScan = new Button();
            SuspendLayout();
            // 
            // btnDonationGreenBox
            // 
            btnDonationGreenBox.Location = new Point(199, 77);
            btnDonationGreenBox.Name = "btnDonationGreenBox";
            btnDonationGreenBox.Size = new Size(75, 23);
            btnDonationGreenBox.TabIndex = 1;
            btnDonationGreenBox.UseVisualStyleBackColor = true;
            btnDonationGreenBox.Click += button1_Click;
            // 
            // lblR
            // 
            lblR.AutoSize = true;
            lblR.Location = new Point(564, 160);
            lblR.Name = "lblR";
            lblR.Size = new Size(38, 15);
            lblR.TabIndex = 2;
            lblR.Text = "label1";
            lblR.Click += label1_Click;
            // 
            // lblG
            // 
            lblG.AutoSize = true;
            lblG.Location = new Point(564, 187);
            lblG.Name = "lblG";
            lblG.Size = new Size(38, 15);
            lblG.TabIndex = 3;
            lblG.Text = "label1";
            // 
            // lblB
            // 
            lblB.AutoSize = true;
            lblB.Location = new Point(564, 211);
            lblB.Name = "lblB";
            lblB.Size = new Size(38, 15);
            lblB.TabIndex = 4;
            lblB.Text = "label1";
            // 
            // lblDonationGreenBox
            // 
            lblDonationGreenBox.AutoSize = true;
            lblDonationGreenBox.Location = new Point(199, 59);
            lblDonationGreenBox.Name = "lblDonationGreenBox";
            lblDonationGreenBox.Size = new Size(112, 15);
            lblDonationGreenBox.TabIndex = 5;
            lblDonationGreenBox.Text = "Donation Green Box";
            // 
            // btnTroopBlueBg
            // 
            btnTroopBlueBg.Location = new Point(200, 136);
            btnTroopBlueBg.Name = "btnTroopBlueBg";
            btnTroopBlueBg.Size = new Size(75, 23);
            btnTroopBlueBg.TabIndex = 6;
            btnTroopBlueBg.UseVisualStyleBackColor = true;
            // 
            // lblTroopBlueBg
            // 
            lblTroopBlueBg.AutoSize = true;
            lblTroopBlueBg.Location = new Point(199, 118);
            lblTroopBlueBg.Name = "lblTroopBlueBg";
            lblTroopBlueBg.Size = new Size(82, 15);
            lblTroopBlueBg.TabIndex = 7;
            lblTroopBlueBg.Text = "Troop Blue BG";
            // 
            // btnScan
            // 
            btnScan.Location = new Point(27, 80);
            btnScan.Name = "btnScan";
            btnScan.Size = new Size(75, 23);
            btnScan.TabIndex = 8;
            btnScan.Text = "Scan";
            btnScan.UseVisualStyleBackColor = true;
            btnScan.Click += btnScan_Click;
            // 
            // Donatello
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(800, 450);
            Controls.Add(btnScan);
            Controls.Add(lblTroopBlueBg);
            Controls.Add(btnTroopBlueBg);
            Controls.Add(lblDonationGreenBox);
            Controls.Add(lblB);
            Controls.Add(lblG);
            Controls.Add(lblR);
            Controls.Add(btnDonationGreenBox);
            Name = "Donatello";
            Text = "Donatello";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnDonationGreenBox;
        private Label lblR;
        private Label lblG;
        private Label lblB;
        private Label lblDonationGreenBox;
        private Button btnTroopBlueBg;
        private Label lblTroopBlueBg;
        private Button btnScan;
    }
}
