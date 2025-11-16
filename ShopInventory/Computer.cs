// Author: Dimitar Ventsislavov Kolev
// University: New Bulgarian University
// Faculty Number: F123820

using System;

namespace ShopInventory
{
    /// <summary>
    /// This abstract class represents a computer, which is a type of product.
    /// </summary>
    public abstract class Computer : Product
    {
        /// <summary>
        /// Gets or sets the CPU of the computer.
        /// </summary>
        public string CPU { get; set; }
        /// <summary>
        /// Gets or sets the RAM of the computer in gigabytes.
        /// </summary>
        public int RAM { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Computer"/> class.
        /// </summary>
        /// <param name="name">The name of the computer.</param>
        /// <param name="price">The price of the computer.</param>
        /// <param name="brand">The brand of the computer.</param>
        /// <param name="screenSize">The screen size of the computer in inches.</param>
        /// <param name="cpu">The CPU of the computer.</param>
        /// <param name="ram">The RAM of the computer in gigabytes.</param>
        public Computer(string name, decimal price, string brand, double screenSize, string cpu, int ram)
            : base(name, price, brand, screenSize)
        {
            CPU = cpu;
            RAM = ram;
        }
    }
}