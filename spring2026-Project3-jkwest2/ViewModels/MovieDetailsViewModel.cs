using spring2026_Project3_jkwest2.Models;

namespace spring2026_Project3_jkwest2.ViewModels;

public class MovieDetailsViewModel
{
    public required Movie Movie { get; init; }
    public IReadOnlyList<EntityLinkViewModel> Actors { get; init; } = [];
    public IReadOnlyList<AiTextSentimentRowViewModel> ReviewRows { get; init; } = [];
    public string AverageSentimentLabel { get; init; } = "Pending";
    public double AverageCompoundScore { get; init; }
    public string? AiMessage { get; init; }
}
