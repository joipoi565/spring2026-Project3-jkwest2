namespace spring2026_Project3_jkwest2.ViewModels;

public class AiTextSentimentRowViewModel
{
    public string Text { get; init; } = string.Empty;
    public string SentimentLabel { get; init; } = string.Empty;
    public double CompoundScore { get; init; }
}
