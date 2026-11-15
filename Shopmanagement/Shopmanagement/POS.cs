using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Shopmanagement
{
    public partial class POS : Form
    {
        private readonly List<CartItem> cart = new List<CartItem>();
        private string selectedCategory = String.Empty;
        private const string SearchHint = "Search name, SKU or barcode...";

        public POS()
        {
            InitializeComponent();
            ConfigureProductGrid();
            ConfigureCartGrid();

            txtProductSearch.Text = SearchHint;
            txtProductSearch.ForeColor = Color.Gray;
            txtProductSearch.GotFocus += (sender, args) =>
            {
                if (txtProductSearch.Text == SearchHint)
                {
                    txtProductSearch.Clear();
                    txtProductSearch.ForeColor = Color.Black;
                }
            };
            txtProductSearch.LostFocus += (sender, args) =>
            {
                if (String.IsNullOrWhiteSpace(txtProductSearch.Text))
                {
                    txtProductSearch.Text = SearchHint;
                    txtProductSearch.ForeColor = Color.Gray;
                }
            };
            txtProductSearch.KeyDown += async (sender, args) =>
            {
                if (args.KeyCode == Keys.Enter)
                {
                    args.SuppressKeyPress = true;
                    await LoadProductsAsync();
                }
            };

            btnSearch.Visible = true;
            btnSearch.Click += async (sender, args) => await LoadProductsAsync();
            btnBarcode.Visible = false;
            btnAddSelected.Visible = true;
            btnAddSelected.Text = "＋  Add to cart";
            btnAddSelected.BackColor = Color.FromArgb(20, 132, 65);
            btnAddSelected.ForeColor = Color.White;
            btnAddSelected.FlatStyle = FlatStyle.Flat;
            btnAddSelected.FlatAppearance.BorderSize = 0;
            btnAddSelected.Size = new Size(142, 37);
            btnAddSelected.Cursor = Cursors.Hand;
            if (!pnlSearchRow.Controls.Contains(btnAddSelected))
                pnlSearchRow.Controls.Add(btnAddSelected);

            btnAddSelected.Click += AddSelectedProduct;
            btnIncrease.Click += (sender, args) => ChangeSelectedQuantity(1m);
            btnDecrease.Click += (sender, args) => ChangeSelectedQuantity(-1m);
            btnRemoveItem.Click += RemoveSelectedItem;
            btnClearCart.Click += ClearCart;
            btnClearBottom.Click += ClearCart;
            btnPayment.Click += Checkout_Click;
            dataGridView1.SelectionChanged += (sender, args) => UpdateActionButtons();

            Button[] categories =
            {
                btnCategoryAll, btnCategoryFood, btnCategoryBeverages,
                btnCategoryHousehold, btnCategoryDairy, btnCategorySnacks
            };
            foreach (Button category in categories)
                category.Click += Category_Click;

            pnlSearchRow.Resize += (sender, args) => LayoutSearchRow();
            pnlOrderHeader.Resize += (sender, args) => LayoutOrderHeader();
            pnlCartActions.Resize += (sender, args) => LayoutCartActions();
            pnlWorkspace.Resize += (sender, args) => LayoutWorkspace();

            pnlProductArea.Padding = new Padding(18, 17, 18, 15);
            pnlProductArea.Dock = DockStyle.Fill;
            pnlCategories.Dock = DockStyle.Top;
            pnlSearchRow.Dock = DockStyle.Top;
            dataGridView1.Dock = DockStyle.Fill;
            pnlCartHost.Dock = DockStyle.Fill;
            pnlCartActions.Dock = DockStyle.Bottom;
            pnlOrderFooter.Dock = DockStyle.Bottom;
            pnlOrderHeader.Dock = DockStyle.Top;
            pnlOrder.Width = 400;
            MinimumSize = new Size(1100, 700);

            LayoutSearchRow();
            LayoutOrderHeader();
            LayoutCartActions();
            LayoutWorkspace();
            UpdateActionButtons();
            BindCart();

            Load += async (sender, args) => await LoadProductsAsync();
            BackendApiClient.AttachNavigation(this);
        }

        private void ConfigureProductGrid()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.GridColor = Color.FromArgb(231, 236, 233);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 246);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(48, 57, 52);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 8.5F);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(226, 242, 232);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.FromArgb(26, 58, 38);
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 251);
            dataGridView1.RowTemplate.Height = 38;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ScrollBars = ScrollBars.Both;

            AddProductColumn("sku", "SKU", 85);
            AddProductColumn("name", "Product", 180);
            AddProductColumn("category_name", "Category", 95);
            AddProductColumn("selling_price", "Price", 85, "N0");
            AddProductColumn("quantity_on_hand", "Stock", 70, "N0");
        }

        private void AddProductColumn(string property, string title, float fillWeight, string format = null)
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = property,
                DataPropertyName = property,
                HeaderText = title,
                FillWeight = fillWeight,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            if (!String.IsNullOrEmpty(format)) column.DefaultCellStyle.Format = format;
            dataGridView1.Columns.Add(column);
        }

        private void ConfigureCartGrid()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.ReadOnly = true;
            dgvCart.MultiSelect = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.RowHeadersVisible = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.RowTemplate.Height = 44;

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "name",
                DataPropertyName = "Name",
                HeaderText = "Product",
                FillWeight = 155,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "quantity",
                DataPropertyName = "Quantity",
                HeaderText = "Qty",
                FillWeight = 45,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleCenter },
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "lineTotal",
                DataPropertyName = "LineTotal",
                HeaderText = "Amount",
                FillWeight = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight },
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }

        private string SearchTerm
        {
            get
            {
                string text = txtProductSearch.Text ?? String.Empty;
                return text == SearchHint ? String.Empty : text.Trim();
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                string route = "products?page=1&pageSize=100&q=" + BackendApiClient.UrlEncode(SearchTerm);
                if (!String.IsNullOrWhiteSpace(selectedCategory))
                    route += "&category=" + BackendApiClient.UrlEncode(selectedCategory);
                var page = await BackendApiClient.GetAsync<PagedResultModel<ProductModel>>(route);
                dataGridView1.DataSource = page == null || page.items == null
                    ? new List<ProductModel>()
                    : page.items;
                UpdateActionButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không tải được hàng hóa",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void Category_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;
            string name = Convert.ToString(button.Tag);
            selectedCategory = String.Equals(name, "All", StringComparison.OrdinalIgnoreCase)
                ? String.Empty
                : name;
            foreach (Control control in pnlCategories.Controls)
            {
                var categoryButton = control as Button;
                if (categoryButton == null) continue;
                bool active = Object.ReferenceEquals(categoryButton, button);
                categoryButton.BackColor = active ? Color.FromArgb(232, 246, 237) : Color.White;
                categoryButton.ForeColor = active ? Color.FromArgb(21, 133, 65) : Color.FromArgb(65, 83, 75);
            }
            await LoadProductsAsync();
        }

        private void LayoutSearchRow()
        {
            if (pnlSearchRow == null) return;
            int right = pnlSearchRow.ClientSize.Width - 2;
            btnAddSelected.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnAddSelected.Size = new Size(142, 37);
            btnAddSelected.Location = new Point(Math.Max(8, right - btnAddSelected.Width), 0);
            right = btnAddSelected.Left - 8;
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnSearch.Size = new Size(82, 37);
            btnSearch.Location = new Point(Math.Max(8, right - btnSearch.Width), 0);
            txtProductSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            txtProductSearch.Location = new Point(0, 4);
            txtProductSearch.Size = new Size(Math.Max(150, btnSearch.Left - 10), 29);
        }

        private void LayoutWorkspace()
        {
            if (pnlWorkspace == null) return;
            int width = Math.Max(340, Math.Min(423, (int)(pnlWorkspace.ClientSize.Width * 0.34)));
            pnlOrder.Width = width;
        }

        private void LayoutOrderHeader()
        {
            if (pnlOrderHeader == null) return;
            btnClearCart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearCart.Size = new Size(38, 33);
            btnClearCart.Location = new Point(Math.Max(8, pnlOrderHeader.ClientSize.Width - btnClearCart.Width - 12), 12);
        }

        private void LayoutCartActions()
        {
            if (pnlCartActions == null) return;
            int right = pnlCartActions.ClientSize.Width - 10;
            btnRemoveItem.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnRemoveItem.Size = new Size(55, 34);
            btnRemoveItem.Location = new Point(Math.Max(8, right - btnRemoveItem.Width), 8);
            right = btnRemoveItem.Left - 6;
            btnIncrease.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnIncrease.Size = new Size(36, 34);
            btnIncrease.Location = new Point(Math.Max(8, right - btnIncrease.Width), 8);
            right = btnIncrease.Left - 6;
            btnDecrease.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnDecrease.Size = new Size(36, 34);
            btnDecrease.Location = new Point(Math.Max(8, right - btnDecrease.Width), 8);
            lblCartCount.Location = new Point(12, 15);
            lblCartCount.Width = Math.Max(70, btnDecrease.Left - 20);
        }

        private void AddSelectedProduct(object sender, EventArgs e)
        {
            var row = dataGridView1.CurrentRow == null
                ? null
                : dataGridView1.CurrentRow.DataBoundItem as ProductModel;
            if (row == null) return;
            if (row.quantity_on_hand <= 0)
            {
                MessageBox.Show("Sản phẩm đã hết hàng.", "Không thể thêm vào giỏ",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var item = cart.Find(x => x.ProductId == row.product_id);
            if (item == null)
            {
                item = new CartItem
                {
                    ProductId = row.product_id,
                    Sku = row.sku,
                    Name = row.name,
                    UnitPrice = row.selling_price,
                    AvailableStock = row.quantity_on_hand,
                    Quantity = 1m
                };
                cart.Add(item);
            }
            else
            {
                if (item.Quantity + 1m > item.AvailableStock)
                {
                    MessageBox.Show("Số lượng trong giỏ đã bằng tồn kho hiện tại.", "Không đủ tồn kho",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                item.Quantity += 1m;
            }
            BindCart();
        }

        private void ChangeSelectedQuantity(decimal change)
        {
            if (dgvCart.CurrentRow == null) return;
            var item = dgvCart.CurrentRow.DataBoundItem as CartItem;
            if (item == null) return;
            if (change > 0 && item.Quantity + change > item.AvailableStock)
            {
                MessageBox.Show("Số lượng trong giỏ không thể vượt quá tồn kho.", "Không đủ tồn kho",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            item.Quantity += change;
            if (item.Quantity <= 0) cart.Remove(item);
            BindCart();
        }

        private void RemoveSelectedItem(object sender, EventArgs e)
        {
            var item = dgvCart.CurrentRow == null ? null : dgvCart.CurrentRow.DataBoundItem as CartItem;
            if (item != null) cart.Remove(item);
            BindCart();
        }

        private void ClearCart(object sender, EventArgs e)
        {
            cart.Clear();
            BindCart();
        }

        private void BindCart()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = cart.ToList();

            decimal total = cart.Sum(x => x.LineTotal);
            lblCartCount.Text = cart.Sum(x => x.Quantity).ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " items";
            lblSubtotalValue.Text = FormatMoney(total);
            btnAddDiscount.Text = FormatMoney(0m);
            btnAddDiscount.Enabled = false;
            lblTaxValue.Text = FormatMoney(0m);
            lblTotalValue.Text = FormatMoney(total);
            btnPayment.Enabled = cart.Count > 0;
            bool hasSelected = dgvCart.CurrentRow != null && dgvCart.CurrentRow.DataBoundItem is CartItem;
            btnDecrease.Enabled = hasSelected;
            btnIncrease.Enabled = hasSelected;
            btnRemoveItem.Enabled = hasSelected;
            btnClearCart.Enabled = cart.Count > 0;
            btnClearBottom.Enabled = cart.Count > 0;
        }

        private static string FormatMoney(decimal amount)
        {
            return amount.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " đ";
        }

        private void UpdateActionButtons()
        {
            bool selected = dataGridView1.CurrentRow != null
                && dataGridView1.CurrentRow.DataBoundItem is ProductModel;
            btnAddSelected.Enabled = selected;
        }

        private async void Checkout_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống.", "Thanh toán",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal total = cart.Sum(x => x.LineTotal);
            using (var paymentDialog = new FrmPayment(total))
            {
                if (paymentDialog.ShowDialog(this) != DialogResult.OK) return;

                btnPayment.Enabled = false;
                try
                {
                    var result = await BackendApiClient.PostAsync<CheckoutRequestModel, CheckoutResponseModel>(
                        "sales/checkout",
                        new CheckoutRequestModel
                        {
                            paymentMethod = paymentDialog.PaymentMethod,
                            amountPaid = paymentDialog.AmountPaid,
                            items = cart.Select(x => new CheckoutItemRequestModel
                            {
                                productId = x.ProductId,
                                quantity = x.Quantity
                            }).ToList()
                        });

                    long saleId = result == null ? 0 : result.saleId;
                    decimal change = result == null ? paymentDialog.AmountPaid - total : result.change;
                    cart.Clear();
                    BindCart();
                    await LoadProductsAsync();
                    MessageBox.Show("Thanh toán thành công. Mã giao dịch: " + saleId
                        + "\nTổng tiền: " + FormatMoney(total)
                        + "\nTiền khách đưa: " + FormatMoney(paymentDialog.AmountPaid)
                        + "\nTiền thừa: " + FormatMoney(change),
                        "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Thanh toán thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    btnPayment.Enabled = cart.Count > 0;
                }
            }
        }

        private sealed class CartItem
        {
            public long ProductId { get; set; }
            public string Sku { get; set; }
            public string Name { get; set; }
            public decimal Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal AvailableStock { get; set; }
            public decimal LineTotal { get { return Quantity * UnitPrice; } }
        }
    }
}