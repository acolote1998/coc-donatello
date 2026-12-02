using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;



namespace Donatello
{

    public partial class Donatello : Form
    {
        // WINDOWS API DEPENDENCIES
        [DllImport("user32.dll")]
        static extern void mouse_event(
            uint dwFlags,
            uint dx,
            uint dy,
            uint dwData,
            UIntPtr dwExtraInfo
        );

        const uint LEFTDOWN = 0x02;
        const uint LEFTUP = 0x04;

        // CLICK FUNCTION
        void Click()
        {
            mouse_event(LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
            mouse_event(LEFTUP, 0, 0, 0, UIntPtr.Zero);
        }


        public Donatello()
        {
            InitializeComponent();
            this.TransparencyKey = Color.Magenta;
        }

        private void button1_Click(object sender, EventArgs e)
        {
           


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            ColorHelpers colorHelper = new ColorHelpers();
            for (int y = 74; y < 487; y++)
            {
                Point greenDonationButtonPixel = new Point(218, y);
                Cursor.Position = greenDonationButtonPixel;
                Bitmap pixel = new Bitmap(1, 1);
                using (Graphics g = Graphics.FromImage(pixel))
                {
                    g.CopyFromScreen(greenDonationButtonPixel, Point.Empty, new Size(1, 1));
                }
                Color color = pixel.GetPixel(0, 0);


                if (colorHelper.isToleratedGreenDonationColorValue("red", color.R) && colorHelper.isToleratedGreenDonationColorValue("green", color.G) && colorHelper.isToleratedGreenDonationColorValue("blue", color.B))
                {
                    btnDonationGreenBox.Text = "Found";
                    btnDonationGreenBox.BackColor = color;
                    Cursor.Position = new Point(218, y);
                    Click();
                    break;
                }


                lblR.Text = color.R.ToString();
                lblG.Text = color.G.ToString();
                lblB.Text = color.B.ToString();
            }

            bool blueFound = false;
            for (int y = 74; y < 487; y++)
            {
                for (int x = 304; x < 669; x+=15)
                {
                    Point blueTroopPixel = new Point(x, y);
                    Cursor.Position = blueTroopPixel;
                    Bitmap pixel = new Bitmap(1, 1);
                    using (Graphics g = Graphics.FromImage(pixel))
                    {
                        g.CopyFromScreen(blueTroopPixel, Point.Empty, new Size(1, 1));
                    }
                    Color color = pixel.GetPixel(0, 0);


                    if (colorHelper.isToleratedBlueTroopBgColorValue("red", color.R) && colorHelper.isToleratedBlueTroopBgColorValue("green", color.G) && colorHelper.isToleratedBlueTroopBgColorValue("blue", color.B))
                    {
                        btnTroopBlueBg.Text = "Found";
                        btnTroopBlueBg.BackColor = color;
                        blueFound = true;
                    }
                    if (blueFound)
                    {
                        break;
                    }

                    lblR.Text = color.R.ToString();
                    lblG.Text = color.G.ToString();
                    lblB.Text = color.B.ToString();
                }
                if (blueFound)
                {
                    break;
                }

            }

        }
    }
}
