using System;
using System.Windows.Forms;

namespace Shopmanagement
{
    public partial class FrmAddSuppliers : Form
    {
        public FrmAddSuppliers()
        {
            InitializeComponent();
            btnSave.Click += SaveSupplier_Click;
        }

        private async void SaveSupplier_Click(object sender, EventArgs e)
        {
            string name = txtContactPerson.Text.Trim();
            if (String.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Nhập tên nhà cung cấp.", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                await BackendApiClient.PostAsync<CreateSupplierRequestModel, IdResponseModel>("suppliers", new CreateSupplierRequestModel
                {
                    supplierCode = String.IsNullOrWhiteSpace(txtSupplierName.Text) ? "SUP-" + DateTime.Now.ToString("yyyyMMddHHmmssfff") : txtSupplierName.Text.Trim(),
                    name = name,
                    contactPerson = null,
                    phone = txtPhone.Text.Trim(),
                    email = txtEmail.Text.Trim()
                });
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Không lưu được nhà cung cấp", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}