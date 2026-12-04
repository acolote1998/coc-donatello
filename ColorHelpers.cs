using System.Drawing;

namespace Donatello
{
    internal class ColorHelpers
    {
        public bool IsWithinTolerance(Color current, Color target, int tolerance)
        {
            return Math.Abs(current.R - target.R) <= tolerance
                && Math.Abs(current.G - target.G) <= tolerance
                && Math.Abs(current.B - target.B) <= tolerance;
        }

        public bool isToleratedGreenDonationColorValue(string channel, int currentValue)
        {
            if (channel == "red")
                return (currentValue >= 92 && currentValue <= 122);
            if (channel == "green")
                return (currentValue >= 166 && currentValue <= 196);
            if (channel == "blue")
                return (currentValue >= 31 && currentValue <= 61);
            return false;
        }

        public bool isToleratedElixirDropModalColor(string channel, int currentValue)
        {
            if (channel == "red")
                return (currentValue >= 196 && currentValue <= 226);
            if (channel == "green")
                return (currentValue >= 71 && currentValue <= 101);
            if (channel == "blue")
                return (currentValue >= 184 && currentValue <= 214);
            return false;
        }
    }
}
