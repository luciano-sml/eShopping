using System.Text.Json.Serialization;

namespace Ordering.Domain.Enum;

public enum OrderStatus
{
    Pending = 0,    // Order created, awaiting payment
    Completed = 1,  // Payment completed (ready for shipping)
    Cancelled = 2,  // Order cancelled (e.g., payment failed or user cancelled)
    Shipped = 3     // Order shipped to customer
}