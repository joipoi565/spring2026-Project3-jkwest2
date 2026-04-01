using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace spring2026_Project3_jkwest2.ViewModels;

public class MovieFormViewModel
{
    public int? Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Url]
    [Display(Name = "IMDB Link")]
    [StringLength(400)]
    public string ImdbUrl { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string Genre { get; set; } = string.Empty;

    [Range(1888, 2100)]
    [Display(Name = "Year of Release")]
    public int ReleaseYear { get; set; }

    [Display(Name = "Poster Upload")]
    public IFormFile? PosterFile { get; set; }

    public string? ExistingPosterDataUrl { get; set; }
}
