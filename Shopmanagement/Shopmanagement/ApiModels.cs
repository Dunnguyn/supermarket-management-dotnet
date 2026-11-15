using System;
using System.Collections.Generic;

namespace Shopmanagement
{
    public class ApiErrorResponse { public string message { get; set; } public string Message { get; set; } public string exceptionMessage { get; set; } }
    public class LoginRequestModel { public string username { get; set; } public string password { get; set; } }
    public class LoginResponseModel
    {
        public string accessToken { get; set; } public string refreshToken { get; set; } public string tokenType { get; set; }
        public int expiresIn { get; set; } public LoginUserModel user { get; set; }
    }
    public class LoginUserModel { public long id { get; set; } public string username { get; set; } public string role { get; set; } }
    public class IdResponseModel { public long id { get; set; } public long employeeId { get; set; } }
    public class PagedResultModel<T> { public int page { get; set; } public int pageSize { get; set; } public int totalCount { get; set; } public int allCount { get; set; } public int inStockCount { get; set; } public int lowStockCount { get; set; } public int outOfStockCount { get; set; } public List<T> items { get; set; } }

    public class CategoryModel { public long category_id { get; set; } public string code { get; set; } public string name { get; set; } public string description { get; set; } public bool is_active { get; set; } public DateTime? created_at { get; set; } public DateTime? updated_at { get; set; } }
    public class BrandModel { public long brand_id { get; set; } public string name { get; set; } public string description { get; set; } public bool is_active { get; set; } }
    public class UnitModel { public int unit_id { get; set; } public string code { get; set; } public string name { get; set; } public string symbol { get; set; } }
    public class RoleModel { public int role_id { get; set; } public string code { get; set; } public string name { get; set; } public string description { get; set; } }
    public class SupplierModel { public long supplier_id { get; set; } public string supplier_code { get; set; } public string name { get; set; } public string contact_person { get; set; } public string phone { get; set; } public string email { get; set; } public string address { get; set; } public string status { get; set; } public bool is_active { get; set; } public DateTime? created_at { get; set; } public DateTime? updated_at { get; set; } }
    public class ProductModel
    {
        public long product_id { get; set; } public string sku { get; set; } public string barcode { get; set; } public string name { get; set; }
        public long category_id { get; set; } public string category_name { get; set; } public long brand_id { get; set; } public string brand_name { get; set; }
        public int unit_id { get; set; } public string unit_name { get; set; } public decimal purchase_price { get; set; } public decimal selling_price { get; set; }
        public decimal minimum_stock { get; set; } public decimal quantity_on_hand { get; set; } public string stock_status { get; set; } public bool is_active { get; set; }
        public string description { get; set; } public DateTime? created_at { get; set; } public DateTime? updated_at { get; set; }
    }
    public class UserModel { public long user_account_id { get; set; } public string username { get; set; } public string status { get; set; } public DateTime? last_login_at { get; set; } public string role_code { get; set; } public long employee_id { get; set; } public string employee_code { get; set; } public string full_name { get; set; } public string phone { get; set; } public string email { get; set; } }
    public class NotificationModel { public long notification_id { get; set; } public string type { get; set; } public string severity { get; set; } public string title { get; set; } public string message { get; set; } public string entity_type { get; set; } public long? entity_id { get; set; } public bool is_read { get; set; } public DateTime? read_at { get; set; } public DateTime? created_at { get; set; } }
    public class SaleModel { public long sale_id { get; set; } public string order_no { get; set; } public string status { get; set; } public decimal total_amount { get; set; } public DateTime? completed_at { get; set; } public string cashier { get; set; } }
    public class DashboardModel
    {
        public DateTime date { get; set; } public decimal revenue { get; set; } public int orders { get; set; } public int productCount { get; set; }
        public int lowStockCount { get; set; } public int outOfStockCount { get; set; } public List<SalesOverviewModel> salesOverview { get; set; }
        public List<CategoryRevenueModel> salesByCategory { get; set; } public List<TopSellingProductModel> topSellingProducts { get; set; }
        public List<LowStockAlertModel> lowStockAlerts { get; set; }
    }
    public class SalesOverviewModel { public DateTime date { get; set; } public decimal revenue { get; set; } public int orders { get; set; } }
    public class CategoryRevenueModel { public long category_id { get; set; } public string category_name { get; set; } public decimal revenue { get; set; } }
    public class TopSellingProductModel { public string sku { get; set; } public string name { get; set; } public decimal quantity_sold { get; set; } public decimal revenue { get; set; } }
    public class LowStockAlertModel { public string sku { get; set; } public string name { get; set; } public decimal quantity_on_hand { get; set; } public decimal minimum_stock { get; set; } }
    public class CheckoutResponseModel { public long saleId { get; set; } public decimal subtotal { get; set; } public decimal discount { get; set; } public decimal pointsDiscount { get; set; } public int pointsEarned { get; set; } public int pointsRedeemed { get; set; } public decimal tax { get; set; } public decimal total { get; set; } public decimal change { get; set; } }

