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

        public bool isToleratedBlueTroopBgColorValue(string channel, int currentValue)
        {
            if (channel == "red")
                return (currentValue >= 47 && currentValue <= 77);
            if (channel == "green")
                return (currentValue >= 107 && currentValue <= 137);
            if (channel == "blue")
                return (currentValue >= 171 && currentValue <= 201);
            return false;
        }
    }
}
