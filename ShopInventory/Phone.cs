// Author: Dimitar Ventsislavov Kolev
// University: New Bulgarian University
// Faculty Number: F123820

using System;

namespace ShopInventory
{
    /// <summary>
    /// This class represents a phone, which is a type of mobile device.
    /// </summary>
    public class Phone : MobileDevice
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Phone"/> class.
        /// </summary>
        /// <param name="name">The name of the phone.</param>
        /// <param name="price">The price of the phone.</param>
        /// <param name="brand">The brand of the phone.</param>
        /// <param name="screenSize">The screen size of the phone in inches.</param>
        public Phone(string name, decimal price, string brand, double screenSize)
            : base(name, price, brand, screenSize)
        {
        }

        /// <summary>
        /// Returns a string that represents the current phone.
        /// </summary>
        /// <returns>A string that represents the current phone.</returns>
        public override string GetInfo()
        {
            return $"[PHONE] {Brand} {Name} ({ScreenSize}\") - {Price:C}";
        }
    }
}