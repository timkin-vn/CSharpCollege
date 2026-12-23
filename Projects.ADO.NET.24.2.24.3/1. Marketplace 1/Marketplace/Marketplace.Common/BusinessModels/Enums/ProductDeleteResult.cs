namespace Marketplace.Common.BusinessModels.Enums;

public enum ProductDeleteResult
{
    NotFound,

    /// <summary>Товар физически удалён из БД.</summary>
    Deleted,

    /// <summary>Товар есть в заказах: он скрыт и деактивирован, история заказов не затронута.</summary>
    Deactivated,
}
