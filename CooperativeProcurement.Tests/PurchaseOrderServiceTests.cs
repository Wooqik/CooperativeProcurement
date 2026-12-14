using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Models;
using CooperativeProcurement.Core.Services;
using FluentAssertions;
using Moq;

namespace CooperativeProcurement.Tests;

public class PurchaseOrderServiceTests
{
    private readonly Mock<IPurchaseOrderRepository> _repository = new();

    [Fact]
    public void CreateOrder_SavesPositionsAndCalculatedTotal()
    {
        var service = new PurchaseOrderService(this._repository.Object);
        var id = service.CreateOrder("Supplier", [
            new() { Name = "Tea", Quantity = 3, UnitPrice = 2.50m },
            new() { Name = "Coffee", Quantity = 2, UnitPrice = 4.25m },
        ]);

        id.Should().NotBeEmpty();
        this._repository.Verify(r => r.Save(It.Is<PurchaseOrder>(order =>
            order.ID == id && order.SupplierName == "Supplier" &&
            order.Items.Count == 2 && order.TotalAmount == 16m &&
            order.Status == OrderStatus.New)), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void CreateOrder_RejectsMissingSupplier(string? supplier)
    {
        var service = new PurchaseOrderService(this._repository.Object);
        Action create = () => service.CreateOrder(supplier!, [ValidItem()]);
        create.Should().Throw<ArgumentException>();
        this._repository.Verify(r => r.Save(It.IsAny<PurchaseOrder>()), Times.Never);
    }

    [Fact]
    public void CreateOrder_RejectsEmptyOrInvalidPositions()
    {
        var service = new PurchaseOrderService(this._repository.Object);
        Action empty = () => service.CreateOrder("Supplier", []);
        Action invalid = () => service.CreateOrder("Supplier", [new() { Name = "Tea", Quantity = 0 }]);
        Action missing = () => service.CreateOrder("Supplier", null!);
        Action nullItem = () => service.CreateOrder("Supplier", [null!]);
        empty.Should().Throw<ArgumentException>();
        invalid.Should().Throw<ArgumentException>();
        missing.Should().Throw<ArgumentNullException>();
        nullItem.Should().Throw<ArgumentException>();
        this._repository.Verify(r => r.Save(It.IsAny<PurchaseOrder>()), Times.Never);
    }

    [Fact]
    public void UpdateStatus_SavesChangedOrder()
    {
        var order = new PurchaseOrder { ID = Guid.NewGuid() };
        this._repository.Setup(r => r.GetById(order.ID)).Returns(order);
        var service = new PurchaseOrderService(this._repository.Object);

        service.UpdateStatus(order.ID, OrderStatus.Processing);

        order.Status.Should().Be(OrderStatus.Processing);
        this._repository.Verify(r => r.Save(order), Times.Once);
    }

    [Fact]
    public void UpdateStatus_RejectsMissingOrdersAndUnknownStatuses()
    {
        var service = new PurchaseOrderService(this._repository.Object);
        Action missing = () => service.UpdateStatus(Guid.NewGuid(), OrderStatus.Shipped);
        Action invalid = () => service.UpdateStatus(Guid.NewGuid(), (OrderStatus)42);
        missing.Should().Throw<KeyNotFoundException>();
        invalid.Should().Throw<ArgumentOutOfRangeException>();
        this._repository.Verify(r => r.Save(It.IsAny<PurchaseOrder>()), Times.Never);
    }

    [Fact]
    public void GetOrders_ReturnsRepositoryResults()
    {
        var order = new PurchaseOrder { ID = Guid.NewGuid() };
        this._repository.Setup(r => r.GetAll()).Returns([order]);
        this._repository.Setup(r => r.GetById(order.ID)).Returns(order);
        var service = new PurchaseOrderService(this._repository.Object);

        service.GetOrders().Should().ContainSingle().Which.Should().BeSameAs(order);
        service.GetOrder(order.ID).Should().BeSameAs(order);
    }

    private static CreateOrderItem ValidItem() => new() { Name = "Tea", Quantity = 1, UnitPrice = 1m };
}
