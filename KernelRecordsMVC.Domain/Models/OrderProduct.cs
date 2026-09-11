using KernelRecordsMVC.Domain.Enums;

namespace KernelRecordsMVC.Models;

public class OrderProduct
{
    public long OrderId { get; set; }

    public long ProductId { get; set; }

    public decimal PriceAtPurchase { get; set; }

    public long Quantity { get; set; }

    public Order Order { get; set; } = null!;

    public Product Product { get; set; } = null!;
}