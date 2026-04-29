using Ordering.Domain.Enum;
using Ordering.Domain.ValueObject;
using System.ComponentModel.DataAnnotations;

namespace Ordering.Domain.OrderAggregate;

public class Order : IAggregateRoot
{
    public int Id { get; set; }                      // Primary key
    [Required]
    public string BuyerId { get; set; }              // ID of the user who placed the order (could be a GUID or username)
    public DateTime OrderDate { get; set; }          // When the order was placed
    public OrderStatus Status { get; set; }          // Current status of the order
    public string ShippingAddress { get; set; }      // Shipping address as a simple string (for simplicity; could be a complex type)
    public decimal TotalPrice { get; set; }          // Total price of the order (could be computed, but we store for record)
    public Address Address { get; set; }                // Complex type for address details (optional, could be used instead of ShippingAddress)    
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();  // Items in this order



    public void Cancel()
    {
        if (Status == OrderStatus.Cancelled)
        {
            throw new InvalidOperationException("Order is already cancelled.");
        }
        Status = OrderStatus.Cancelled;
    }   

    public void MarkAsPaid()
    {
        if (Status != OrderStatus.Pending)
        {
            throw new InvalidOperationException("Only pending orders can be marked as paid.");
        }
        Status = OrderStatus.Completed;
    }

    public void AddItem(int productId, string productName, decimal unitPrice, int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.");
        }
        var orderItem = new OrderItem
        {
            ProductId = productId,
            ProductName = productName,
            UnitPrice = unitPrice,
            Quantity = quantity
        };
        OrderItems.Add(orderItem);
        TotalPrice += unitPrice * quantity; // Update total price when adding an item
    }
}

