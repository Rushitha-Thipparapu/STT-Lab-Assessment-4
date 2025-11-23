using System;
using System.Windows.Forms;

namespace STT
{
    // Lightweight EventArgs to pass product + express flag


    public partial class Form1 : Form
    {
        // Pipeline events
        public event EventHandler<ShipEventArgs> OrderCreated;
        public event EventHandler OrderRejected;
        public event EventHandler<string> OrderConfirmed;
        public event EventHandler<ShipEventArgs> OrderShipped;

        // track if the last processed order was confirmed successfully
        private bool lastOrderConfirmed = false;

        public Form1()
        {
            InitializeComponent();

            // Subscribe internal pipeline handlers
            OrderCreated += ValidateOrder;
            OrderCreated += DisplayOrderInfo;
            OrderRejected += ShowRejection;
            OrderConfirmed += ShowConfirmation;

            // Optional: prepopulate combo if designer didn't
            if (cmbProduct.Items.Count == 0)
            {
                cmbProduct.Items.AddRange(new string[] { "Laptop", "Mouse", "Keyboard" });
                cmbProduct.SelectedIndex = 0;
            }

            // Note: Designer wires btnProcessOrder_Click and btnShipOrder_Click to the buttons.
        }
        public class ShipEventArgs : EventArgs
        {
            public string Product { get; }
            public bool Express { get; }

            public ShipEventArgs(string product, bool express)
            {
                Product = product;
                Express = express;
            }
        }
        // Designer-generated Click handler for Process Order button
        private void btnProcessOrder_Click(object sender, EventArgs e)
        {
            lastOrderConfirmed = false;
            lblStatus.Text = "Processing...";

            string product = cmbProduct.SelectedItem?.ToString() ?? "";
            bool express = chkExpress.Checked;
            int qty = (int)numQuantity.Value;
            string customer = txtCustomer.Text.Trim();

            // Raise OrderCreated - subscribers ValidateOrder and DisplayOrderInfo will run
            OrderCreated?.Invoke(this, new ShipEventArgs(product, express));
            // ValidateOrder will set lastOrderConfirmed and raise OrderConfirmed if valid
        }

        // Designer-generated Click handler for Ship Order button
        private void btnShipOrder_Click(object sender, EventArgs e)
        {
            if (!lastOrderConfirmed)
            {
                MessageBox.Show("Cannot ship — no confirmed order.", "Ship Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string product = cmbProduct.SelectedItem?.ToString() ?? "";
            bool express = chkExpress.Checked;

            // Ensure NotifyCourier isn't subscribed multiple times
            OrderShipped -= NotifyCourier;
            if (express)
            {
                OrderShipped += NotifyCourier;
            }

           
            OrderShipped += ShowDispatch;

       
            OrderShipped?.Invoke(this, new ShipEventArgs(product, express));

            
            OrderShipped -= ShowDispatch;
            if (express) OrderShipped -= NotifyCourier;
        }

        // ---------------- Pipeline subscribers ----------------

        // Validate the order (basic: quantity > 0)
        private void ValidateOrder(object sender, ShipEventArgs e)
        {
            int qty = (int)numQuantity.Value;
            if (qty > 0)
            {
                lblStatus.Text = "Validated";
                OrderConfirmed?.Invoke(this, txtCustomer.Text.Trim());
                lastOrderConfirmed = true;
            }
            else
            {
                OrderRejected?.Invoke(this, EventArgs.Empty);
                lastOrderConfirmed = false;
            }
        }

        // Show a message box with order details
        private void DisplayOrderInfo(object sender, ShipEventArgs e)
        {
            int qty = (int)numQuantity.Value;
            string customer = txtCustomer.Text.Trim();
            string msg = $"Customer: {customer}\nProduct: {e.Product}\nQty: {qty}\nExpress: {e.Express}";
            MessageBox.Show(msg, "Order Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Update UI for rejected orders
        private void ShowRejection(object sender, EventArgs e)
        {
            lblStatus.Text = "Order Invalid – Please retry";
        }

        // Update UI for confirmed orders
        private void ShowConfirmation(object sender, string customerName)
        {
            lblStatus.Text = $"Order Processed Successfully for {customerName}";
        }

        // Update UI on dispatch
        private void ShowDispatch(object sender, ShipEventArgs e)
        {
            lblStatus.Text = $"Product dispatched: {e.Product}";
        }

        // Notify the courier (only for express shipments)
        private void NotifyCourier(object sender, ShipEventArgs e)
        {
            if (e.Express)
            {
                MessageBox.Show("Express delivery initiated!", "Courier Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
