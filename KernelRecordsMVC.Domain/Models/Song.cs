namespace KernelRecordsMVC.Models;

public class Song
{
    public long SongId { get; set; }

    public string SongName { get; set; } = null!;

    public string SongDuration { get; set; } = null!;

    public ICollection<AlbumSong> AlbumSongs { get; set; }
        = new List<AlbumSong>();

    public ICollection<SongArtist> SongArtists { get; set; }
        = new List<SongArtist>();

    public ICollection<SingleFeature> SingleFeatures { get; set; }
        = new List<SingleFeature>();
}