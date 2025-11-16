// Author: Dimitar Ventsislavov Kolev
// University: New Bulgarian University
// Faculty Number: F123820

using System;

namespace ShopInventory
{
    /// <summary>
    /// This abstract class represents a product.
    /// </summary>
    public abstract class Product
    {
        /// <summary>
        /// Gets or sets the name of the product.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the price of the product.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Gets or sets the brand of the product.
        /// </summary>
        public string Brand { get; set; }

        /// <summary>
        /// Gets or sets the screen size of the product in inches.
        /// </summary>
        public double ScreenSize { get; set; }


        /// <summary>
        /// Initializes a new instance of the <see cref="Product"/> class.
        /// </summary>
        /// <param name="name">The name of the product.</param>
        /// <param name="price">The price of the product.</param>
        /// <param name="brand">The brand of the product.</param>
        /// <param name="screenSize">The screen size of the product in inches.</param>
        public Product(string name, decimal price, string brand, double screenSize)
        {
            Name = name;
            Price = price;
            Brand = brand;
            ScreenSize = screenSize;
        }

        /// <summary>
        /// Returns a string that represents the current product.
        /// </summary>
        /// <returns>A string that represents the current product.</returns>
        public abstract string GetInfo();
    }
}