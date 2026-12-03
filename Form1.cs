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

        private static Color CapturePixel(Graphics screenCapture, Bitmap pixel, Point location)
        {
            screenCapture.CopyFromScreen(location, Point.Empty, new Size(1, 1));
            return pixel.GetPixel(0, 0);
        }

        private static bool IsDonationModalColor(ColorHelpers colorHelper, Color color)
        {
            return colorHelper.isToleratedElixirDropModalColor("red", color.R)
                && colorHelper.isToleratedElixirDropModalColor("green", color.G)
                && colorHelper.isToleratedElixirDropModalColor("blue", color.B);
        }

        private void UpdateColorLabels(Color color)
        {
            lblR.Text = color.R.ToString();
            lblG.Text = color.G.ToString();
            lblB.Text = color.B.ToString();
        }

        private bool TryFindNearbyModalReference(
            ref Point modalReferencePixel,
            ColorHelpers colorHelper,
            Graphics screenCapture,
            Bitmap pixel)
        {
            Rectangle referenceScreenBounds = Screen.FromPoint(modalReferencePixel).Bounds;

            for (int distance = 1; distance <= 15; distance++)
            {
                for (int direction = -1; direction <= 1; direction += 2)
                {
                    int candidateY = modalReferencePixel.Y + distance * direction;
                    Point candidatePixel = new Point(modalReferencePixel.X, candidateY);
                    if (!referenceScreenBounds.Contains(candidatePixel))
                    {
                        continue;
                    }

                    Color candidateColor = CapturePixel(screenCapture, pixel, candidatePixel);
                    UpdateColorLabels(candidateColor);

                    if (IsDonationModalColor(colorHelper, candidateColor))
                    {
                        modalReferencePixel = candidatePixel;
                        Cursor.Position = candidatePixel;
                        btnDonationModalElixirDrop.BackColor = candidateColor;
                        return true;
                    }
                }
            }

            return false;
        }

        private bool DonateSlots(
            Point[] troopSlots,
            int attemptsPerSlot,
            ref Point modalReferencePixel,
            ColorHelpers colorHelper,
            Graphics screenCapture,
            Bitmap pixel)
        {
            foreach (Point troopSlot in troopSlots)
            {
                for (int attempt = 0; attempt < attemptsPerSlot; attempt++)
                {
                    Cursor.Position = troopSlot;
                    Thread.Sleep(200);
                    Click();

                    Cursor.Position = modalReferencePixel;
                    Color currentModalPixelColor = CapturePixel(screenCapture, pixel, modalReferencePixel);
                    UpdateColorLabels(currentModalPixelColor);

                    if (!IsDonationModalColor(colorHelper, currentModalPixelColor))
                    {
                        // Allow one frame for the game UI to finish repainting after the click.
                        Thread.Sleep(100);
                        currentModalPixelColor = CapturePixel(screenCapture, pixel, modalReferencePixel);
                        UpdateColorLabels(currentModalPixelColor);

                        if (!IsDonationModalColor(colorHelper, currentModalPixelColor))
                        {
                            if (!TryFindNearbyModalReference(
                                ref modalReferencePixel,
                                colorHelper,
                                screenCapture,
                                pixel))
                            {
                                return false;
                            }
                        }
                    }
                }
            }

            return true;
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            ColorHelpers colorHelper = new ColorHelpers();
            using Bitmap pixel = new Bitmap(1, 1);
            using Graphics screenCapture = Graphics.FromImage(pixel);
            Point? modalReferencePixel = null;

            for (int y = 74; y < 487; y++)
            {
                Point donationButtonPixel = new Point(218, y);
                Cursor.Position = donationButtonPixel;
                Color currentPixelColor = CapturePixel(screenCapture, pixel, donationButtonPixel);
                UpdateColorLabels(currentPixelColor);

                if (colorHelper.isToleratedGreenDonationColorValue("red", currentPixelColor.R)
                    && colorHelper.isToleratedGreenDonationColorValue("green", currentPixelColor.G)
                    && colorHelper.isToleratedGreenDonationColorValue("blue", currentPixelColor.B))
                {
                    btnDonationGreenBox.Text = "Found";
                    btnDonationGreenBox.BackColor = currentPixelColor;
                    Cursor.Position = donationButtonPixel;
                    Click();
                    break;
                }
            }

            for (int y = 35; y < 505; y++)
            {
                Point potentialModalReferencePixel = new Point(512, y);
                Cursor.Position = potentialModalReferencePixel;
                Color currentPixelColor = CapturePixel(screenCapture, pixel, potentialModalReferencePixel);
                UpdateColorLabels(currentPixelColor);

                if (!IsDonationModalColor(colorHelper, currentPixelColor))
                {
                    continue;
                }

                modalReferencePixel = potentialModalReferencePixel;
                btnDonationModalElixirDrop.Text = "Found";
                btnDonationModalElixirDrop.BackColor = currentPixelColor;
                break;
            }

            if (modalReferencePixel is not Point referencePixel)
            {
                MessageBox.Show(
                    this,
                    "Scan detenido: no se detectó el Donation Modal.",
                    "Donatello",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int troopRowY = referencePixel.Y + 80;
            Point activeModalReferencePixel = referencePixel;
            Point[] troopSlots = new Point[14];
            for (int slotIndex = 0; slotIndex < troopSlots.Length; slotIndex++)
            {
                int column = slotIndex % 7;
                int row = slotIndex / 7;
                troopSlots[slotIndex] = new Point(321 + column * 53, troopRowY + row * 64);
            }

            int spellRowY = referencePixel.Y + 236;
            Point[] spellSlots = new Point[7];
            for (int slotIndex = 0; slotIndex < spellSlots.Length; slotIndex++)
            {
                spellSlots[slotIndex] = new Point(321 + slotIndex * 51, spellRowY);
            }

            bool isDonationModalOpen = true;
            for (int flow = 0; flow < 5 && isDonationModalOpen; flow++)
            {
                for (int page = 0; page < 5 && isDonationModalOpen; page++)
                {
                    isDonationModalOpen = DonateSlots(
                        troopSlots,
                        2,
                        ref activeModalReferencePixel,
                        colorHelper,
                        screenCapture,
                        pixel);

                    if (isDonationModalOpen && page < 4)
                    {
                        // Arrastrar a la izquierda desplaza la lista hacia la siguiente página.
                        Cursor.Position = troopSlots[^1];
                        Drag(365, "left");
                        Thread.Sleep(200);
                    }
                }

                for (int page = 0; page < 3 && isDonationModalOpen; page++)
                {
                    isDonationModalOpen = DonateSlots(
                        spellSlots,
                        1,
                        ref activeModalReferencePixel,
                        colorHelper,
                        screenCapture,
                        pixel);

                    if (isDonationModalOpen && page < 2)
                    {
                        Cursor.Position = spellSlots[^1];
                        Drag(365, "left");
                        Thread.Sleep(200);
                    }
                }
            }

            if (!isDonationModalOpen)
            {
                btnScan.Text = "Scan completo";
                MessageBox.Show(
                    this,
                    "Scan finalizado correctamente: se completaron los 5 flows de tropas y spells.",
                    "Donatello",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }
        }
    }
}
