using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Tracing;
using System.Text;

namespace Marketplace.Common.BusinessModels.Enums
{
    public enum OrderStatusEnum
    {
        [Description("Нет статуса")]
        None,

        [Description("Создан")]
        Created = 1,

        [Description("Поступил в обработку")]
        ProcessingSubmitted = 2,

        [Description("Подтвержден")]
        Approved = 3,

        [Description("Выставлен счет")]
        InvoiceIssued = 4,

        [Description("Оплачен")]
        Paid = 5,

        [Description("Отказ от оплаты")]
        PaymentRefused = 6,

        [Description("Запланирована доставка")]
        DeliveryScheduled = 7,

        [Description("Доставляется")]
        Delivering = 8,

        [Description("Доставлен")]
        Delivered = 9,

        [Description("Отменен")]
        Canceled = 10,

        [Description("Закрыт")]
        Closed = 11,
    }
}
