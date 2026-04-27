using MassTransit;
using Ordering.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ordering.Infrastructure.EventBus
{
    public class PaymentFailedConsumer : IConsumer<PaymentFailedEvent>
    {
        private readonly OrderContext _db;
        public PaymentFailedConsumer(OrderContext db)
        {
            _db = db;
        }
        public async Task Consume(ConsumeContext<PaymentFailedEvent> context)
        {
            var message = context.Message;
            var order = await _db.Orders.FindAsync(message.OrderId);
            if (order == null) return;
            // Cancel the order due to payment failure
            order.Cancel();
            await _db.SaveChangesAsync();
            // Optionally, we could also publish an OrderCancelled event or similar.
            // Also, we might notify the user through another service (Email/SMS).
        }
    }
}
