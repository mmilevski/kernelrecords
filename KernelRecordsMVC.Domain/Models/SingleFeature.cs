namespace KernelRecordsMVC.Models;

public class SingleFeature
{
    public long SingleId { get; set; }

    public long SongId { get; set; }

    public SingleRelease Single { get; set; } = null!;

    public Song Song { get; set; } = null!;
}