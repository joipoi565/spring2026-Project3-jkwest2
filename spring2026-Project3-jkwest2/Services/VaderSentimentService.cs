using VaderSharp2;

namespace spring2026_Project3_jkwest2.Services;

public class VaderSentimentService : ISentimentService
{
    private readonly SentimentIntensityAnalyzer _analyzer = new();

    public SentimentAnalysisResult Analyze(string text)
    {
        var scores = _analyzer.PolarityScores(text);
        return new SentimentAnalysisResult
        {
            CompoundScore = scores.Compound,
            Label = ToLabel(scores.Compound)
        };
    }

    public SentimentAnalysisResult AnalyzeAverage(IEnumerable<string> texts)
    {
        var compounds = texts.Select(text => _analyzer.PolarityScores(text).Compound).ToList();
        if (compounds.Count == 0)
        {
            return new SentimentAnalysisResult();
        }

        var average = compounds.Average();
        return new SentimentAnalysisResult
        {
            CompoundScore = average,
            Label = ToLabel(average)
        };
    }

    private static string ToLabel(double compoundScore)
    {
        if (compoundScore >= 0.6)
        {
            return "Very Positive";
        }

        if (compoundScore >= 0.2)
        {
            return "Positive";
        }

        if (compoundScore <= -0.6)
        {
            return "Very Negative";
        }

        if (compoundScore <= -0.2)
        {
            return "Negative";
        }

        return "Neutral";
    }
}
