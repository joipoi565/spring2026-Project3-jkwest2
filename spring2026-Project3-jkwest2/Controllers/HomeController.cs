using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using spring2026_Project3_jkwest2.Data;
using spring2026_Project3_jkwest2.Models;
using spring2026_Project3_jkwest2.ViewModels;

namespace spring2026_Project3_jkwest2.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var viewModel = new HomeViewModel
        {
            MovieCount = await _context.Movies.CountAsync(),
            ActorCount = await _context.Actors.CountAsync(),
            RelationshipCount = await _context.ActorMovies.CountAsync()
        };

        return View(viewModel);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
