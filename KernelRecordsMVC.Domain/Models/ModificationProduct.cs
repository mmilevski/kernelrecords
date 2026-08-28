namespace KernelRecordsMVC.Models;

public class ModificationProduct
{
    public long ModificationId { get; set; }

    public long ProductId { get; set; }

    public Modification Modification { get; set; } = null!;

    public Product Product { get; set; } = null!;
}