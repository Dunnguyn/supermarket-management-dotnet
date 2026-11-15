using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Shopmanagement
{
    public partial class Product : Form
    {
        private const int PageSize = 6;
        private const string SearchHint = "⌕  Search name, SKU or barcode...";
        private int currentPage = 1;
        private int totalCount;
        private string stockFilter = "ALL";

        public Product()
        {
            InitializeComponent();
            ConfigureProductGrid();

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
                    currentPage = 1;
                    await LoadProductsAsync();
                }
            };

            pnlToolbar.Resize += (sender, args) => LayoutToolbarButtons();
            pnlPagination.Resize += (sender, args) => LayoutPaginationControls();
            pnlProductCard.Resize += (sender, args) => LayoutPaginationControls();
            btnFilters.Click += async (sender, args) => { currentPage = 1; await LoadProductsAsync(); };
            btnExport.Click += BtnExport_Click;
            btnAddProduct.Click += AddProduct_Click;
            btnView.Click += ViewSelected_Click;
            btnEdit.Click += EditSelected_Click;
            btnDelete.Click += async (sender, args) => await DeactivateSelectedAsync();
            btnAllProducts.Click += async (sender, args) => await SetStockFilterAsync("ALL");
            btnInStock.Click += async (sender, args) => await SetStockFilterAsync("IN_STOCK");
            btnLowStock.Click += async (sender, args) => await SetStockFilterAsync("LOW_STOCK");
            btnOutOfStock.Click += async (sender, args) => await SetStockFilterAsync("OUT_OF_STOCK");
            btnPrevious.Click += async (sender, args) =>
            {
                if (currentPage > 1) { currentPage--; await LoadProductsAsync(); }
            };
            btnNext.Click += async (sender, args) =>
            {
                if (currentPage < PageCount) { currentPage++; await LoadProductsAsync(); }
            };
            btnPage1.Click += PageButton_Click;
            btnPage2.Click += PageButton_Click;
            btnPage3.Click += PageButton_Click;
            dataGridView1.SelectionChanged += (sender, args) => UpdateSelectionActions();
            dataGridView1.CellDoubleClick += (sender, args) => ViewSelected_Click(sender, EventArgs.Empty);

            pnlProductCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlProductCard.MinimumSize = new Size(680, 390);
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlPagination.Dock = DockStyle.Bottom;
            pnlToolbar.Dock = DockStyle.Top;
            pnlTabs.Dock = DockStyle.Top;

            LayoutToolbarButtons();
            LayoutPaginationControls();
            UpdateSelectionActions();
            SetActiveFilterStyle();
            Load += async (sender, args) => await LoadProductsAsync();
            BackendApiClient.AttachNavigation(this);
        }

        private int PageCount
        {
            get { return Math.Max(1, (totalCount + PageSize - 1) / PageSize); }
        }

        private string SearchTerm
        {
            get
            {
                string text = txtProductSearch.Text ?? String.Empty;
                return text == SearchHint ? String.Empty : text.Trim();
            }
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
            dataGridView1.RowTemplate.Height = 36;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ScrollBars = ScrollBars.Both;

            AddProductColumn("sku", "SKU", 90);
            AddProductColumn("barcode", "Barcode", 110);
            AddProductColumn("name", "Product", 190);
            AddProductColumn("category_name", "Category", 100);
            AddProductColumn("brand_name", "Brand", 105);
            AddProductColumn("unit_name", "Unit", 60);
            AddProductColumn("selling_price", "Selling price", 100, "N0");
            AddProductColumn("minimum_stock", "Minimum", 75, "N0");
            AddProductColumn("quantity_on_hand", "In stock", 75, "N0");
            AddProductColumn("stock_status", "Status", 90);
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

        private async Task SetStockFilterAsync(string filter)
        {
            stockFilter = filter;
            currentPage = 1;
            SetActiveFilterStyle();
            await LoadProductsAsync();
        }

        private void SetActiveFilterStyle()
        {
            Button[] buttons = { btnAllProducts, btnInStock, btnLowStock, btnOutOfStock };
            string[] values = { "ALL", "IN_STOCK", "LOW_STOCK", "OUT_OF_STOCK" };
            for (int i = 0; i < buttons.Length; i++)
            {
                bool active = values[i] == stockFilter;
                buttons[i].BackColor = active ? Color.FromArgb(232, 246, 237) : Color.White;
                buttons[i].ForeColor = active ? Color.FromArgb(21, 133, 65) : Color.FromArgb(65, 83, 75);
                buttons[i].Font = new Font("Segoe UI", 8F, active ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                string route = "products?page=" + currentPage
                    + "&pageSize=" + PageSize
                    + "&q=" + BackendApiClient.UrlEncode(SearchTerm)
                    + "&stockStatus=" + BackendApiClient.UrlEncode(stockFilter);
                var page = await BackendApiClient.GetAsync<PagedResultModel<ProductModel>>(route);
                if (page == null) throw new InvalidOperationException("Backend returned an empty product list.");

                if ((page.items == null || page.items.Count == 0) && currentPage > 1)
                {
                    currentPage--;
                    await LoadProductsAsync();
                    return;
                }

                totalCount = page.totalCount;
                dataGridView1.DataSource = page.items ?? new List<ProductModel>();
                lblAllCount.Text = page.allCount.ToString("N0");
                lblInStockCount.Text = page.inStockCount.ToString("N0");
                lblLowStockCount.Text = page.lowStockCount.ToString("N0");
                lblOutOfStockCount.Text = page.outOfStockCount.ToString("N0");
                lblProductTotal.Text = page.allCount.ToString("N0") + " total products";
                lblLowStockTotal.Text = page.lowStockCount.ToString("N0") + " low stock";

                int first = totalCount == 0 ? 0 : (currentPage - 1) * PageSize + 1;
                int last = Math.Min(currentPage * PageSize, totalCount);
                lblShowing.Text = totalCount == 0
                    ? "No products found"
                    : "Showing " + first + "-" + last + " of " + totalCount.ToString("N0");

                LayoutPaginationControls();
                UpdateSelectionActions();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không tải được sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LayoutToolbarButtons()
        {
            if (pnlToolbar == null) return;
            int right = pnlToolbar.ClientSize.Width - 12;
            PlaceToolbarButton(btnAddProduct, ref right, 136);
            PlaceToolbarButton(btnExport, ref right, 86);
            PlaceToolbarButton(btnDelete, ref right, 84);
            PlaceToolbarButton(btnEdit, ref right, 76);
            PlaceToolbarButton(btnView, ref right, 86);
        }

        private static void PlaceToolbarButton(Button button, ref int right, int width)
        {
            button.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            button.Width = width;
            button.Location = new Point(Math.Max(8, right - width), 10);
            right = button.Left - 8;
        }

        private void LayoutPaginationControls()
        {
            if (pnlPagination == null) return;
            int right = pnlPagination.ClientSize.Width - 12;
            btnNext.Location = new Point(Math.Max(8, right - btnNext.Width), 10);
            right = btnNext.Left - 8;
            btnPage3.Location = new Point(Math.Max(8, right - btnPage3.Width), 10);
            right = btnPage3.Left - 5;
            btnPage2.Location = new Point(Math.Max(8, right - btnPage2.Width), 10);
            right = btnPage2.Left - 5;
            btnPage1.Location = new Point(Math.Max(8, right - btnPage1.Width), 10);
            right = btnPage1.Left - 8;
            btnPrevious.Location = new Point(Math.Max(8, right - btnPrevious.Width), 10);
            lblShowing.Location = new Point(15, 18);

            int count = totalCount == 0 ? 0 : PageCount;
            int firstPage = Math.Max(1, Math.Min(currentPage, count - 2));
            Button[] pageButtons = { btnPage1, btnPage2, btnPage3 };
            for (int i = 0; i < pageButtons.Length; i++)
            {
                int page = firstPage + i;
                pageButtons[i].Visible = page <= count;
                pageButtons[i].Tag = page;
                bool active = page == currentPage;
                pageButtons[i].BackColor = active ? Color.FromArgb(20, 132, 65) : Color.White;
                pageButtons[i].ForeColor = active ? Color.White : Color.FromArgb(48, 57, 52);
                pageButtons[i].Text = page.ToString(CultureInfo.InvariantCulture);
            }
            btnPrevious.Enabled = currentPage > 1;
            btnNext.Enabled = totalCount > 0 && currentPage < PageCount;
        }

        private async void PageButton_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null || button.Tag == null) return;
            currentPage = Convert.ToInt32(button.Tag, CultureInfo.InvariantCulture);
            await LoadProductsAsync();
        }

        private async void AddProduct_Click(object sender, EventArgs e)
        {
            using (var dialog = new FrmAddItemcs())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                stockFilter = "ALL";
                currentPage = 1;
                txtProductSearch.Text = dialog.SavedSku;
                txtProductSearch.ForeColor = Color.Black;
                SetActiveFilterStyle();
                await LoadProductsAsync();
            }
        }

        private ProductModel SelectedProduct
        {
            get
            {
                return dataGridView1.CurrentRow == null
                    ? null
                    : dataGridView1.CurrentRow.DataBoundItem as ProductModel;
            }
        }

        private void UpdateSelectionActions()
        {
            bool selected = SelectedProduct != null;
            btnView.Enabled = selected;
            btnEdit.Enabled = selected;
            btnDelete.Enabled = selected;
        }

        private void ViewSelected_Click(object sender, EventArgs e)
        {
            var product = SelectedProduct;
            if (product == null) return;
            using (var dialog = new FrmAddItemcs(product, true))
                dialog.ShowDialog(this);
        }

        private async void EditSelected_Click(object sender, EventArgs e)
        {
            var product = SelectedProduct;
            if (product == null) return;
            using (var dialog = new FrmAddItemcs(product, false))
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    await LoadProductsAsync();
        }

        private async Task DeactivateSelectedAsync()
        {
            var product = SelectedProduct;
            if (product == null) return;
            if (MessageBox.Show("Ngừng kinh doanh sản phẩm đã chọn?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await BackendApiClient.DeleteAsync("products/" + product.product_id);
                await LoadProductsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi API", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            var menu = new ContextMenuStrip();
            menu.Items.Add("Báo cáo danh mục sản phẩm", null, async (menuSender, args) => await ExportProductsReportAsync());
            menu.Items.Add("Báo cáo tồn kho", null, async (menuSender, args) => await ExportInventoryReportAsync());
            menu.Show(btnExport, new Point(0, btnExport.Height));
        }

        private async Task ExportProductsReportAsync()
        {
            try
            {
                var data = await ReportData.GetProductsAsync();
                FrmReportViewer.OpenReport("ProductsReport.rpt", data, "Product catalogue", this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không xuất được báo cáo:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ExportInventoryReportAsync()
        {
            try
            {
                var data = await ReportData.GetInventoryAsync();
                FrmReportViewer.OpenReport("BaoCaoTonKho.rpt", data, "Báo cáo tồn kho", this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không xuất được báo cáo:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e) { }
        private void pnlPagination_Paint(object sender, PaintEventArgs e) { }
        private void pnlMain_Paint(object sender, PaintEventArgs e) { }
    }
}