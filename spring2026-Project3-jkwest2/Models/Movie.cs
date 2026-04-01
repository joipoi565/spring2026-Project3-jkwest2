using System.ComponentModel.DataAnnotations;

namespace spring2026_Project3_jkwest2.Models;

public class Movie
{
    public int Id { get; set; }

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

    public byte[]? Poster { get; set; }

    [Display(Name = "Poster Content Type")]
    [StringLength(100)]
    public string? PosterContentType { get; set; }

    public ICollection<ActorMovie> ActorMovies { get; set; } = new List<ActorMovie>();
}
