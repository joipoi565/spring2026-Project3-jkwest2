using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using spring2026_Project3_jkwest2.Data;
using spring2026_Project3_jkwest2.Helpers;
using spring2026_Project3_jkwest2.Models;
using spring2026_Project3_jkwest2.Services;
using spring2026_Project3_jkwest2.ViewModels;

namespace spring2026_Project3_jkwest2.Controllers;

[Authorize]
public class MoviesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IEntertainmentAiService _entertainmentAiService;
    private readonly ISentimentService _sentimentService;

    public MoviesController(
        ApplicationDbContext context,
        IEntertainmentAiService entertainmentAiService,
        ISentimentService sentimentService)
    {
        _context = context;
        _entertainmentAiService = entertainmentAiService;
        _sentimentService = sentimentService;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var movies = await _context.Movies
            .Include(movie => movie.ActorMovies)
            .ThenInclude(actorMovie => actorMovie.Actor)
            .OrderBy(movie => movie.Title)
            .ToListAsync();

        return View(movies);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var movie = await _context.Movies
            .Include(currentMovie => currentMovie.ActorMovies)
            .ThenInclude(actorMovie => actorMovie.Actor)
            .FirstOrDefaultAsync(currentMovie => currentMovie.Id == id.Value);

        if (movie is null)
        {
            return NotFound();
        }

        var actorLinks = movie.ActorMovies
            .Where(actorMovie => actorMovie.Actor is not null)
            .Select(actorMovie => new EntityLinkViewModel
            {
                Id = actorMovie.Actor!.Id,
                Name = actorMovie.Actor.Name
            })
            .OrderBy(link => link.Name)
            .ToList();

        var reviewRows = new List<AiTextSentimentRowViewModel>();
        var averageSentiment = new SentimentAnalysisResult();
        string? aiMessage = null;

        try
        {
            var reviews = await _entertainmentAiService.GenerateMovieReviewsAsync(
                movie,
                actorLinks.Select(link => link.Name));

            reviewRows = reviews
                .Select(review =>
                {
                    var sentiment = _sentimentService.Analyze(review);
                    return new AiTextSentimentRowViewModel
                    {
                        Text = review,
                        SentimentLabel = sentiment.Label,
                        CompoundScore = sentiment.CompoundScore
                    };
                })
                .ToList();

            averageSentiment = _sentimentService.AnalyzeAverage(reviews);
        }
        catch (Exception exception)
        {
            aiMessage = exception.Message;
        }

        return View(new MovieDetailsViewModel
        {
            Movie = movie,
            Actors = actorLinks,
            ReviewRows = reviewRows,
            AverageSentimentLabel = averageSentiment.Label,
            AverageCompoundScore = averageSentiment.CompoundScore,
            AiMessage = aiMessage
        });
    }

    public IActionResult Create()
    {
        return View(new MovieFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MovieFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var movie = new Movie
        {
            Title = viewModel.Title.Trim(),
            ImdbUrl = viewModel.ImdbUrl.Trim(),
            Genre = viewModel.Genre.Trim(),
            ReleaseYear = viewModel.ReleaseYear
        };

        await ApplyMovieArtworkAsync(movie, viewModel.PosterFile);

        _context.Add(movie);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var movie = await _context.Movies.FindAsync(id.Value);
        if (movie is null)
        {
            return NotFound();
        }

        return View(new MovieFormViewModel
        {
            Id = movie.Id,
            Title = movie.Title,
            ImdbUrl = movie.ImdbUrl,
            Genre = movie.Genre,
            ReleaseYear = movie.ReleaseYear,
            ExistingPosterDataUrl = ImageDataUrlHelper.ToDataUrl(movie.Poster, movie.PosterContentType)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MovieFormViewModel viewModel)
    {
        if (id != viewModel.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var movie = await _context.Movies.FindAsync(id);
        if (movie is null)
        {
            return NotFound();
        }

        movie.Title = viewModel.Title.Trim();
        movie.ImdbUrl = viewModel.ImdbUrl.Trim();
        movie.Genre = viewModel.Genre.Trim();
        movie.ReleaseYear = viewModel.ReleaseYear;

        await ApplyMovieArtworkAsync(movie, viewModel.PosterFile);

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var movie = await _context.Movies
            .Include(currentMovie => currentMovie.ActorMovies)
            .ThenInclude(actorMovie => actorMovie.Actor)
            .FirstOrDefaultAsync(currentMovie => currentMovie.Id == id.Value);

        if (movie is null)
        {
            return NotFound();
        }

        return View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie is null)
        {
            return RedirectToAction(nameof(Index));
        }

        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private static async Task ApplyMovieArtworkAsync(Movie movie, IFormFile? posterFile)
    {
        if (posterFile is not null && posterFile.Length > 0)
        {
            using var memoryStream = new MemoryStream();
            await posterFile.CopyToAsync(memoryStream);
            movie.Poster = memoryStream.ToArray();
            movie.PosterContentType = posterFile.ContentType;
            return;
        }

        if (movie.Poster is null || movie.Poster.Length == 0)
        {
            var generatedPoster = SampleArtworkFactory.CreateMoviePoster(movie.Title, movie.Genre);
            movie.Poster = generatedPoster.Bytes;
            movie.PosterContentType = generatedPoster.ContentType;
        }
    }
}
