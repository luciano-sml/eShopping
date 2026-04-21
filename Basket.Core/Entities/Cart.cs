using System;
using System.Collections.Generic;
using System.Text;

namespace Basket.Domain.Entities
{
    public class Cart
    {
        public string BuyerId { get; set; } = string.Empty;   // The user ID to whom this basket belongs
        public List<CartItem> Items { get; set; } = new List<CartItem>();
    }
}
