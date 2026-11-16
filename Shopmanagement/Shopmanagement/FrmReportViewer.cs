using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;

namespace Shopmanagement
{
    /// <summary>
    /// Cửa sổ hiển thị báo cáo Crystal Reports. Viết hoàn toàn bằng code, không có Designer.
    /// Dùng: FrmReportViewer.OpenReport("ProductsReport.rpt", dữ_liệu, "Tiêu đề", this);
    /// </summary>
    public class FrmReportViewer : Form
    {
        private readonly CrystalReportViewer viewer = new CrystalReportViewer();
        private readonly ReportDocument report;

        public FrmReportViewer(ReportDocument report, string title)
        {
            this.report = report;

            Text = title;
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;

            viewer.Dock = DockStyle.Fill;
            viewer.ShowGroupTreeButton = false;
            viewer.ReportSource = report;
            Controls.Add(viewer);
        }

        /// <summary>
        /// Mở file .rpt trong thư mục Reports (cạnh file .exe), nạp dữ liệu và hiển thị.
        /// Nếu chưa có file .rpt thì báo cho người dùng biết (không làm chương trình sập).
        /// </summary>
        public static void OpenReport(string rptFileName, DataTable data, string title, IWin32Window owner)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", rptFileName);
            if (!File.Exists(path))
            {
                MessageBox.Show(
                    "Không tìm thấy file báo cáo trong thư mục output:\n" + path +
                    "\n\nKiểm tra file .rpt được khai báo Content với CopyToOutputDirectory=PreserveNewest, sau đó Clean/Rebuild project.",
                    "Thiếu file báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var doc = new ReportDocument();
            doc.Load(path);
            doc.SetDataSource(data);

            using (var form = new FrmReportViewer(doc, title))
            {
                form.ShowDialog(owner);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            report.Close();
            report.Dispose();
        }
    }
}
