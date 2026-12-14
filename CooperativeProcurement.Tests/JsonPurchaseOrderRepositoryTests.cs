using CooperativeProcurement.Core.Models;
using CooperativeProcurement.Infrastructure.Repositories;
using FluentAssertions;

namespace CooperativeProcurement.Tests;

public class JsonPurchaseOrderRepositoryTests
{
    [Fact]
    public void Save_PersistsNewAndUpdatedOrders()
    {
        var directory = Directory.CreateTempSubdirectory("coop-tests-");
        try
        {
            var path = Path.Combine(directory.FullName, "orders.json");
            var repository = new JsonPurchaseOrderRepository(path);
            repository.GetAll().Should().BeEmpty();
            repository.GetById(Guid.NewGuid()).Should().BeNull();

            var order = new PurchaseOrder { ID = Guid.NewGuid(), SupplierName = "Supplier" };
            repository.Save(order);
            order.ChangeStatus(OrderStatus.Processing);
            repository.Save(order);

            var reopened = new JsonPurchaseOrderRepository(path);
            reopened.GetAll().Should().ContainSingle().Which.Status.Should().Be(OrderStatus.Processing);
            reopened.GetById(order.ID)!.SupplierName.Should().Be("Supplier");
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
