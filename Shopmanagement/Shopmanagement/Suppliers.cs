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
    public partial class Suppliers : Form
    {
        public Suppliers()
        {
            InitializeComponent();
            btnExport.Click += BtnExport_Click;
            Load += async (sender, args) => await LoadSuppliersAsync();
            txtSearchSupplier.KeyDown += async (sender, args) => { if (args.KeyCode == Keys.Enter) await LoadSuppliersAsync(); };
            btnAddSupplier.Click += async (sender, args) =>
            {
                using (var dialog = new FrmAddSuppliers())
                    if (dialog.ShowDialog(this) == DialogResult.OK) await LoadSuppliersAsync();
            };
            BackendApiClient.AttachNavigation(this);
        }

        public async Task LoadSuppliersAsync()
        {
            try
            {
                string q = txtSearchSupplier.Text.StartsWith("Search name", StringComparison.OrdinalIgnoreCase) ? "" : txtSearchSupplier.Text.Trim();
                dataGridView1.DataSource = await BackendApiClient.GetListAsync<SupplierModel>("suppliers?q=" + BackendApiClient.UrlEncode(q));
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Không tải được nhà cung cấp", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

       

        private async void BtnExport_Click(object sender, EventArgs e)
        {
            try
            {
                var data = await ReportData.GetSuppliersAsync();
                FrmReportViewer.OpenReport("Suppliers.rpt", data, "Suppliers report", this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không xuất được báo cáo:\n" + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
