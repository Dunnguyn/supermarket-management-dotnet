using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Threading.Tasks;

namespace Shopmanagement
{
    /// <summary>
    /// Report rows are requested from the authenticated Web API so the report UI
    /// reads the same database and authorization rules as the rest of the application.
    /// </summary>
    public static class ReportData
    {
        public static async Task<DataTable> GetProductsAsync()
        {
            var rows = await BackendApiClient.GetAsync<List<ProductReportRowModel>>("reports/products");
            return ToDataTable("dtProducts", rows);
        }

        public static async Task<DataTable> GetInventoryAsync()
        {
            var rows = await BackendApiClient.GetAsync<List<InventoryReportRowModel>>("reports/inventory");
            return ToDataTable("Product", rows);
        }

        public static async Task<DataTable> GetSuppliersAsync()
        {
            var rows = await BackendApiClient.GetAsync<List<SupplierReportRowModel>>("reports/suppliers");
            return ToDataTable("Supplier", rows);
        }

        public static async Task<DataTable> GetEmployeesAsync()
        {
            var rows = await BackendApiClient.GetAsync<List<EmployeeReportRowModel>>("reports/employees");
            return ToDataTable("Employee", rows);
        }

        private static DataTable ToDataTable<T>(string tableName, IList<T> rows)
        {
            var table = new DataTable(tableName);
            PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public);
            foreach (PropertyInfo property in properties)
            {
                Type columnType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                table.Columns.Add(property.Name, columnType);
            }

            if (rows == null) return table;
            foreach (T item in rows)
            {
                DataRow row = table.NewRow();
                foreach (PropertyInfo property in properties)
                {
                    object value = property.GetValue(item, null);
                    row[property.Name] = value ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }
            return table;
        }
    }
}