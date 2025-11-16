// Author: Dimitar Ventsislavov Kolev
// University: New Bulgarian University
// Faculty Number: F123820

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace ShopInventory
{
    /// <summary>
    /// This is the main form for the application.
    /// </summary>
    public partial class Form1 : Form
    {
        // The main list of products in the _inventory.
        private List<Product> _inventory = new List<Product>();

        // JSON settings for serialization and deserialization.
        private JsonSerializerSettings _jsonSettings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Objects };


        /// <summary>
        /// Initializes a new instance of the <see cref="Form1"/> class.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            rbType_CheckedChanged(null, null);
            btnSave.Click += btnSave_Click;
            btnLoad.Click += btnLoad_Click;
        }

        /// <summary>
        /// Handles the CheckedChanged event of the rbType control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void rbType_CheckedChanged(object sender, EventArgs e)
        {
            // Hide all dynamic fields initially
            lblSpec1.Visible = false;
            txtSpec1.Visible = false;
            lblSpec2.Visible = false;
            numSpec2.Visible = false;
            lblSpec3.Visible = false;
            txtSpec3.Visible = false;

            if (rbPhone.Checked || rbTablet.Checked)
            {
                lblSpec1.Text = StringConstants.ScreenIn;
                lblSpec1.Visible = true;
                txtSpec1.Visible = true;
            }
            else if (rbDesktop.Checked)
            {
                lblSpec1.Text = StringConstants.Cpu;
                lblSpec2.Text = StringConstants.RamGb;
                lblSpec1.Visible = true;
                txtSpec1.Visible = true;
                lblSpec2.Visible = true;
                numSpec2.Visible = true;
            }
            else if (rbLaptop.Checked)
            {
                lblSpec1.Text = StringConstants.Cpu;
                lblSpec2.Text = StringConstants.RamGb;
                lblSpec3.Text = StringConstants.ScreenIn;
                lblSpec1.Visible = true;
                txtSpec1.Visible = true;
                lblSpec2.Visible = true;
                numSpec2.Visible = true;
                lblSpec3.Visible = true;
                txtSpec3.Visible = true;
            }
        }

        /// <summary>
        /// Handles the Click event of the btnAdd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string brand = txtBrand.Text;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(brand))
            {
                MessageBox.Show(StringConstants.NameAndBrandEmpty);
                return;
            }

            try
            {
                decimal price = numPrice.Value;
                Product newProduct = null;

                if (rbPhone.Checked)
                {
                    if (double.TryParse(txtSpec1.Text, out double screenSize))
                    {
                        newProduct = new Phone(name, price, brand, screenSize);
                    }
                    else
                    {
                        throw new FormatException();
                    }
                }
                else if (rbTablet.Checked)
                {
                    if (double.TryParse(txtSpec1.Text, out double screenSize))
                    {
                        newProduct = new Tablet(name, price, brand, screenSize);
                    }
                    else
                    {
                        throw new FormatException();
                    }
                }
                else if (rbDesktop.Checked)
                {
                    string cpu = txtSpec1.Text;
                    if (string.IsNullOrWhiteSpace(cpu))
                    {
                        MessageBox.Show(StringConstants.CpuEmpty);
                        return;
                    }
                    int ram = (int)numSpec2.Value;
                    newProduct = new Desktop(name, price, brand, cpu, ram);
                }
                else if (rbLaptop.Checked)
                {
                    string cpu = txtSpec1.Text;
                    if (string.IsNullOrWhiteSpace(cpu))
                    {
                        MessageBox.Show(StringConstants.CpuEmpty);
                        return;
                    }
                    int ram = (int)numSpec2.Value;
                    if (double.TryParse(txtSpec3.Text, out double screenSize))
                    {
                        newProduct = new Laptop(name, price, brand, cpu, ram, screenSize);
                    }
                    else
                    {
                        throw new FormatException();
                    }
                }

                if (newProduct != null)
                {
                    _inventory.Add(newProduct);
                    UpdateList();
                    ClearInputs(); // Call ClearInputs after adding
                }
            }
            catch (FormatException)
            {
                MessageBox.Show(StringConstants.InvalidInputForSpecs);
            }
        }

        /// <summary>
        /// Clears all the input fields.
        /// </summary>
        private void ClearInputs()
        {
            txtName.Text = "";
            numPrice.Value = 0;
            txtBrand.Text = "";
            txtSpec1.Text = "";
            numSpec2.Value = 0;
            txtSpec3.Text = "";
            rbPhone.Checked = true; // Reset to default selection
        }

        /// <summary>
        /// Updates the list box with the current inventory.
        /// </summary>
        private void UpdateList()
        {
            Products.Items.Clear();
            foreach (var item in _inventory)
            {
                Products.Items.Add(item.GetInfo());
            }
        }

        /// <summary>
        /// Handles the Click event of the btnDelete control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            int selectedIndex = Products.SelectedIndex;
            if (selectedIndex != -1)
            {
                _inventory.RemoveAt(selectedIndex);
                UpdateList();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnExit control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = StringConstants.JsonFilter;
                saveFileDialog.FilterIndex = 1;
                saveFileDialog.RestoreDirectory = true;

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string json = JsonConvert.SerializeObject(_inventory, Formatting.Indented, _jsonSettings);
                    File.WriteAllText(saveFileDialog.FileName, json);
                    MessageBox.Show(StringConstants.InventorySaved);
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnLoad control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = StringConstants.JsonFilter;
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string json = File.ReadAllText(openFileDialog.FileName);
                    _inventory = JsonConvert.DeserializeObject<List<Product>>(json, _jsonSettings);
                    UpdateList();
                    MessageBox.Show(StringConstants.InventoryLoaded);
                }
            }
        }
    }
}