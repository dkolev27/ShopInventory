// Author: Dimitar Ventsislavov Kolev
// University: New Bulgarian University
// Faculty Number: F123820

using System;

namespace ShopInventory
{
    /// <summary>
    /// This class represents a laptop, which is a type of computer.
    /// </summary>
    public class Laptop : Computer
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Laptop"/> class.
        /// </summary>
        /// <param name="name">The name of the laptop.</param>
        /// <param name="price">The price of the laptop.</param>
        /// <param name="brand">The brand of the laptop.</param>
        /// <param name="cpu">The CPU of the laptop.</param>
        /// <param name="ram">The ram of the laptop in gigabytes.</param>
        /// <param name="screenSize">The screen size of the laptop in inches.</param>
        public Laptop(string name, decimal price, string brand, string cpu, int ram, double screenSize)
            : base(name, price, brand, screenSize, cpu, ram)
        {
        }

        /// <summary>
        /// Returns a string that represents the current laptop.
        /// </summary>
        /// <returns>A string that represents the current laptop.</returns>
        public override string GetInfo()
        {
            return $"[LAPTOP] {Brand} {Name} ({ScreenSize}\", {CPU}, {RAM}GB ram) - {Price:C}";
        }
    }
}