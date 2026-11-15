using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Shopmanagement
{
    public partial class FrmPayment : Form
    {
        private readonly decimal totalAmount;
        private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");

        public decimal AmountPaid { get; private set; }
        public string PaymentMethod { get { return "CASH"; } }

        public FrmPayment(decimal total)
        {
            InitializeComponent();
            totalAmount = Math.Round(total, 2);
            lblTotalAmount.Text = FormatMoney(totalAmount);
            txtCustomerPays.Text = Math.Ceiling(totalAmount).ToString("N0", Vietnamese);

            // Payment integrations are not implemented yet: cash is the only active method.
            btnCash.Enabled = true;
            btnCard.Enabled = false;
            btnBankQR.Enabled = false;
            btnCash.Text = "Cash  ✓";

            txtCustomerPays.TextChanged += (sender, args) => RefreshChange();
            txtCustomerPays.KeyDown += (sender, args) =>
            {
                if (args.KeyCode == Keys.Enter) CompletePayment(sender, EventArgs.Empty);
            };
            btn100k.Click += (sender, args) => SetCashAmount(100000m);
            btn200k.Click += (sender, args) => SetCashAmount(200000m);
            btn500k.Click += (sender, args) => SetCashAmount(500000m);
            btn1000k.Click += (sender, args) => SetCashAmount(1000000m);
            btnCompletePayment.Click += CompletePayment;
            btnCancel.Click += (sender, args) => { DialogResult = DialogResult.Cancel; Close(); };
            RefreshChange();
        }

        private void SetCashAmount(decimal amount)
        {
            txtCustomerPays.Text = amount.ToString("N0", Vietnamese);
            txtCustomerPays.SelectionStart = txtCustomerPays.TextLength;
        }

        private void RefreshChange()
        {
            decimal paid;
            lblChangeDue.Text = TryReadMoney(txtCustomerPays.Text, out paid)
                ? FormatMoney(Math.Max(0m, paid - totalAmount))
                : FormatMoney(0m);
        }

        private void CompletePayment(object sender, EventArgs e)
        {
            decimal paid;
            if (!TryReadMoney(txtCustomerPays.Text, out paid))
            {
                MessageBox.Show("Nhập số tiền khách đưa bằng số nguyên VND.", "Tiền mặt không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCustomerPays.Focus();
                return;
            }
            if (paid < totalAmount)
            {
                MessageBox.Show("Số tiền khách đưa chưa đủ thanh toán.", "Chưa đủ tiền", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCustomerPays.Focus();
                return;
            }

            AmountPaid = paid;
            DialogResult = DialogResult.OK;
            Close();
        }

        private static bool TryReadMoney(string text, out decimal amount)
        {
            // VND cash input uses whole đồng; ignore currency marks and grouping separators.
            string digits = new string((text ?? String.Empty).Where(Char.IsDigit).ToArray());
            return Decimal.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out amount);
        }

        private static string FormatMoney(decimal amount)
        {
            return "₫ " + amount.ToString("N0", Vietnamese);
        }
    }
}
