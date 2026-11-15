using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Shopmanagement
{
    public partial class Frmaddproduct : Form
    {
        public Frmaddproduct()
        {
            InitializeComponent();
            Load += LoadLookupsAsync;
            btnSaveProduct.Click += SaveProduct_Click;
        }

        private async void LoadLookupsAsync(object sender, EventArgs e)
        {
            try
            {
                Bind(cboCategory, await BackendApiClient.GetListAsync<CategoryModel>("categories"), "name", "category_id");
                Bind(cboBrand, await BackendApiClient.GetListAsync<BrandModel>("brands"), "name", "brand_id");
                Bind(cboUnit, await BackendApiClient.GetListAsync<UnitModel>("units"), "name", "unit_id");
                Bind(cboSupplier, await BackendApiClient.GetListAsync<SupplierModel>("suppliers"), "name", "supplier_id");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Không tải được danh mục", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private static void Bind<T>(ComboBox combo, System.Collections.Generic.List<T> rows, string display, string value)
        {
            combo.DisplayMember = display;
            combo.ValueMember = value;
            combo.DataSource = rows;
        }

        private async void SaveProduct_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtProductName.Text) || String.IsNullOrWhiteSpace(txtSku.Text) || cboCategory.SelectedValue == null || cboBrand.SelectedValue == null || cboUnit.SelectedValue == null)
            {
                MessageBox.Show("Nhập tên, SKU và chọn danh mục, nhãn hiệu, đơn vị.", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            decimal purchase, selling, minimum, opening;
            if (!ReadDecimal(txtPurchasePrice.Text, out purchase) || !ReadDecimal(txtSellingPrice.Text, out selling) || !ReadDecimal(txtMinimumStock.Text, out minimum) || !ReadDecimal(txtOpeningStock.Text, out opening))
            {
                MessageBox.Show("Các trường giá và số lượng phải là số hợp lệ.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                var created = await BackendApiClient.PostAsync<CreateProductRequestModel, IdResponseModel>("products", new CreateProductRequestModel
                {
                    sku = txtSku.Text.Trim(), barcode = txtBarcode.Text.Trim(), name = txtProductName.Text.Trim(),
                    categoryId = Convert.ToInt64(cboCategory.SelectedValue), brandId = Convert.ToInt64(cboBrand.SelectedValue),
                    unitId = Convert.ToInt32(cboUnit.SelectedValue), purchasePrice = purchase, sellingPrice = selling,
                    minimumStock = minimum, description = txtDescription.Text.Trim()
                });
                if (opening > 0)
                    await BackendApiClient.PostAsync<InventoryAdjustmentRequestModel, InventoryAdjustmentResponseModel>("inventory/adjustments", new InventoryAdjustmentRequestModel { productId = created.id, type = "INCREASE", reason = "OTHER", quantity = opening, notes = "Opening stock" });
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Không lưu được sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private static bool ReadDecimal(string text, out decimal value)
        {
            if (String.IsNullOrWhiteSpace(text)) { value = 0; return true; }
            return Decimal.TryParse(text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.CurrentCulture, out value)
                || Decimal.TryParse(text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out value);
        }
    }
}
