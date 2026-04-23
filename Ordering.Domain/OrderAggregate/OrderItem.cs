using System.ComponentModel.DataAnnotations;

namespace eShop.Ordering.Domain.AggregatesModel.OrderAggregate;

public class OrderItem
{
    public int Id { get; set; }           // Primary key for EF (could be composite of OrderId+ProductId, but simpler as surrogate key)
    public int OrderId { get; set; }      // Foreign key to containing Order
    public int ProductId { get; set; }    // ID of the product (from Catalog service) that was purchased
    public string ProductName { get; set; }   // Snapshot of the product name at time of order
    public decimal UnitPrice { get; set; }    // Price per unit at time of order
    public int Quantity { get; set; }         // Quantity of this product in the order
    public Order Order { get; set; }      // Navigation back to Order (for EF relations)
}