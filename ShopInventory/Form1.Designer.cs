// Author: Dimitar Ventsislavov Kolev
// University: New Bulgarian University
// Faculty Number: F123820

namespace ShopInventory
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.rbPhone = new System.Windows.Forms.RadioButton();
            this.rbTablet = new System.Windows.Forms.RadioButton();
            this.rbDesktop = new System.Windows.Forms.RadioButton();
            this.rbLaptop = new System.Windows.Forms.RadioButton();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.lblBrand = new System.Windows.Forms.Label();
            this.txtBrand = new System.Windows.Forms.TextBox();
            this.lblSpec1 = new System.Windows.Forms.Label();
            this.txtSpec1 = new System.Windows.Forms.TextBox();
            this.lblSpec2 = new System.Windows.Forms.Label();
            this.numSpec2 = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.Products = new System.Windows.Forms.ListBox();
            this.lblSpec3 = new System.Windows.Forms.Label();
            this.txtSpec3 = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpec2)).BeginInit();
            this.SuspendLayout();
            // 
            // rbPhone
            // 
            this.rbPhone.AutoSize = true;
            this.rbPhone.Checked = true;
            this.rbPhone.Location = new System.Drawing.Point(12, 12);
            this.rbPhone.Name = "rbPhone";
            this.rbPhone.Size = new System.Drawing.Size(67, 20);
            this.rbPhone.TabIndex = 0;
            this.rbPhone.TabStop = true;
            this.rbPhone.Text = "Phone";
            this.rbPhone.UseVisualStyleBackColor = true;
            this.rbPhone.CheckedChanged += new System.EventHandler(this.rbType_CheckedChanged);
            // 
            // rbTablet
            // 
            this.rbTablet.AutoSize = true;
            this.rbTablet.Location = new System.Drawing.Point(85, 12);
            this.rbTablet.Name = "rbTablet";
            this.rbTablet.Size = new System.Drawing.Size(67, 20);
            this.rbTablet.TabIndex = 1;
            this.rbTablet.Text = "Tablet";
            this.rbTablet.UseVisualStyleBackColor = true;
            this.rbTablet.CheckedChanged += new System.EventHandler(this.rbType_CheckedChanged);
            // 
            // rbDesktop
            // 
            this.rbDesktop.AutoSize = true;
            this.rbDesktop.Location = new System.Drawing.Point(158, 12);
            this.rbDesktop.Name = "rbDesktop";
            this.rbDesktop.Size = new System.Drawing.Size(79, 20);
            this.rbDesktop.TabIndex = 2;
            this.rbDesktop.Text = "Desktop";
            this.rbDesktop.UseVisualStyleBackColor = true;
            this.rbDesktop.CheckedChanged += new System.EventHandler(this.rbType_CheckedChanged);
            // 
            // rbLaptop
            // 
            this.rbLaptop.AutoSize = true;
            this.rbLaptop.Location = new System.Drawing.Point(242, 12);
            this.rbLaptop.Name = "rbLaptop";
            this.rbLaptop.Size = new System.Drawing.Size(70, 20);
            this.rbLaptop.TabIndex = 3;
            this.rbLaptop.Text = "Laptop";
            this.rbLaptop.UseVisualStyleBackColor = true;
            this.rbLaptop.CheckedChanged += new System.EventHandler(this.rbType_CheckedChanged);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(12, 50);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(44, 16);
            this.lblName.TabIndex = 4;
            this.lblName.Text = "Name";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(12, 69);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(132, 22);
            this.txtName.TabIndex = 5;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(12, 100);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(38, 16);
            this.lblPrice.TabIndex = 6;
            this.lblPrice.Text = "Price";
            // 
            // numPrice
            // 
            this.numPrice.DecimalPlaces = 2;
            this.numPrice.Location = new System.Drawing.Point(12, 119);
            this.numPrice.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numPrice.Name = "numPrice";
            this.numPrice.Size = new System.Drawing.Size(132, 22);
            this.numPrice.TabIndex = 7;
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Location = new System.Drawing.Point(12, 155);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(43, 16);
            this.lblBrand.TabIndex = 8;
            this.lblBrand.Text = "Brand";
            // 
            // txtBrand
            // 
            this.txtBrand.Location = new System.Drawing.Point(12, 174);
            this.txtBrand.Name = "txtBrand";
            this.txtBrand.Size = new System.Drawing.Size(132, 22);
            this.txtBrand.TabIndex = 9;
            // 
            // lblSpec1
            // 
            this.lblSpec1.AutoSize = true;
            this.lblSpec1.Location = new System.Drawing.Point(12, 210);
            this.lblSpec1.Name = "lblSpec1";
            this.lblSpec1.Size = new System.Drawing.Size(79, 16);
            this.lblSpec1.TabIndex = 10;
            this.lblSpec1.Text = "Screen Size";
            // 
            // txtSpec1
            // 
            this.txtSpec1.Location = new System.Drawing.Point(12, 229);
            this.txtSpec1.Name = "txtSpec1";
            this.txtSpec1.Size = new System.Drawing.Size(132, 22);
            this.txtSpec1.TabIndex = 11;
            // 
            // lblSpec2
            // 
            this.lblSpec2.AutoSize = true;
            this.lblSpec2.Location = new System.Drawing.Point(12, 265);
            this.lblSpec2.Name = "lblSpec2";
            this.lblSpec2.Size = new System.Drawing.Size(37, 16);
            this.lblSpec2.TabIndex = 12;
            this.lblSpec2.Text = "ram";
            // 
            // numSpec2
            // 
            this.numSpec2.Location = new System.Drawing.Point(12, 284);
            this.numSpec2.Maximum = new decimal(new int[] {
            256,
            0,
            0,
            0});
            this.numSpec2.Name = "numSpec2";
            this.numSpec2.Size = new System.Drawing.Size(132, 22);
            this.numSpec2.TabIndex = 13;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(12, 415);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(132, 33);
            this.btnAdd.TabIndex = 14;
            this.btnAdd.Text = "Add Product";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(12, 463);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(132, 33);
            this.btnDelete.TabIndex = 15;
            this.btnDelete.Text = "Delete Selected";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(672, 463);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(132, 33);
            this.btnExit.TabIndex = 16;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Products
            // 
            this.Products.AccessibleDescription = "";
            this.Products.AccessibleName = "";
            this.Products.FormattingEnabled = true;
            this.Products.HorizontalScrollbar = true;
            this.Products.ItemHeight = 16;
            this.Products.Location = new System.Drawing.Point(158, 50);
            this.Products.Name = "Products";
            this.Products.Size = new System.Drawing.Size(646, 372);
            this.Products.TabIndex = 17;
            // 
            // lblSpec3
            // 
            this.lblSpec3.AutoSize = true;
            this.lblSpec3.Location = new System.Drawing.Point(12, 320);
            this.lblSpec3.Name = "lblSpec3";
            this.lblSpec3.Size = new System.Drawing.Size(79, 16);
            this.lblSpec3.TabIndex = 18;
            this.lblSpec3.Text = "Screen Size";
            // 
            // txtSpec3
            // 
            this.txtSpec3.Location = new System.Drawing.Point(12, 339);
            this.txtSpec3.Name = "txtSpec3";
            this.txtSpec3.Size = new System.Drawing.Size(132, 22);
            this.txtSpec3.TabIndex = 19;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(198, 463);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(132, 33);
            this.btnSave.TabIndex = 20;
            this.btnSave.Text = "Save Inventory";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(347, 463);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(132, 33);
            this.btnLoad.TabIndex = 21;
            this.btnLoad.Text = "Load Inventory";
            this.btnLoad.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 533);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtSpec3);
            this.Controls.Add(this.lblSpec3);
            this.Controls.Add(this.Products);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.numSpec2);
            this.Controls.Add(this.lblSpec2);
            this.Controls.Add(this.txtSpec1);
            this.Controls.Add(this.lblSpec1);
            this.Controls.Add(this.txtBrand);
            this.Controls.Add(this.lblBrand);
            this.Controls.Add(this.numPrice);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.rbLaptop);
            this.Controls.Add(this.rbDesktop);
            this.Controls.Add(this.rbTablet);
            this.Controls.Add(this.rbPhone);
            this.Name = "Form1";
            this.Text = "Tech Shop Inventory";
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpec2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton rbPhone;
        private System.Windows.Forms.RadioButton rbTablet;
        private System.Windows.Forms.RadioButton rbDesktop;
        private System.Windows.Forms.RadioButton rbLaptop;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.TextBox txtBrand;
        private System.Windows.Forms.Label lblSpec1;
        private System.Windows.Forms.TextBox txtSpec1;
        private System.Windows.Forms.Label lblSpec2;
        private System.Windows.Forms.NumericUpDown numSpec2;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.ListBox Products;
        private System.Windows.Forms.Label lblSpec3;
        private System.Windows.Forms.TextBox txtSpec3;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLoad;
    }
}