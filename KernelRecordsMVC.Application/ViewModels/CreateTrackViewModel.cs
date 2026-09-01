using System.ComponentModel.DataAnnotations;

namespace KernelRecordsMVC.Application.ViewModels;

public class CreateTrackViewModel
{
    [Required]
    [Display(Name = "Track Name")]
    public string SongName { get; set; } = string.Empty;


    [Required]
    [Display(Name = "Duration")]
    public string SongDuration { get; set; } = string.Empty;


    [Display(Name = "Track Artists")]
    public List<long> ArtistIds { get; set; } = new();
}