
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CampusCoffeeOrder
{
    public partial class OrderForm : Form
    {
        private Label lblHeading;
        private Label lblSubtitle;
        private Label lblStatus;

        private TextBox txtCustomerName;
        private ComboBox cmbDrink;
        private NumericUpDown numQuantity;

        private Button btnCreateOrder;
        private Button btnViewReceipt;
        private Button btnExit;

        private ListBox lstOrderHistory;

        private CoffeeOrder currentOrder;
        private List<CoffeeOrder> orders = new List<CoffeeOrder>();

        private Color coffeeBrown = Color.FromArgb(75, 45, 30);
        private Color caramel = Color.FromArgb(174, 117, 72);
        private Color cream = Color.FromArgb(250, 247, 241);

        public OrderForm()
        {
            InitializeComponent();
            InitializeOrderForm();
        }

        private void InitializeOrderForm()
        {
            Text = "Campus Coffee | Order System";
            ClientSize = new Size(1000, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = cream;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 10);

            // Header
            Panel header = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1000, 125),
                BackColor = coffeeBrown
            };

            lblHeading = new Label
            {
                Text = "CAMPUS COFFEE",
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(40, 25),
                Size = new Size(920, 45),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblSubtitle = new Label
            {
                Text = "GOOD COFFEE. GREAT CAMPUS MOMENTS.",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(230, 204, 177),
                Location = new Point(40, 76),
                Size = new Size(920, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            header.Controls.Add(lblHeading);
            header.Controls.Add(lblSubtitle);

            // Order panel
            Panel orderPanel = new Panel
            {
                Location = new Point(35, 155),
                Size = new Size(545, 490),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblOrderTitle = new Label
            {
                Text = "Place Your Order",
                Font = new Font("Segoe UI", 19, FontStyle.Bold),
                ForeColor = coffeeBrown,
                Location = new Point(35, 25),
                Size = new Size(470, 40)
            };

            Label lblInstruction = new Label
            {
                Text = "Enter your details and choose your favourite drink.",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Location = new Point(35, 68),
                Size = new Size(470, 25)
            };

            // Customer name
            Label lblCustomer = new Label
            {
                Text = "CUSTOMER NAME",
                Location = new Point(35, 120),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = coffeeBrown
            };

            txtCustomerName = new TextBox
            {
                Location = new Point(35, 150),
                Size = new Size(470, 35),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Drink selection
            Label lblDrink = new Label
            {
                Text = "CHOOSE YOUR DRINK",
                Location = new Point(35, 205),
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = coffeeBrown
            };

            cmbDrink = new ComboBox
            {
                Location = new Point(35, 235),
                Size = new Size(285, 35),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };

            cmbDrink.Items.AddRange(new string[]
            {
                "Espresso",
                "Double Espresso",
                "Americano",
                "Cappuccino",
                "Latte",
                "Vanilla Latte",
                "Caramel Latte",
                "Mocha",
                "Flat White",
                "Macchiato",
                "Cortado",
                "Iced Coffee",
                "Iced Latte",
                "Iced Mocha",
                "Hot Chocolate",
                "Chai Latte",
                "Matcha Latte",
                "English Breakfast Tea",
                "Green Tea"
            });

            // Quantity
            Label lblQuantity = new Label
            {
                Text = "QUANTITY",
                Location = new Point(350, 205),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = coffeeBrown
            };

            numQuantity = new NumericUpDown
            {
                Location = new Point(350, 235),
                Size = new Size(155, 35),
                Font = new Font("Segoe UI", 11),
                Minimum = 1,
                Maximum = 50,
                Value = 1
            };

            // Status
            lblStatus = new Label
            {
                Text = "Your order details will appear here.",
                Location = new Point(35, 295),
                Size = new Size(470, 45),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Create order
            btnCreateOrder = new Button
            {
                Text = "CREATE ORDER",
                Location = new Point(35, 365),
                Size = new Size(145, 45),
                BackColor = coffeeBrown,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCreateOrder.FlatAppearance.BorderSize = 0;

            // View receipt
            btnViewReceipt = new Button
            {
                Text = "VIEW RECEIPT",
                Location = new Point(195, 365),
                Size = new Size(145, 45),
                BackColor = caramel,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Enabled = false,
                Cursor = Cursors.Hand
            };
            btnViewReceipt.FlatAppearance.BorderSize = 0;

            // Exit
            btnExit = new Button
            {
                Text = "EXIT",
                Location = new Point(355, 365),
                Size = new Size(150, 45),
                BackColor = Color.FromArgb(95, 95, 95),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 0;

            orderPanel.Controls.AddRange(new Control[]
            {
                lblOrderTitle,
                lblInstruction,
                lblCustomer,
                txtCustomerName,
                lblDrink,
                cmbDrink,
                lblQuantity,
                numQuantity,
                lblStatus,
                btnCreateOrder,
                btnViewReceipt,
                btnExit
            });

            // Order history panel
            Panel historyPanel = new Panel
            {
                Location = new Point(610, 155),
                Size = new Size(355, 490),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblHistoryTitle = new Label
            {
                Text = "Order History",
                Font = new Font("Segoe UI", 19, FontStyle.Bold),
                ForeColor = coffeeBrown,
                Location = new Point(25, 25),
                Size = new Size(305, 40)
            };

            Label lblHistoryInstruction = new Label
            {
                Text = "Select an order to view its receipt.",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Location = new Point(25, 68),
                Size = new Size(305, 25)
            };

            lstOrderHistory = new ListBox
            {
                Location = new Point(25, 110),
                Size = new Size(305, 340),
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                IntegralHeight = false
            };

            Label lblHistoryFooter = new Label
            {
                Text = "PAID and PENDING orders are saved here.",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Gray,
                Location = new Point(25, 455),
                Size = new Size(305, 25)
            };

            historyPanel.Controls.AddRange(new Control[]
            {
                lblHistoryTitle,
                lblHistoryInstruction,
                lstOrderHistory,
                lblHistoryFooter
            });

            Controls.Add(header);
            Controls.Add(orderPanel);
            Controls.Add(historyPanel);

            // Button events
            btnCreateOrder.Click += BtnCreateOrder_Click;
            btnViewReceipt.Click += BtnViewReceipt_Click;
            btnExit.Click += (sender, e) => Close();

            lstOrderHistory.SelectedIndexChanged +=
                LstOrderHistory_SelectedIndexChanged;
        }

        private void BtnCreateOrder_Click(object sender, EventArgs e)
        {
            string customerName = txtCustomerName.Text.Trim();

            if (string.IsNullOrWhiteSpace(customerName))
            {
                lblStatus.Text = "Please enter the customer's name.";
                lblStatus.ForeColor = Color.DarkRed;
                return;
            }

            if (cmbDrink.SelectedIndex == -1)
            {
                lblStatus.Text = "Please select a drink.";
                lblStatus.ForeColor = Color.DarkRed;
                return;
            }

            string drink = cmbDrink.SelectedItem.ToString();
            int quantity = (int)numQuantity.Value;

            // Create and save the new order
            currentOrder = new CoffeeOrder(
                customerName,
                drink,
                quantity
            );

            orders.Add(currentOrder);

            // Update order history
            RefreshOrderHistory();

            btnViewReceipt.Enabled = true;

            lblStatus.Text = currentOrder.GetOrderSummary();
            lblStatus.ForeColor = Color.DarkGreen;

            // Prepare the form for another order
            txtCustomerName.Clear();
            cmbDrink.SelectedIndex = -1;
            numQuantity.Value = 1;
        }

        private void LstOrderHistory_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (lstOrderHistory.SelectedIndex >= 0)
            {
                currentOrder = orders[lstOrderHistory.SelectedIndex];

                btnViewReceipt.Enabled = true;

                lblStatus.Text = "Selected: " +
                    currentOrder.GetOrderSummary();

                lblStatus.ForeColor = coffeeBrown;
            }
            else
            {
                btnViewReceipt.Enabled = false;
            }
        }

        private void BtnViewReceipt_Click(object sender, EventArgs e)
        {
            if (currentOrder == null)
            {
                lblStatus.Text = "Please create or select an order first.";
                lblStatus.ForeColor = Color.DarkRed;
                return;
            }

            ReceiptForm receipt = new ReceiptForm();

            receipt.DisplayOrder(currentOrder);
            receipt.ShowDialog(this);

            // Refresh history after the receipt is closed
            RefreshOrderHistory();
        }

        private void RefreshOrderHistory()
        {
            int selectedIndex = orders.IndexOf(currentOrder);

            lstOrderHistory.Items.Clear();

            foreach (CoffeeOrder order in orders)
            {
                string paymentStatus = order.IsPaid ? "PAID" : "PENDING";

                string orderDetails =
                    order.GetOrderSummary() + " | " + paymentStatus;

                lstOrderHistory.Items.Add(orderDetails);
            }

            if (selectedIndex >= 0)
            {
                lstOrderHistory.SelectedIndex = selectedIndex;
            }
        }
    }
}
