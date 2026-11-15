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
    public partial class Sales : Form
    {
        public Sales()
        {
            InitializeComponent();
            Load += async (sender, args) => await LoadSalesAsync();
            txtOrderSearch.KeyDown += async (sender, args) => { if (args.KeyCode == Keys.Enter) await LoadSalesAsync(); };
            BackendApiClient.AttachNavigation(this);
        }

        private async Task LoadSalesAsync()
        {
            try { dataGridView1.DataSource = await BackendApiClient.GetListAsync<SaleModel>("sales?page=1&pageSize=100"); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Không tải được lịch sử bán hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {

        }
    }
}
