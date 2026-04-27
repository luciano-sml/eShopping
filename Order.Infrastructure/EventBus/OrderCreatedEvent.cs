using System;
using System.Collections.Generic;
using System.Text;

namespace Ordering.Infrastructure.EventBus
{
    public class OrderCreatedEvent
    {
        public int OrderId { get; set; }
        public string BuyerId { get; set; }
        public decimal Total { get; set; }
        public List<Item> Items { get; set; }
        public DateTime OccurredOn { get; set; }
        public class Item
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public decimal UnitPrice { get; set; }
            public int Quantity { get; set; }
        }
    }
}
