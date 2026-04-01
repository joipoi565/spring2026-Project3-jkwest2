namespace spring2026_Project3_jkwest2.Services;

public interface ISentimentService
{
    SentimentAnalysisResult Analyze(string text);
    SentimentAnalysisResult AnalyzeAverage(IEnumerable<string> texts);
}
