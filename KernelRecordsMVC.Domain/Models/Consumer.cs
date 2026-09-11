namespace KernelRecordsMVC.Models;

public class Consumer
{
    public long UserId { get; set; }

    public long PointsCollected { get; set; }

    public User User { get; set; } = null!;
}