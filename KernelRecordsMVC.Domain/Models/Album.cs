namespace KernelRecordsMVC.Models;

public class Album
{
    public long ReleaseId { get; set; }

    public Release Release { get; set; } = null!;

    public ICollection<AlbumSong> AlbumSongs { get; set; }
        = new List<AlbumSong>();
}