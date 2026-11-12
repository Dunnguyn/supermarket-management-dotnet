using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;
using Supermarket.Api.Data;

namespace Supermarket.Api.Controllers
{
    [Authorize(Roles = "ADMIN,MANAGER"), RoutePrefix("api/dashboard")]
    public class DashboardController : ApiController
    {
        // Dashboard dates represent Vietnam calendar dates; database timestamps are stored in UTC.
        private static readonly TimeZoneInfo VietnamTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");

        [HttpGet, Route("")]
        public async Task<IHttpActionResult> Get(DateTime? date = null)
        {
            DateTime localDay = (date ?? TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, VietnamTimeZone)).Date;
            DateTime localStart = DateTime.SpecifyKind(localDay, DateTimeKind.Unspecified);
            DateTime fromUtc = TimeZoneInfo.ConvertTimeToUtc(localStart, VietnamTimeZone);
            DateTime toUtc = TimeZoneInfo.ConvertTimeToUtc(localStart.AddDays(1), VietnamTimeZone);
            DateTime weekStartUtc = TimeZoneInfo.ConvertTimeToUtc(localStart.AddDays(-6), VietnamTimeZone);

            // These cards and tables back the Dashboard form: revenue/orders, stock counts,
            // seven-day sales chart, category chart, top products and low-stock table.
            DataTable cards = await Sql.Query(
                "SELECT " +
                "(SELECT CAST(ISNULL(SUM(total_amount),0) AS decimal(18,2)) FROM dbo.Sale WHERE status='COMPLETED' AND completed_at>=@from AND completed_at<@to) revenue," +
                "(SELECT COUNT(*) FROM dbo.Sale WHERE status='COMPLETED' AND completed_at>=@from AND completed_at<@to) orders," +
                "(SELECT COUNT(*) FROM dbo.Product p JOIN dbo.Inventory i ON i.product_id=p.product_id WHERE p.is_active=1 AND i.quantity_on_hand>0) products," +
                "(SELECT COUNT(*) FROM dbo.Product p JOIN dbo.Inventory i ON i.product_id=p.product_id WHERE p.is_active=1 AND i.quantity_on_hand>0 AND i.quantity_on_hand<=p.minimum_stock) low_stock," +
                "(SELECT COUNT(*) FROM dbo.Product p JOIN dbo.Inventory i ON i.product_id=p.product_id WHERE p.is_active=1 AND i.quantity_on_hand<=0) out_of_stock",
                Sql.P("@from", fromUtc), Sql.P("@to", toUtc));

            DataTable overview = await Sql.Query(
                "SELECT CONVERT(date,DATEADD(hour,7,completed_at)) sale_date,SUM(total_amount) revenue,COUNT(*) orders " +
                "FROM dbo.Sale WHERE status='COMPLETED' AND completed_at>=@from AND completed_at<@to " +
                "GROUP BY CONVERT(date,DATEADD(hour,7,completed_at)) ORDER BY sale_date",
                Sql.P("@from", weekStartUtc), Sql.P("@to", toUtc));

            var salesByDay = overview.Rows.Cast<DataRow>().ToDictionary(
                row => Convert.ToDateTime(row["sale_date"]).Date,
                row => new { revenue = row["revenue"], orders = row["orders"] });
            var salesOverview = Enumerable.Range(0, 7).Select(offset =>
            {
                DateTime salesDate = localDay.AddDays(-6 + offset);
                object revenue;
                object orders;
                if (salesByDay.TryGetValue(salesDate, out var value))
                {
                    revenue = value.revenue;
                    orders = value.orders;
                }
                else
                {
                    revenue = 0m;
                    orders = 0;
                }
                return new { date = salesDate, revenue, orders };
            }).ToList();

            DataTable byCategory = await Sql.Query(
                "SELECT c.category_id,c.name category_name,SUM(si.line_subtotal) revenue " +
                "FROM dbo.Sale s JOIN dbo.SaleItem si ON si.sale_id=s.sale_id " +
                "JOIN dbo.Product p ON p.product_id=si.product_id JOIN dbo.Category c ON c.category_id=p.category_id " +
                "WHERE s.status='COMPLETED' AND s.completed_at>=@from AND s.completed_at<@to " +
                "GROUP BY c.category_id,c.name ORDER BY revenue DESC",
                Sql.P("@from", fromUtc), Sql.P("@to", toUtc));

            DataTable topProducts = await Sql.Query(
                "SELECT TOP 10 p.sku,p.name,SUM(si.quantity) quantity_sold,SUM(si.line_subtotal) revenue " +
                "FROM dbo.Sale s JOIN dbo.SaleItem si ON si.sale_id=s.sale_id JOIN dbo.Product p ON p.product_id=si.product_id " +
                "WHERE s.status='COMPLETED' AND s.completed_at>=@from AND s.completed_at<@to " +
                "GROUP BY p.sku,p.name ORDER BY quantity_sold DESC,revenue DESC",
                Sql.P("@from", fromUtc), Sql.P("@to", toUtc));

            DataTable lowStock = await Sql.Query(
                "SELECT TOP 20 p.sku,p.name,i.quantity_on_hand,p.minimum_stock " +
                "FROM dbo.Product p JOIN dbo.Inventory i ON i.product_id=p.product_id " +
                "WHERE p.is_active=1 AND i.quantity_on_hand>0 AND i.quantity_on_hand<=p.minimum_stock " +
                "ORDER BY i.quantity_on_hand,p.name");

            var row0 = cards.Rows[0];
            return Ok(new
            {
                date = localDay,
                revenue = row0["revenue"],
                orders = row0["orders"],
                productCount = row0["products"],
                lowStockCount = row0["low_stock"],
                outOfStockCount = row0["out_of_stock"],
                salesOverview,
                salesByCategory = byCategory,
                topSellingProducts = topProducts,
                lowStockAlerts = lowStock
            });
        }
    }
}
