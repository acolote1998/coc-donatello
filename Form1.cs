using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;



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

        // DRAG FUNCTION
        void Drag(int pixels, string direction)
        {
            int startX = Cursor.Position.X;
            int startY = Cursor.Position.Y;

            int endX = startX;
            int endY = startY;

            switch (direction.ToLower())
            {
                case "up": endY -= pixels; break;
                case "down": endY += pixels; break;
                case "left": endX -= pixels; break;
                case "right": endX += pixels; break;
                default: return;
            }

            int steps = 60;
            int totalDuration = 600;

            mouse_event(LEFTDOWN, 0, 0, 0, UIntPtr.Zero);

            for (int i = 1; i <= steps; i++)
            {
                int currentX = startX + (endX - startX) * i / steps;
                int currentY = startY + (endY - startY) * i / steps;

                Cursor.Position = new Point(currentX, currentY);

                Thread.Sleep(totalDuration / steps);
            }

            // Pequeña pausa al llegar al destino
            Thread.Sleep(150);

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

            bool modalFound = false;
            for (int y = 35; y < 505; y++)
            {

                    Point donationModalElixirDropPixel = new Point(512, y);
                    Cursor.Position = donationModalElixirDropPixel;
                    Bitmap pixel = new Bitmap(1, 1);
                    using (Graphics g = Graphics.FromImage(pixel))
                    {
                        g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                    }
                    Color color = pixel.GetPixel(0, 0);


                    if (colorHelper.isToleratedElixirDropModalColor("red", color.R) && colorHelper.isToleratedElixirDropModalColor("green", color.G) && colorHelper.isToleratedElixirDropModalColor("blue", color.B))
                    {
                        btnDonationModalElixirDrop.Text = "Found";
                    btnDonationModalElixirDrop.BackColor = color;
                        modalFound = true;
                    }
                    if (modalFound)
                    {
                        int firstTroopY = Cursor.Position.Y + 80;
                        int firstTroopX = 321;

                        int secondTroopX = firstTroopX + 53;
                        int secondTroopY = firstTroopY;

                        int thirdTroopX = secondTroopX + 53;
                        int thirdTroopY = firstTroopY;

                        int fourthTroopX = thirdTroopX + 53;
                        int fourthTroopY = firstTroopY;

                        int fifthTroopX = fourthTroopX + 53;
                        int fifthTroopY = firstTroopY;

                        int sixthTroopX = fifthTroopX + 53;
                        int sixthTroopY = firstTroopY;

                        int seventhTroopX = sixthTroopX + 53;
                        int seventhTroopY = firstTroopY;

                        int eighthTroopX = firstTroopX;
                        int eighthTroopY = firstTroopY + 64;

                        int ninthTroopX = eighthTroopX + 53;
                        int ninthTroopY = eighthTroopY;

                        int tenthTroopX = ninthTroopX + 53;
                        int tenthTroopY = eighthTroopY;

                        int eleventhTroopX = tenthTroopX + 53;
                        int eleventhTroopY = eighthTroopY;

                        int twelfthTroopX = eleventhTroopX + 53;
                        int twelfthTroopY = eighthTroopY;

                        int thirteenthTroopX = twelfthTroopX + 53;
                        int thirteenthTroopY = eighthTroopY;

                        int fourteenthTroopX = thirteenthTroopX + 53;
                        int fourteenthTroopY = eighthTroopY;

                    for (int j = 0; j < 5; j++)
                    {
                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {

                                Cursor.Position = new Point(firstTroopX, firstTroopY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }

                        }



                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {


                                Cursor.Position = new Point(secondTroopX, secondTroopY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }

                        }

                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {



                                Cursor.Position = new Point(thirdTroopX, thirdTroopY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }

                        }
                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {

                                Cursor.Position = new Point(fourthTroopX, fourthTroopY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }

                        }
                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {

                                Cursor.Position = new Point(fifthTroopX, fifthTroopY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }

                        }
                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {

                                Cursor.Position = new Point(sixthTroopX, sixthTroopY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }

                        }


                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {

                                Cursor.Position = new Point(seventhTroopX, seventhTroopY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }

                        }

                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {

                                Cursor.Position = new Point(eighthTroopX, eighthTroopY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }

                        }


                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {

                                Cursor.Position = new Point(ninthTroopX, ninthTroopY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }

                        }
                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {

                                Cursor.Position = new Point(tenthTroopX, tenthTroopY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }

                        }

                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {

                                Cursor.Position = new Point(eleventhTroopX, eleventhTroopY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }

                        }

                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {

                                Cursor.Position = new Point(twelfthTroopX, twelfthTroopY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }

                        }
                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {

                                Cursor.Position = new Point(thirteenthTroopX, thirteenthTroopY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }

                        }
                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {

                                Cursor.Position = new Point(fourteenthTroopX, fourteenthTroopY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }

                        }

                        //Esto scrollea una pagina de tropas entera
                        Drag(365, "left");
                        Thread.Sleep(200);
                    }


                        int firstSpellY = y + 236;
                        int firstSpellX = 321;

                        int secondSpellX = firstSpellX + 51;
                        int secondSpellY = firstSpellY;

                        int thirdSpellX = secondSpellX + 51;
                        int thirdSpellY = firstSpellY;

                        int fourthSpellX = thirdSpellX + 51;
                        int fourthSpellY = firstSpellY;

                        int fifthSpellX = fourthSpellX + 51;
                        int fifthSpellY = firstSpellY;

                        int sixthSpellX = fifthSpellX + 51;
                        int sixthSpellY = firstSpellY;

                        int seventhSpellX = sixthSpellX + 51;
                        int seventhSpellY = firstSpellY;

                    for (int j = 0; j < 3; j++)
                    {
                        
                    

                        for (int i = 0; i < 15; i++)
                        {
                            while(modalFound)
                            { 
                                Cursor.Position = new Point(firstSpellX, firstSpellY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }
                        }

                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {
                                Cursor.Position = new Point(secondSpellX, secondSpellY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }
                        }

                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {
                                Cursor.Position = new Point(thirdSpellX, thirdSpellY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }
                        }


                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {
                                Cursor.Position = new Point(fourthSpellX, fourthSpellY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }
                        }


                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {
                                Cursor.Position = new Point(fifthSpellX, fifthSpellY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }
                        }
                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {
                                Cursor.Position = new Point(sixthSpellX, sixthSpellY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }
                        }

                        for (int i = 0; i < 15; i++)
                        {
                            while (modalFound)
                            {
                                Cursor.Position = new Point(seventhSpellX, seventhSpellY);
                                Thread.Sleep(200);
                                Click();

                                Cursor.Position = donationModalElixirDropPixel;
                                Bitmap temporaryPixel = new Bitmap(1, 1);
                                using (Graphics g = Graphics.FromImage(temporaryPixel))
                                {
                                    g.CopyFromScreen(donationModalElixirDropPixel, Point.Empty, new Size(1, 1));
                                }
                                Color potentialElixirPixelColor = temporaryPixel.GetPixel(0, 0);


                                if (!colorHelper.isToleratedElixirDropModalColor("red", potentialElixirPixelColor.R) || !colorHelper.isToleratedElixirDropModalColor("green", potentialElixirPixelColor.G) || !colorHelper.isToleratedElixirDropModalColor("blue", potentialElixirPixelColor.B))
                                {
                                    modalFound = false;
                                    break;
                                }
                            }
                        }

                        //Esto scrollea una pagina de tropas entera
                        Drag(365, "left");
                        Thread.Sleep(200);
                    }

                    if (!modalFound)
                    {
                        btnScan.Text = "'Fully Donated'";
                        break;
                    }
                }

                    lblR.Text = color.R.ToString();
                    lblG.Text = color.G.ToString();
                    lblB.Text = color.B.ToString();


            }

        }
    }
}
