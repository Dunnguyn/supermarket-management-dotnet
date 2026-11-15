using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Shopmanagement
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            Load += Dashboard_Load;
            BackendApiClient.AttachNavigation(this);
        }

        private async void Dashboard_Load(object sender, EventArgs e)
        {
            try
            {
                var data = await BackendApiClient.GetAsync<DashboardModel>("dashboard");
                if (data == null) return;
                cardRevenueValue.Text = "₫" + data.revenue.ToString("N0", CultureInfo.GetCultureInfo("vi-VN"));
                cardOrdersValue.Text = data.orders.ToString();
                cardProductsValue.Text = data.productCount.ToString();
                cardLowStockValue.Text = data.lowStockCount.ToString();
                dataGridViewtopsellingproduct.DataSource = data.topSellingProducts;
                dataGridViewlowstockalert.DataSource = data.lowStockAlerts;
                BindSalesChart(data.salesOverview);
                BindCategoryChart(data.salesByCategory);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không tải được Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BindSalesChart(System.Collections.Generic.List<SalesOverviewModel> rows)
        {
            chart1.Series.Clear();
            var series = new Series("Doanh thu") { ChartType = SeriesChartType.Line, BorderWidth = 3, XValueType = ChartValueType.String };
            if (rows != null)
                foreach (var row in rows)
                    series.Points.AddXY(row.date.ToString("dd/MM"), (double)row.revenue);
            chart1.Series.Add(series);
        }

        private void BindCategoryChart(System.Collections.Generic.List<CategoryRevenueModel> rows)
        {
            chart2.Series.Clear();
            var series = new Series("Danh mục") { ChartType = SeriesChartType.Pie, IsValueShownAsLabel = true };
            if (rows != null)
                foreach (var row in rows)
                    series.Points.AddXY(row.category_name, (double)row.revenue);
            chart2.Series.Add(series);
        }
    }
}