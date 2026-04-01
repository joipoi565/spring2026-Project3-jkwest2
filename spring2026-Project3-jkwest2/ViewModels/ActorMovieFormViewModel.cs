using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace spring2026_Project3_jkwest2.ViewModels;

public class ActorMovieFormViewModel
{
    public int? Id { get; set; }

    [Display(Name = "Actor")]
    [Range(1, int.MaxValue, ErrorMessage = "Choose an actor.")]
    public int ActorId { get; set; }

    [Display(Name = "Movie")]
    [Range(1, int.MaxValue, ErrorMessage = "Choose a movie.")]
    public int MovieId { get; set; }

    public IReadOnlyList<SelectListItem> ActorOptions { get; set; } = [];
    public IReadOnlyList<SelectListItem> MovieOptions { get; set; } = [];
}
