using System;
using System.Collections.Generic;
using System.Text;

namespace Ordering.Infrastructure.EventBus
{
    public class PaymentFailedEvent
    {
        public int OrderId { get; set; }
        public string Reason { get; set; }
        public DateTime FailedOn { get; set; }
    }
}
