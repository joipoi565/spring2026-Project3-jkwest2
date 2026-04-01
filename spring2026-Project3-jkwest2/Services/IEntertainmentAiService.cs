using spring2026_Project3_jkwest2.Models;

namespace spring2026_Project3_jkwest2.Services;

public interface IEntertainmentAiService
{
    Task<IReadOnlyList<string>> GenerateMovieReviewsAsync(
        Movie movie,
        IEnumerable<string> actorNames,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GenerateActorTweetsAsync(
        Actor actor,
        IEnumerable<string> movieTitles,
        CancellationToken cancellationToken = default);
}
