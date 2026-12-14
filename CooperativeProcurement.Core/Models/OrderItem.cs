namespace CooperativeProcurement.Core.Models;

public class OrderItem
{
    public Guid ID { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice => Quantity * UnitPrice;

    public bool IsValid() => !string.IsNullOrWhiteSpace(Name) && Quantity > 0 && UnitPrice >= 0;
}
