using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using S = Marketplace.Common.BusinessModels.Enums.OrderStatusEnum;

namespace Marketplace.Business.Services;

public class OrderWorkflowService : IOrderWorkflowService
{
    public static readonly IReadOnlyList<OrderAction> Actions = new OrderAction[]
    {
        new("Отправить в обработку", false, new[] { S.Created }, new[] { S.ProcessingSubmitted, S.Approved }),
        new("Отменить заказ", false, new[] { S.Created, S.Approved }, new[] { S.Canceled }, true),
        new("Оплатить", false, new[] { S.InvoiceIssued }, new[] { S.Paid }),
        new("Отказаться от оплаты", false, new[] { S.InvoiceIssued }, new[] { S.PaymentRefused }, true),
        new("Подтвердить получение", false, new[] { S.Delivering }, new[] { S.Delivered }),
        new("Выставить счёт", true, new[] { S.Approved }, new[] { S.InvoiceIssued }),
        new("Запустить доставку", true, new[] { S.Paid }, new[] { S.DeliveryScheduled, S.Delivering }),
        new("Отменить заказ", true, new[] { S.Created, S.Approved, S.InvoiceIssued }, new[] { S.Canceled }, true),
        new("Закрыть заказ", true, new[] { S.Delivered, S.PaymentRefused }, new[] { S.Closed }),
    };

    private readonly IOrderWorkflowRepository _workflow;
    private readonly IOrderRepository _orders;
    private readonly IClientSession _client;
    private readonly IAdminSession _admin;

    public OrderWorkflowService(IOrderWorkflowRepository workflow, IOrderRepository orders,
        IClientSession client, IAdminSession admin)
    {
        _workflow = workflow;
        _orders = orders;
        _client = client;
        _admin = admin;
    }

    public IReadOnlyList<OrderAction> GetActions(OrderStatusEnum status, bool forAdmin) =>
        Actions.Where(a => a.ByAdmin == forAdmin && a.From.Contains(status)).ToList();

    public void PerformByClient(int orderId, OrderAction action)
    {
        var clientId = _client.RequireClientId();
        if (action.ByAdmin || _orders.GetOrder(orderId)?.Client.Id != clientId)
        {
            throw new UnauthorizedAccessException("Недостаточно прав для этого действия.");
        }

        Apply(orderId, action);
    }

    public void PerformByAdmin(int orderId, OrderAction action)
    {
        _admin.EnsureAdmin();
        if (!action.ByAdmin)
        {
            throw new UnauthorizedAccessException("Это действие выполняет клиент.");
        }

        Apply(orderId, action);
    }

    public IReadOnlyList<Order> GetAllOrders()
    {
        _admin.EnsureAdmin();
        return _workflow.GetAll().Select(ShopService.ToModel).ToList();
    }

    public int GetLoyaltyPercent() => LoyaltyProgram.Percent(_workflow.GetRedeemedTotal(_client.RequireClientId()));

    // Принимаются только действия из таблицы, чтобы нельзя было задать произвольный переход.
    private void Apply(int orderId, OrderAction action)
    {
        if (!Actions.Contains(action))
        {
            throw new UnauthorizedAccessException("Неизвестное действие.");
        }

        _workflow.Transition(orderId, action.From, action.To, action.ReturnStock);
    }
}
