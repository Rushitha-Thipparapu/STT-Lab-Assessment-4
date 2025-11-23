namespace STT
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCustomer = new Label();
            txtCustomer = new TextBox();
            lblProduct = new Label();
            cmbProduct = new ComboBox();
            lblQty = new Label();
            numQuantity = new NumericUpDown();
            chkExpress = new CheckBox();
            btnProcessOrder = new Button();
            btnShipOrder = new Button();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            SuspendLayout();
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(20, 20);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(75, 20);
            lblCustomer.TabIndex = 0;
            lblCustomer.Text = "Customer:";
            // 
            // txtCustomer
            // 
            txtCustomer.Location = new Point(100, 18);
            txtCustomer.MaximumSize = new Size(300, 0);
            txtCustomer.Name = "txtCustomer";
            txtCustomer.Size = new Size(300, 27);
            txtCustomer.TabIndex = 1;
            // 
            // lblProduct
            // 
            lblProduct.AutoSize = true;
            lblProduct.Location = new Point(20, 60);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(63, 20);
            lblProduct.TabIndex = 2;
            lblProduct.Text = "Product:";
            // 
            // cmbProduct
            // 
            cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduct.FormattingEnabled = true;
            cmbProduct.Items.AddRange(new object[] { "Laptop", "Mouse", "Keyboard" });
            cmbProduct.Location = new Point(100, 58);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(151, 28);
            cmbProduct.TabIndex = 3;
            // 
            // lblQty
            // 
            lblQty.AutoSize = true;
            lblQty.Location = new Point(320, 60);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(68, 20);
            lblQty.TabIndex = 4;
            lblQty.Text = "Quantity:";
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(395, 58);
            numQuantity.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(150, 27);
            numQuantity.TabIndex = 5;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // chkExpress
            // 
            chkExpress.AutoSize = true;
            chkExpress.Location = new Point(100, 100);
            chkExpress.Name = "chkExpress";
            chkExpress.Size = new Size(80, 24);
            chkExpress.TabIndex = 6;
            chkExpress.Text = "Express";
            chkExpress.UseVisualStyleBackColor = true;
            // 
            // btnProcessOrder
            // 
            btnProcessOrder.Location = new Point(100, 150);
            btnProcessOrder.Name = "btnProcessOrder";
            btnProcessOrder.Size = new Size(94, 29);
            btnProcessOrder.TabIndex = 7;
            btnProcessOrder.Text = "Process Order";
            btnProcessOrder.UseVisualStyleBackColor = true;
            btnProcessOrder.Click += btnProcessOrder_Click;
            // 
            // btnShipOrder
            // 
            btnShipOrder.Location = new Point(260, 150);
            btnShipOrder.Name = "btnShipOrder";
            btnShipOrder.Size = new Size(94, 29);
            btnShipOrder.TabIndex = 8;
            btnShipOrder.Text = "Ship Order";
            btnShipOrder.UseVisualStyleBackColor = true;
            btnShipOrder.Click += btnShipOrder_Click;
            // 
            // lblStatus
            // 
            lblStatus.BorderStyle = BorderStyle.FixedSingle;
            lblStatus.Location = new Point(20, 220);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(460, 35);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "Ready";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(911, 450);
            Controls.Add(lblStatus);
            Controls.Add(btnShipOrder);
            Controls.Add(btnProcessOrder);
            Controls.Add(chkExpress);
            Controls.Add(numQuantity);
            Controls.Add(lblQty);
            Controls.Add(cmbProduct);
            Controls.Add(lblProduct);
            Controls.Add(txtCustomer);
            Controls.Add(lblCustomer);
            Name = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCustomer;
        private TextBox txtCustomer;
        private Label lblProduct;
        private ComboBox cmbProduct;
        private Label lblQty;
        private NumericUpDown numQuantity;
        private CheckBox chkExpress;
        private Button btnProcessOrder;
        private Button btnShipOrder;
        private Label lblStatus;
    }
}
