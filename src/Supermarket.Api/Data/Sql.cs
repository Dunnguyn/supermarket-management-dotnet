using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
namespace Supermarket.Api.Data {
 public static class Sql {
  private static string ConnectionString { get { return ConfigurationManager.ConnectionStrings["Supermarket"].ConnectionString; } }
  public static SqlParameter P(string name, object value) { return new SqlParameter(name, value ?? System.DBNull.Value); }
  public static async Task<DataTable> Query(string sql, params SqlParameter[] parameters) {
   using (var cn = new SqlConnection(ConnectionString)) using (var cmd = new SqlCommand(sql, cn)) {
    if (parameters != null) cmd.Parameters.AddRange(parameters); await cn.OpenAsync(); using (var reader = await cmd.ExecuteReaderAsync()) { var table = new DataTable(); table.Load(reader); return table; }
   }
  }
  public static async Task<int> Execute(string sql, params SqlParameter[] parameters) {
   using (var cn = new SqlConnection(ConnectionString)) using (var cmd = new SqlCommand(sql, cn)) { if (parameters != null) cmd.Parameters.AddRange(parameters); await cn.OpenAsync(); return await cmd.ExecuteNonQueryAsync(); }
  }
  public static async Task<object> Scalar(string sql, params SqlParameter[] parameters) {
   using (var cn = new SqlConnection(ConnectionString)) using (var cmd = new SqlCommand(sql, cn)) { if (parameters != null) cmd.Parameters.AddRange(parameters); await cn.OpenAsync(); return await cmd.ExecuteScalarAsync(); }
  }
  public static async Task<SqlConnection> Open() { var cn = new SqlConnection(ConnectionString); await cn.OpenAsync(); return cn; }
 }
}