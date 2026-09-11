using KernelRecordsMVC.Domain.Models;

namespace KernelRecordsMVC.Models;

public class AlbumSong
{
    public long AlbumId { get; set; }

    public long SongId { get; set; }

    public Album Album { get; set; } = null!;

    public Song Song { get; set; } = null!;
}