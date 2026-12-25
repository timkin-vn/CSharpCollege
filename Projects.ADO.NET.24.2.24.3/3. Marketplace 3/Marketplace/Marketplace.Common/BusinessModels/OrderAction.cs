using Marketplace.Common.BusinessModels.Enums;

namespace Marketplace.Common.BusinessModels;

public record OrderAction(string Title, bool ByAdmin, OrderStatusEnum[] From, OrderStatusEnum[] To, bool ReturnStock = false);
