using System;
using System.Collections.Generic;
using System.Text;

namespace Ordering.Infrastructure.EventBus
{
    public class PaymentCompletedEvent
    {
        public int OrderId { get; set; }
        public string PaymentId { get; set; }
        public DateTime PaidOn { get; set; }
    }
}
