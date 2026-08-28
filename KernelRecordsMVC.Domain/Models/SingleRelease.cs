namespace KernelRecordsMVC.Models;

public class SingleRelease
{
    public long ReleaseId { get; set; }

    public string Duration { get; set; } = null!;

    public Release Release { get; set; } = null!;

    public ICollection<SingleFeature> SingleFeatures { get; set; }
        = new List<SingleFeature>();
}