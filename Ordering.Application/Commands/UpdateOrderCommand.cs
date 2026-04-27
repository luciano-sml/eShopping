using MediatR;
using Ordering.Domain.Enum;
using Ordering.Domain.OrderAggregate;
using Ordering.Domain.ValueObject;

namespace Ordering.Application.Commands;

public class UpdateOrderCommand : IRequest
{
    public int Id { get; set; }                     // Unique identifier for the order  
    public string BuyerId { get; set; }              // ID of the user who placed the order (could be a GUID or username)
    public DateTime OrderDate { get; set; }          // When the order was placed
    public OrderStatus Status { get; set; }          // Current status of the order
    public string ShippingAddress { get; set; }      // Shipping address as a simple string (for simplicity; could be a complex type)
    public decimal TotalPrice { get; set; }          // Total price of the order (could be computed, but we store for record)
    public Address Address { get; set; }                // Complex type for address details (optional, could be used instead of ShippingAddress)    
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();  // Items in this order

}