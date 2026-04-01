using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace spring2026_Project3_jkwest2.ViewModels;

public class ActorFormViewModel
{
    public int? Id { get; set; }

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

    [Display(Name = "Photo Upload")]
    public IFormFile? PhotoFile { get; set; }

    public string? ExistingPhotoDataUrl { get; set; }
}
