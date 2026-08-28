using KernelRecordsMVC.Domain.Enums;

namespace KernelRecordsMVC.Models;

public class ReleaseArtist
{
    public long ReleaseId { get; set; }

    public long ArtistId { get; set; }

    public long ReleaseOrdinal { get; set; }

    public ArtistReleaseType Type { get; set; }

    public Release Release { get; set; } = null!;

    public Artist Artist { get; set; } = null!;
}