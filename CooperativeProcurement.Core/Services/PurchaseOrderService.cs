using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Models;

namespace CooperativeProcurement.Core.Services;

public class PurchaseOrderService
{
    private readonly IPurchaseOrderRepository _repository;

    public PurchaseOrderService(IPurchaseOrderRepository repository)
    {
        this._repository = repository;
    }

    public Guid CreateOrder(string supplierName, List<CreateOrderItem> items)
    {
        if (string.IsNullOrWhiteSpace(supplierName))
            throw new ArgumentException("Укажите имя поставщика.", nameof(supplierName));

        ArgumentNullException.ThrowIfNull(items);
        if (items.Any(item => item is null))
            throw new ArgumentException("Позиция заказа не может быть пустой.", nameof(items));

        var order = new PurchaseOrder
        {
            ID = Guid.NewGuid(),
            SupplierName = supplierName,
            Items = items.Select(i => new OrderItem
            {
                ID = Guid.NewGuid(),
                Name = i.Name,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };

        if (!order.IsValid())
            throw new ArgumentException("Добавьте корректные позиции заказа.", nameof(items));

        order.CalculateTotal();
        this._repository.Save(order);
        return order.ID;
    }

    public List<PurchaseOrder> GetOrders() => this._repository.GetAll();

    public PurchaseOrder? GetOrder(Guid id) => this._repository.GetById(id);

    public void UpdateStatus(Guid id, OrderStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status), "Неизвестный статус заказа.");

        var order = this._repository.GetById(id);
        if (order == null)
            throw new KeyNotFoundException($"Заказ с ID {id} не найден.");

        order.ChangeStatus(status);
        this._repository.Save(order);
    }
}

public class CreateOrderItem
{
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
