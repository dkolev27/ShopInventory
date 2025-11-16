// Author: Dimitar Ventsislavov Kolev
// University: New Bulgarian University
// Faculty Number: F123820

using System;

namespace ShopInventory
{
    /// <summary>
    /// This abstract class represents a mobile device, which is a type of product.
    /// </summary>
    public abstract class MobileDevice : Product
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MobileDevice"/> class.
        /// </summary>
        /// <param name="name">The name of the mobile device.</param>
        /// <param name="price">The price of the mobile device.</param>
        /// <param name="brand">The brand of the mobile device.</param>
        /// <param name="screenSize">The screen size of the mobile device in inches.</param>
        public MobileDevice(string name, decimal price, string brand, double screenSize)
            : base(name, price, brand, screenSize)
        {
        }
    }
}