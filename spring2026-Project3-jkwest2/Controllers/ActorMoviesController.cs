using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using spring2026_Project3_jkwest2.Data;
using spring2026_Project3_jkwest2.Models;
using spring2026_Project3_jkwest2.ViewModels;

namespace spring2026_Project3_jkwest2.Controllers;

[Authorize]
public class ActorMoviesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ActorMoviesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var relationships = await _context.ActorMovies
            .Include(actorMovie => actorMovie.Actor)
            .Include(actorMovie => actorMovie.Movie)
            .OrderBy(actorMovie => actorMovie.Actor!.Name)
            .ThenBy(actorMovie => actorMovie.Movie!.Title)
            .ToListAsync();

        return View(relationships);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var actorMovie = await _context.ActorMovies
            .Include(currentRelationship => currentRelationship.Actor)
            .Include(currentRelationship => currentRelationship.Movie)
            .FirstOrDefaultAsync(currentRelationship => currentRelationship.Id == id.Value);

        return actorMovie is null ? NotFound() : View(actorMovie);
    }

    public async Task<IActionResult> Create()
    {
        return View(await BuildFormViewModelAsync(new ActorMovieFormViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ActorMovieFormViewModel viewModel)
    {
        if (await RelationshipExistsAsync(viewModel.ActorId, viewModel.MovieId))
        {
            ModelState.AddModelError(string.Empty, "That actor is already linked to that movie.");
        }

        if (!ModelState.IsValid)
        {
            return View(await BuildFormViewModelAsync(viewModel));
        }

        _context.ActorMovies.Add(new ActorMovie
        {
            ActorId = viewModel.ActorId,
            MovieId = viewModel.MovieId
        });

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var actorMovie = await _context.ActorMovies.FindAsync(id.Value);
        if (actorMovie is null)
        {
            return NotFound();
        }

        return View(await BuildFormViewModelAsync(new ActorMovieFormViewModel
        {
            Id = actorMovie.Id,
            ActorId = actorMovie.ActorId,
            MovieId = actorMovie.MovieId
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ActorMovieFormViewModel viewModel)
    {
        if (id != viewModel.Id)
        {
            return NotFound();
        }

        if (await RelationshipExistsAsync(viewModel.ActorId, viewModel.MovieId, id))
        {
            ModelState.AddModelError(string.Empty, "That actor is already linked to that movie.");
        }

        if (!ModelState.IsValid)
        {
            return View(await BuildFormViewModelAsync(viewModel));
        }

        var actorMovie = await _context.ActorMovies.FindAsync(id);
        if (actorMovie is null)
        {
            return NotFound();
        }

        actorMovie.ActorId = viewModel.ActorId;
        actorMovie.MovieId = viewModel.MovieId;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var actorMovie = await _context.ActorMovies
            .Include(currentRelationship => currentRelationship.Actor)
            .Include(currentRelationship => currentRelationship.Movie)
            .FirstOrDefaultAsync(currentRelationship => currentRelationship.Id == id.Value);

        return actorMovie is null ? NotFound() : View(actorMovie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var actorMovie = await _context.ActorMovies.FindAsync(id);
        if (actorMovie is null)
        {
            return RedirectToAction(nameof(Index));
        }

        _context.ActorMovies.Remove(actorMovie);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<ActorMovieFormViewModel> BuildFormViewModelAsync(ActorMovieFormViewModel viewModel)
    {
        viewModel.ActorOptions = await _context.Actors
            .OrderBy(actor => actor.Name)
            .Select(actor => new SelectListItem(actor.Name, actor.Id.ToString()))
            .ToListAsync();

        viewModel.MovieOptions = await _context.Movies
            .OrderBy(movie => movie.Title)
            .Select(movie => new SelectListItem(movie.Title, movie.Id.ToString()))
            .ToListAsync();

        return viewModel;
    }

    private Task<bool> RelationshipExistsAsync(int actorId, int movieId, int? currentId = null)
    {
        return _context.ActorMovies.AnyAsync(actorMovie =>
            actorMovie.ActorId == actorId
            && actorMovie.MovieId == movieId
            && (!currentId.HasValue || actorMovie.Id != currentId.Value));
    }
}
