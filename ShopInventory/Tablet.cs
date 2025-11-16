// Author: Dimitar Ventsislavov Kolev
// University: New Bulgarian University
// Faculty Number: F123820

using System;

namespace ShopInventory
{
    /// <summary>
    /// This class represents a tablet, which is a type of mobile device.
    /// </summary>
    public class Tablet : MobileDevice
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Tablet"/> class.
        /// </summary>
        /// <param name="name">The name of the tablet.</param>
        /// <param name="price">The price of the tablet.</param>
        /// <param name="brand">The brand of the tablet.</param>
        /// <param name="screenSize">The screen size of the tablet in inches.</param>
        public Tablet(string name, decimal price, string brand, double screenSize)
            : base(name, price, brand, screenSize)
        {
        }

        /// <summary>
        /// Returns a string that represents the current tablet.
        /// </summary>
        /// <returns>A string that represents the current tablet.</returns>
        public override string GetInfo()
        {
            return $"[TABLET] {Brand} {Name} ({ScreenSize}\") - {Price:C}";
        }
    }
}