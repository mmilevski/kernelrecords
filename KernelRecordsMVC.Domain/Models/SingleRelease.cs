using KernelRecordsMVC.Models;

namespace KernelRecordsMVC.Domain.Models;

public class SingleRelease
{
    public long ReleaseId { get; set; }

    public string Duration { get; set; } = null!;

    public Release Release { get; set; } = null!;
    
}