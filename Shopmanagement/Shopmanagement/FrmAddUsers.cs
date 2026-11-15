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
    public partial class FrmAddUsers : Form
    {
        public FrmAddUsers()
        {
            InitializeComponent();
            Load += LoadRoles;
            btnSave.Click += CreateUser_Click;
        }

        private void LoadRoles(object sender, EventArgs e)
        {
            cboRole.DataSource = new System.Collections.Generic.List<RoleModel>
            {
                new RoleModel { code = "ADMIN", name = "Quản trị viên" },
                new RoleModel { code = "MANAGER", name = "Quản lý" },
                new RoleModel { code = "CASHIER", name = "Thu ngân" },
                new RoleModel { code = "STOCKKEEPER", name = "Thủ kho" }
            };
            cboRole.DisplayMember = "name";
            cboRole.ValueMember = "code";
        }
        private async void CreateUser_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtEmployee.Text) || String.IsNullOrWhiteSpace(txtUsername.Text) || cboRole.SelectedValue == null)
            {
                MessageBox.Show("Nhập tên nhân viên, username và chọn role.", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string password = BackendApiClient.AskForPassword(this);
            if (password == null) return;
            if (password.Length < 10)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 10 ký tự.", "Mật khẩu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                await BackendApiClient.PostAsync<CreateUserRequestModel, IdResponseModel>("users", new CreateUserRequestModel
                {
                    employeeCode = "E-" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                    fullName = txtEmployee.Text.Trim(), username = txtUsername.Text.Trim(), password = password,
                    phone = txtPhone.Text.Trim(), roleCode = Convert.ToString(cboRole.SelectedValue)
                });
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Không tạo được tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
