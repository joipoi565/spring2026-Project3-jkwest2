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
public class ActorsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IEntertainmentAiService _entertainmentAiService;
    private readonly ISentimentService _sentimentService;

    public ActorsController(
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
        var actors = await _context.Actors
            .Include(actor => actor.ActorMovies)
            .ThenInclude(actorMovie => actorMovie.Movie)
            .OrderBy(actor => actor.Name)
            .ToListAsync();

        return View(actors);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var actor = await _context.Actors
            .Include(currentActor => currentActor.ActorMovies)
            .ThenInclude(actorMovie => actorMovie.Movie)
            .FirstOrDefaultAsync(currentActor => currentActor.Id == id.Value);

        if (actor is null)
        {
            return NotFound();
        }

        var movieLinks = actor.ActorMovies
            .Where(actorMovie => actorMovie.Movie is not null)
            .Select(actorMovie => new EntityLinkViewModel
            {
                Id = actorMovie.Movie!.Id,
                Name = actorMovie.Movie.Title
            })
            .OrderBy(link => link.Name)
            .ToList();

        var tweetRows = new List<AiTextSentimentRowViewModel>();
        var averageSentiment = new SentimentAnalysisResult();
        string? aiMessage = null;

        try
        {
            var tweets = await _entertainmentAiService.GenerateActorTweetsAsync(
                actor,
                movieLinks.Select(link => link.Name));

            tweetRows = tweets
                .Select(tweet =>
                {
                    var sentiment = _sentimentService.Analyze(tweet);
                    return new AiTextSentimentRowViewModel
                    {
                        Text = tweet,
                        SentimentLabel = sentiment.Label,
                        CompoundScore = sentiment.CompoundScore
                    };
                })
                .ToList();

            averageSentiment = _sentimentService.AnalyzeAverage(tweets);
        }
        catch (Exception exception)
        {
            aiMessage = exception.Message;
        }

        return View(new ActorDetailsViewModel
        {
            Actor = actor,
            Movies = movieLinks,
            TweetRows = tweetRows,
            AverageSentimentLabel = averageSentiment.Label,
            AverageCompoundScore = averageSentiment.CompoundScore,
            AiMessage = aiMessage
        });
    }

    public IActionResult Create()
    {
        return View(new ActorFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ActorFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var actor = new Actor
        {
            Name = viewModel.Name.Trim(),
            Gender = viewModel.Gender.Trim(),
            Age = viewModel.Age,
            ImdbUrl = viewModel.ImdbUrl.Trim()
        };

        await ApplyActorPhotoAsync(actor, viewModel.PhotoFile);

        _context.Add(actor);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var actor = await _context.Actors.FindAsync(id.Value);
        if (actor is null)
        {
            return NotFound();
        }

        return View(new ActorFormViewModel
        {
            Id = actor.Id,
            Name = actor.Name,
            Gender = actor.Gender,
            Age = actor.Age,
            ImdbUrl = actor.ImdbUrl,
            ExistingPhotoDataUrl = ImageDataUrlHelper.ToDataUrl(actor.Photo, actor.PhotoContentType)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ActorFormViewModel viewModel)
    {
        if (id != viewModel.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var actor = await _context.Actors.FindAsync(id);
        if (actor is null)
        {
            return NotFound();
        }

        actor.Name = viewModel.Name.Trim();
        actor.Gender = viewModel.Gender.Trim();
        actor.Age = viewModel.Age;
        actor.ImdbUrl = viewModel.ImdbUrl.Trim();

        await ApplyActorPhotoAsync(actor, viewModel.PhotoFile);

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var actor = await _context.Actors
            .Include(currentActor => currentActor.ActorMovies)
            .ThenInclude(actorMovie => actorMovie.Movie)
            .FirstOrDefaultAsync(currentActor => currentActor.Id == id.Value);

        if (actor is null)
        {
            return NotFound();
        }

        return View(actor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var actor = await _context.Actors.FindAsync(id);
        if (actor is null)
        {
            return RedirectToAction(nameof(Index));
        }

        _context.Actors.Remove(actor);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private static async Task ApplyActorPhotoAsync(Actor actor, IFormFile? photoFile)
    {
        if (photoFile is not null && photoFile.Length > 0)
        {
            using var memoryStream = new MemoryStream();
            await photoFile.CopyToAsync(memoryStream);
            actor.Photo = memoryStream.ToArray();
            actor.PhotoContentType = photoFile.ContentType;
            return;
        }

        if (actor.Photo is null || actor.Photo.Length == 0)
        {
            var generatedPhoto = SampleArtworkFactory.CreateActorPortrait(actor.Name);
            actor.Photo = generatedPhoto.Bytes;
            actor.PhotoContentType = generatedPhoto.ContentType;
        }
    }
}
