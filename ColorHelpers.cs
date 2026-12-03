using System;
using System.Collections.Generic;
using System.Text;

namespace Donatello
{
    internal class ColorHelpers
    {
        public bool isToleratedGreenDonationColorValue(string channel,int currentValue)
        {
            if (channel == "red")
                return (currentValue >= 92 && currentValue <= 122);
            if (channel == "green")
                return (currentValue >= 166 && currentValue <= 196);
            if (channel == "blue")
                return (currentValue >= 31 && currentValue <= 61);
            return false;
        }

        public bool isToleratedGrayTopDonationModalColor(string channel, int currentValue)
        {
            if (channel == "red")
                return (currentValue >= 119 && currentValue <= 149);
            if (channel == "green")
                return (currentValue >= 106 && currentValue <= 136);
            if (channel == "blue")
                return (currentValue >= 100 && currentValue <= 130);
            return false;
        }

        public bool isToleratedElixirDropModalColor(string channel, int currentValue)
        {
            if (channel == "red")
                return (currentValue >= 196 && currentValue <= 226);
            if (channel == "green")
                return (currentValue >= 71&& currentValue <= 101);
            if (channel == "blue")
                return (currentValue >= 184 && currentValue <= 214);
            return false;
        }
    }
}
