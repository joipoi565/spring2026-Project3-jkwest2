using System.ComponentModel.DataAnnotations;

namespace spring2026_Project3_jkwest2.Models;

public class Actor
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(40)]
    public string Gender { get; set; } = string.Empty;

    [Range(1, 120)]
    public int Age { get; set; }

    [Required]
    [Url]
    [Display(Name = "IMDB Link")]
    [StringLength(400)]
    public string ImdbUrl { get; set; } = string.Empty;

    public byte[]? Photo { get; set; }

    [Display(Name = "Photo Content Type")]
    [StringLength(100)]
    public string? PhotoContentType { get; set; }

    public ICollection<ActorMovie> ActorMovies { get; set; } = new List<ActorMovie>();
}
