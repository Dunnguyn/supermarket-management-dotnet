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
    public partial class users : Form
    {
        public users()
        {
            InitializeComponent();
            btnExport.Click += BtnExport_Click;
            Load += async (sender, args) => await LoadUsersAsync();
            txtSearchUsers.KeyDown += async (sender, args) => { if (args.KeyCode == Keys.Enter) await LoadUsersAsync(); };
            btnAddUsers.Click += async (sender, args) =>
            {
                using (var dialog = new FrmAddUsers())
                    if (dialog.ShowDialog(this) == DialogResult.OK) await LoadUsersAsync();
            };
            btnDelete.Click += async (sender, args) => await DisableSelectedAsync();
            BackendApiClient.AttachNavigation(this);
        }

        private async Task LoadUsersAsync()
        {
            try { dataGridView1.DataSource = await BackendApiClient.GetListAsync<UserModel>("users"); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Không tải được người dùng", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private async Task DisableSelectedAsync()
        {
            if (dataGridView1.CurrentRow == null) return;
            var row = dataGridView1.CurrentRow.DataBoundItem as UserModel;
            if (row == null) return;
            var id = row.user_account_id;
            if (MessageBox.Show("Vô hiệu hóa tài khoản đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { await BackendApiClient.PutAsync("users/" + id + "/status?status=DISABLED"); await LoadUsersAsync(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Không cập nhật được tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async void BtnExport_Click(object sender, EventArgs e)
        {
            try
            {
                var data = await ReportData.GetEmployeesAsync();
                FrmReportViewer.OpenReport("Users.rpt", data, "Employee report", this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không xuất được báo cáo:\n" + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
