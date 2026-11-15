using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Shopmanagement
{
    public partial class FrmAddItemcs : Form
    {
        private readonly ProductModel existingProduct;
        private readonly bool readOnly;

        public string SavedSku { get; private set; }

        public FrmAddItemcs() : this(null, false) { }

        public FrmAddItemcs(ProductModel product, bool viewOnly)
        {
            InitializeComponent();
            existingProduct = product;
            readOnly = viewOnly;

            Load += LoadCategoriesAsync;
            nudStock.ValueChanged += (sender, args) => RefreshStockStatus();
            cboStatus.SelectedIndexChanged += (sender, args) => RefreshStockStatus();
            btnSave.Click += SaveProductAsync;
            btnCancel.Click += (sender, args) => { DialogResult = DialogResult.Cancel; Close(); };
            if (cboStatus.Items.Count > 0) cboStatus.SelectedIndex = 0;

            if (existingProduct != null)
            {
                Text = readOnly ? "Product details" : "Edit product";
                lblTitle.Text = readOnly ? "Product details" : "Edit product";
                btnSave.Text = "Save changes";
                txtBrand.ReadOnly = true;
            }
            if (readOnly)
            {
                btnSave.Visible = false;
                btnCancel.Text = "Close";
            }
        }

        private async void LoadCategoriesAsync(object sender, EventArgs e)
        {
            try
            {
                List<CategoryModel> categories = await BackendApiClient.GetListAsync<CategoryModel>("categories");
                cboCategory.DisplayMember = "name";
                cboCategory.ValueMember = "category_id";
                cboCategory.DataSource = categories;

                if (existingProduct != null)
                    FillExistingProduct();

                if (readOnly)
                    SetReadOnlyControls();

                RefreshStockStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không tải được danh mục", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FillExistingProduct()
        {
            txtProductName.Text = existingProduct.name ?? String.Empty;
            txtSKU.Text = existingProduct.sku ?? String.Empty;
            txtBrand.Text = existingProduct.brand_name ?? String.Empty;
            if (cboCategory.Items.Count > 0)
                cboCategory.SelectedValue = existingProduct.category_id;

            SetNumericValue(nudPurchasePrice, existingProduct.purchase_price);
            SetNumericValue(nudSellingPrice, existingProduct.selling_price);
            SetNumericValue(nudStock, existingProduct.quantity_on_hand);

            string status = existingProduct.quantity_on_hand <= 0
                ? "Out of stock"
                : existingProduct.quantity_on_hand <= existingProduct.minimum_stock
                    ? "Low stock"
                    : "In stock";
            if (cboStatus.Items.Contains(status)) cboStatus.SelectedItem = status;
            SavedSku = existingProduct.sku;
        }

        private static void SetNumericValue(NumericUpDown control, decimal value)
        {
            if (value < control.Minimum) value = control.Minimum;
            if (value > control.Maximum) value = control.Maximum;
            control.Value = value;
        }

        private void SetReadOnlyControls()
        {
            txtProductName.ReadOnly = true;
            txtSKU.ReadOnly = true;
            txtBrand.ReadOnly = true;
            cboCategory.Enabled = false;
            nudPurchasePrice.Enabled = false;
            nudSellingPrice.Enabled = false;
            nudStock.Enabled = false;
            cboStatus.Enabled = false;
        }

        private void RefreshStockStatus()
        {
            if (readOnly || cboStatus.SelectedItem == null) return;
            string status = Convert.ToString(cboStatus.SelectedItem);
            if (String.Equals(status, "Out of stock", StringComparison.OrdinalIgnoreCase) && nudStock.Value != 0)
                cboStatus.SelectedItem = "In stock";
            else if (!String.Equals(status, "Out of stock", StringComparison.OrdinalIgnoreCase) && nudStock.Value == 0)
                cboStatus.SelectedItem = "Out of stock";
        }

        private async void SaveProductAsync(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtProductName.Text)
                || String.IsNullOrWhiteSpace(txtSKU.Text)
                || cboCategory.SelectedValue == null)
            {
                MessageBox.Show("Nhập tên, SKU và chọn danh mục.", "Thiếu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string stockStatus = Convert.ToString(cboStatus.SelectedItem);
            decimal targetStock = nudStock.Value;
            if (stockStatus == "Out of stock" && targetStock != 0)
            {
                MessageBox.Show("Sản phẩm hết hàng phải có tồn kho bằng 0.", "Tồn kho không khớp",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if ((stockStatus == "In stock" || stockStatus == "Low stock") && targetStock <= 0)
            {
                MessageBox.Show("Sản phẩm còn hàng cần số tồn lớn hơn 0.", "Tồn kho không khớp",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnSave.Enabled = false;
            try
            {
                decimal minimumStock = 0m;
                if (stockStatus == "Low stock")
                    minimumStock = targetStock;
                else if (existingProduct != null && stockStatus == "In stock" && targetStock > 0)
                    minimumStock = Math.Min(existingProduct.minimum_stock, targetStock - 1m);
                else if (existingProduct != null)
                    minimumStock = existingProduct.minimum_stock;

                var request = new CreateProductRequestModel
                {
                    sku = txtSKU.Text.Trim(),
                    barcode = existingProduct == null ? null : existingProduct.barcode,
                    name = txtProductName.Text.Trim(),
                    categoryId = Convert.ToInt64(cboCategory.SelectedValue),
                    brandId = existingProduct == null ? 0 : existingProduct.brand_id,
                    brandName = txtBrand.Text.Trim(),
                    unitId = existingProduct == null ? 0 : existingProduct.unit_id,
                    purchasePrice = nudPurchasePrice.Value,
                    sellingPrice = nudSellingPrice.Value,
                    minimumStock = minimumStock,
                    initialStock = targetStock,
                    stockStatus = stockStatus,
                    description = existingProduct == null ? String.Empty : existingProduct.description
                };

                if (existingProduct == null)
                {
                    await BackendApiClient.PostAsync<CreateProductRequestModel, IdResponseModel>("products", request);
                }
                else
                {
                    await BackendApiClient.PutAsync("products/" + existingProduct.product_id, request);
                    await SaveStockAdjustmentAsync(targetStock);
                }

                SavedSku = txtSKU.Text.Trim();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không lưu được sản phẩm",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }

        private async System.Threading.Tasks.Task SaveStockAdjustmentAsync(decimal targetStock)
        {
            decimal difference = targetStock - existingProduct.quantity_on_hand;
            if (difference == 0) return;

            var adjustment = new InventoryAdjustmentRequestModel
            {
                productId = existingProduct.product_id,
                type = difference > 0 ? "INCREASE" : "DECREASE",
                reason = "OTHER",
                quantity = Math.Abs(difference),
                notes = "Stock updated from product edit form"
            };
            await BackendApiClient.PostAsync<InventoryAdjustmentRequestModel, InventoryAdjustmentResponseModel>(
                "inventory/adjustments", adjustment);
        }
    }
}