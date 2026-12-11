
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CampusCoffeeOrder
{
    public partial class ReceiptForm : Form
    {
        private Label lblHeading;
        private Label lblSubtitle;
        private Label lblCustomer;
        private Label lblDrink;
        private Label lblQuantity;
        private Label lblPaymentStatus;

        private Button btnMarkPaid;
        private Button btnClose;

        private CoffeeOrder currentOrder;

        private Color coffeeBrown = Color.FromArgb(75, 45, 30);
        private Color caramel = Color.FromArgb(174, 117, 72);
        private Color cream = Color.FromArgb(250, 247, 241);

        public ReceiptForm()
        {
            InitializeComponent();
            InitializeReceiptForm();
        }

        private void InitializeReceiptForm()
        {
            Text = "Campus Coffee | Order Receipt";
            ClientSize = new Size(650, 570);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = cream;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // Header
            Panel header = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(650, 125),
                BackColor = coffeeBrown
            };

            lblHeading = new Label
            {
                Text = "ORDER RECEIPT",
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(50, 25),
                Size = new Size(550, 45),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblSubtitle = new Label
            {
                Text = "THANK YOU FOR CHOOSING CAMPUS COFFEE",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(230, 204, 177),
                Location = new Point(50, 75),
                Size = new Size(550, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            header.Controls.AddRange(new Control[]
            {
                lblHeading,
                lblSubtitle
            });

            // Receipt card
            Panel receiptPanel = new Panel
            {
                Location = new Point(65, 155),
                Size = new Size(520, 330),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblOrderDetails = new Label
            {
                Text = "ORDER DETAILS",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = coffeeBrown,
                Location = new Point(35, 25),
                Size = new Size(440, 30)
            };

            lblCustomer = new Label
            {
                Text = "Customer: ",
                Location = new Point(35, 85),
                Size = new Size(440, 30),
                Font = new Font("Segoe UI", 11)
            };

            lblDrink = new Label
            {
                Text = "Drink: ",
                Location = new Point(35, 130),
                Size = new Size(440, 30),
                Font = new Font("Segoe UI", 11)
            };

            lblQuantity = new Label
            {
                Text = "Quantity: ",
                Location = new Point(35, 175),
                Size = new Size(440, 30),
                Font = new Font("Segoe UI", 11)
            };

            Panel separator = new Panel
            {
                Location = new Point(35, 220),
                Size = new Size(440, 1),
                BackColor = Color.FromArgb(225, 215, 205)
            };

            lblPaymentStatus = new Label
            {
                Text = "Payment Status: Pending",
                Location = new Point(35, 240),
                Size = new Size(440, 35),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.DarkRed
            };

            receiptPanel.Controls.AddRange(new Control[]
            {
                lblOrderDetails,
                lblCustomer,
                lblDrink,
                lblQuantity,
                separator,
                lblPaymentStatus
            });

            // Payment button
            btnMarkPaid = new Button
            {
                Text = "MARK AS PAID",
                Location = new Point(105, 510),
                Size = new Size(190, 42),
                BackColor = coffeeBrown,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnMarkPaid.FlatAppearance.BorderSize = 0;

            // Close button
            btnClose = new Button
            {
                Text = "CLOSE RECEIPT",
                Location = new Point(325, 510),
                Size = new Size(190, 42),
                BackColor = caramel,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnClose.FlatAppearance.BorderSize = 0;

            btnMarkPaid.Click += BtnMarkPaid_Click;
            btnClose.Click += (sender, e) => Close();

            Controls.AddRange(new Control[]
            {
                header,
                receiptPanel,
                btnMarkPaid,
                btnClose
            });
        }

        public void DisplayOrder(CoffeeOrder order)
        {
            currentOrder = order;

            lblCustomer.Text = "Customer: " + order.CustomerName;
            lblDrink.Text = "Drink: " + order.Drink;
            lblQuantity.Text = "Quantity: " + order.Quantity;

            UpdatePaymentStatus();
        }

        private void BtnMarkPaid_Click(object sender, EventArgs e)
        {
            if (currentOrder == null || currentOrder.IsPaid)
                return;

            currentOrder.MarkAsPaid();

            UpdatePaymentStatus();
        }

        private void UpdatePaymentStatus()
        {
            if (currentOrder == null)
                return;

            if (currentOrder.IsPaid)
            {
                lblPaymentStatus.Text = "Payment Status: PAID";
                lblPaymentStatus.ForeColor = Color.DarkGreen;

                btnMarkPaid.Text = "PAYMENT COMPLETE";
                btnMarkPaid.Enabled = false;
            }
            else
            {
                lblPaymentStatus.Text = "Payment Status: PENDING";
                lblPaymentStatus.ForeColor = Color.DarkRed;

                btnMarkPaid.Text = "MARK AS PAID";
                btnMarkPaid.Enabled = true;
            }
        }
    }
}
