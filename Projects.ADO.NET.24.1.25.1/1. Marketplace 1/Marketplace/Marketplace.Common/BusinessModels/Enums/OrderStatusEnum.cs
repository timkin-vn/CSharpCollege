using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Text;

namespace Marketplace.Common.BusinessModels.Enums
{
    public enum OrderStatusEnum
    {
        None,
        Created = 1,
        ProcessingSubmitted = 2,
        Approved = 3,
        InvoiceIssued = 4,
        Paid = 5,
        PaymentRefused = 6,
        DeliveryScheduled = 7,
        Delivering = 8,
        Delivered = 9,
        Canceled = 10,
        Closed = 11,
    }
}
