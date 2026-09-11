using KernelRecordsMVC.Domain.Enums;

namespace KernelRecordsMVC.Models;

public class Admin
{
    public long UserId { get; set; }

    public AdminType Type { get; set; }

    public decimal DiscountPercentage { get; set; }

    public User User { get; set; } = null!;

    public ICollection<Modification> Modifications { get; set; }
        = new List<Modification>();
}