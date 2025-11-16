// Author: Dimitar Ventsislavov Kolev
// University: New Bulgarian University
// Faculty Number: F123820

using System;

namespace ShopInventory
{
    /// <summary>
    /// This class represents a desktop computer, which is a type of computer.
    /// </summary>
    public class Desktop : Computer
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Desktop"/> class.
        /// </summary>
        /// <param name="name">The name of the desktop computer.</param>
        /// <param name="price">The price of the desktop computer.</param>
        /// <param name="brand">The brand of the desktop computer.</param>
        /// <param name="cpu">The CPU of the desktop computer.</param>
        /// <param name="ram">The ram of the desktop computer in gigabytes.</param>
        public Desktop(string name, decimal price, string brand, string cpu, int ram)
            : base(name, price, brand, 0, cpu, ram) // Pass 0 for screenSize
        {
        }

        /// <summary>
        /// Returns a string that represents the current desktop computer.
        /// </summary>
        /// <returns>A string that represents the current desktop computer.</returns>
        public override string GetInfo()
        {
            return $"[DESKTOP] {Brand} {Name} ({CPU}, {RAM}GB ram) - {Price:C}";
        }
    }
}
