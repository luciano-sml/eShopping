using Ordering.Domain.Enum;

namespace Ordering.Api.OrderDto
{
    public class CreateOrderDto
    {
        public string BuyerId { get; set; }
        public string ShippingAddress { get; set; }
        public List<OrderItemDto> Items { get; set; }

       
    }
}
