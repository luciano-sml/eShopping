using MassTransit;
using Ordering.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ordering.Infrastructure.EventBus
{
    public class PaymentCompletedConsumer : IConsumer<PaymentCompletedEvent>
    {
        private readonly OrderContext _db;
        public PaymentCompletedConsumer(OrderContext db)
        {
            _db = db;
        }
        public async Task Consume(ConsumeContext<PaymentCompletedEvent> context)
        {
            var message = context.Message;
            // Find the corresponding order
            var order = await _db.Orders.FindAsync(message.OrderId);
            if (order == null)
            {
                // Order not found (perhaps it was deleted or invalid) – nothing to do
                return;
            }
            // Update order status to Completed/Paid
            order.MarkAsPaid();
            // Optionally, store PaymentId or other info
            // order.PaymentId = message.PaymentId; (assume Order has such a field if needed)
            await _db.SaveChangesAsync();
            // We might publish an event like OrderPaidEvent for other services (e.g., Shipping) here, or do it after SaveChanges.
            // For now, let's assume Shipping also listens to OrderCreated but would only act when payment is done.
        }
    }
}
