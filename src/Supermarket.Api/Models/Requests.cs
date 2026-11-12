using System;
using System.Collections.Generic;
namespace Supermarket.Api.Models {
 public class LoginRequest { public string Username { get; set; } public string Password { get; set; } }
 public class RefreshRequest { public string RefreshToken { get; set; } }
 public class CategoryRequest { public string Code { get; set; } public string Name { get; set; } public string Description { get; set; } }
 public class ProductRequest { public string Sku { get; set; } public string Barcode { get; set; } public string Name { get; set; } public long CategoryId { get; set; } public long BrandId { get; set; } public int UnitId { get; set; } public decimal PurchasePrice { get; set; } public decimal SellingPrice { get; set; } public decimal MinimumStock { get; set; } public string Description { get; set; } }
 public class SupplierRequest { public string SupplierCode { get; set; } public string Name { get; set; } public string ContactPerson { get; set; } public string Phone { get; set; } public string Email { get; set; } public string Address { get; set; } }
 public class AdjustmentRequest { public long ProductId { get; set; } public string Type { get; set; } public string Reason { get; set; } public decimal Quantity { get; set; } public string Notes { get; set; } }
 public class PurchaseOrderRequest { public long SupplierId { get; set; } public string Notes { get; set; } public List<PurchaseLine> Items { get; set; } }
 public class PurchaseLine { public long ProductId { get; set; } public decimal Quantity { get; set; } public decimal UnitCost { get; set; } }
 public class CheckoutRequest { public string OrderNo { get; set; } public string PaymentMethod { get; set; } public decimal AmountPaid { get; set; } public long? CustomerId { get; set; } public string PromotionCode { get; set; } public int RedeemPoints { get; set; } public List<CartLine> Items { get; set; } }
 public class CartLine { public long ProductId { get; set; } public decimal Quantity { get; set; } }
 public class VoidRequest { public string Reason { get; set; } }
 public class ReturnRequest { public string Reason { get; set; } public List<CartLine> Items { get; set; } }
 public class UserRequest { public string EmployeeCode { get; set; } public string FullName { get; set; } public string Phone { get; set; } public string Email { get; set; } public string Username { get; set; } public string Password { get; set; } public int RoleId { get; set; } public string RoleCode { get; set; } }
 public class CustomerRequest { public string CustomerCode { get; set; } public string FullName { get; set; } public string Phone { get; set; } public string Email { get; set; } }
 public class PromotionRequest { public string Code { get; set; } public string Name { get; set; } public decimal DiscountPercent { get; set; } public DateTime StartsAt { get; set; } public DateTime EndsAt { get; set; } }
}