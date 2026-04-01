using spring2026_Project3_jkwest2.Models;

namespace spring2026_Project3_jkwest2.ViewModels;

public class ActorDetailsViewModel
{
    public required Actor Actor { get; init; }
    public IReadOnlyList<EntityLinkViewModel> Movies { get; init; } = [];
    public IReadOnlyList<AiTextSentimentRowViewModel> TweetRows { get; init; } = [];
    public string AverageSentimentLabel { get; init; } = "Pending";
    public double AverageCompoundScore { get; init; }
    public string? AiMessage { get; init; }
}
