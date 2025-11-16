// Author: Dimitar Ventsislavov Kolev
// University: New Bulgarian University
// Faculty Number: F123820

namespace ShopInventory
{
    /// <summary>
    /// Provides a collection of constant strings used throughout the ShopInventory application.
    /// This centralizes hardcoded strings for easier management and consistency.
    /// </summary>
    public static class StringConstants
    {
        /// <summary>
        /// Represents the label text for screen size input fields.
        /// </summary>
        public const string ScreenIn = "Screen (in):";
        /// <summary>
        /// Represents the label text for CPU input fields.
        /// </summary>
        public const string Cpu = "CPU:";
        /// <summary>
        /// Represents the label text for ram input fields, including units.
        /// </summary>
        public const string RamGb = "RAM (GB):";
        /// <summary>
        /// Error message displayed when name or brand fields are empty.
        /// </summary>
        public const string NameAndBrandEmpty = "Name and Brand fields cannot be empty.";
        /// <summary>
        /// Error message displayed when the CPU field is empty.
        /// </summary>
        public const string CpuEmpty = "CPU field cannot be empty.";
        /// <summary>
        /// Error message displayed for invalid input in specification fields.
        /// </summary>
        public const string InvalidInputForSpecs = "Invalid input for specs.";
        /// <summary>
        /// File filter string for JSON files used in Save/Load dialogs.
        /// </summary>
        public const string JsonFilter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
        /// <summary>
        /// Success message displayed after saving the _inventory.
        /// </summary>
        public const string InventorySaved = "Inventory saved successfully!";
        /// <summary>
        /// Success message displayed after loading the _inventory.
        /// </summary>
        public const string InventoryLoaded = "Inventory loaded successfully!";
    }
}