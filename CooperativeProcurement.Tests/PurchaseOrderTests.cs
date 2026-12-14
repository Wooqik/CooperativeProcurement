using CooperativeProcurement.Core.Models;
using FluentAssertions;

namespace CooperativeProcurement.Tests;

public class PurchaseOrderTests
{
    [Fact]
    public void CalculateTotal_SumsPositionsAndHandlesEmptyOrder()
    {
        var order = new PurchaseOrder();
        order.CalculateTotal().Should().Be(0m);
        order.Items = [new() { Quantity = 2, UnitPrice = 1.25m }, new() { Quantity = 3, UnitPrice = 4m }];

        order.CalculateTotal().Should().Be(14.5m);
        order.TotalAmount.Should().Be(14.5m);
    }

    [Fact]
    public void IsValid_RequiresSupplierAndValidPositions()
    {
        var order = new PurchaseOrder();
        order.IsValid().Should().BeFalse();
        order.SupplierName = "Supplier";
        order.IsValid().Should().BeFalse();
        order.Items = [new() { Name = "Tea", Quantity = -1, UnitPrice = 1m }];
        order.IsValid().Should().BeFalse();
        order.Items[0].Quantity = 1;
        order.IsValid().Should().BeTrue();
        order.Items = [null!];
        order.IsValid().Should().BeFalse();
    }

    [Theory]
    [InlineData(OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Delivered)]
    public void ChangeStatus_RejectsChangesToClosedOrders(OrderStatus closedStatus)
    {
        var order = new PurchaseOrder();
        order.ChangeStatus(closedStatus);
        Action change = () => order.ChangeStatus(OrderStatus.Processing);
        change.Should().Throw<InvalidOperationException>();
        order.Status.Should().Be(closedStatus);
    }
}

public class OrderItemTests
{
    [Fact]
    public void TotalPrice_MultipliesQuantityAndPrice()
    {
        var item = new OrderItem { Quantity = 3, UnitPrice = 2.75m };
        item.TotalPrice.Should().Be(8.25m);
    }

    [Theory]
    [InlineData("Tea", 1, 0, true)]
    [InlineData("", 1, 5, false)]
    [InlineData("Tea", 0, 5, false)]
    [InlineData("Tea", 1, -1, false)]
    public void IsValid_ChecksNameQuantityAndPrice(string name, int quantity, int price, bool expected)
    {
        var item = new OrderItem { Name = name, Quantity = quantity, UnitPrice = price };
        item.IsValid().Should().Be(expected);
    }
}