    public class CreateUserRequestModel { public string employeeCode { get; set; } public string fullName { get; set; } public string username { get; set; } public string password { get; set; } public string phone { get; set; } public string roleCode { get; set; } }
    public class CreateProductRequestModel { public string sku { get; set; } public string barcode { get; set; } public string name { get; set; } public long categoryId { get; set; } public long brandId { get; set; } public string brandName { get; set; } public int unitId { get; set; } public decimal purchasePrice { get; set; } public decimal sellingPrice { get; set; } public decimal minimumStock { get; set; } public decimal initialStock { get; set; } public string stockStatus { get; set; } public string description { get; set; } }
    public class CreateSupplierRequestModel { public string supplierCode { get; set; } public string name { get; set; } public string contactPerson { get; set; } public string phone { get; set; } public string email { get; set; } public string address { get; set; } }
    public class InventoryAdjustmentRequestModel { public long productId { get; set; } public string type { get; set; } public string reason { get; set; } public decimal quantity { get; set; } public string notes { get; set; } }
    public class InventoryAdjustmentResponseModel { public long productId { get; set; } public decimal before { get; set; } public decimal after { get; set; } }
    public class CheckoutRequestModel { public string paymentMethod { get; set; } public decimal amountPaid { get; set; } public List<CheckoutItemRequestModel> items { get; set; } }
    public class CheckoutItemRequestModel { public long productId { get; set; } public decimal quantity { get; set; } }

    public class ProductReportRowModel
    {
        public string ProductName { get; set; } public string Sku { get; set; } public string Barcode { get; set; }
        public string Category { get; set; } public string Brand { get; set; } public string PurchasePrice { get; set; }
        public string SellingPrice { get; set; } public string Stock { get; set; } public string Status { get; set; }
    }
    public class InventoryReportRowModel
    {
        public long product_id { get; set; } public string sku { get; set; } public string barcode { get; set; } public string name { get; set; }
        public long category_id { get; set; } public long brand_id { get; set; } public int unit_id { get; set; }
        public decimal purchase_price { get; set; } public decimal selling_price { get; set; } public decimal minimum_stock { get; set; }
        public string description { get; set; } public string image_path { get; set; } public bool is_active { get; set; }
        public DateTime? created_at { get; set; } public DateTime? updated_at { get; set; } public decimal quantity_on_hand { get; set; }
    }
    public class SupplierReportRowModel
    {
        public long supplier_id { get; set; } public string supplier_code { get; set; } public string name { get; set; }
        public string contact_person { get; set; } public string phone { get; set; } public string email { get; set; }
        public string address { get; set; } public string status { get; set; } public DateTime? created_at { get; set; } public DateTime? updated_at { get; set; }
    }
    public class EmployeeReportRowModel
    {
        public long employee_id { get; set; } public string employee_code { get; set; } public string full_name { get; set; }
        public string phone { get; set; } public string email { get; set; } public string status { get; set; }
        public DateTime? created_at { get; set; } public DateTime? updated_at { get; set; }
    }
}
