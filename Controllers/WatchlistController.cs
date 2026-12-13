using CineSuggest.Data;
using CineSuggest.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineSuggest.Controllers;

[Authorize]
public class WatchlistController : Controller
{
    private readonly AppDbContext _db;
    private readonly MovieService _movies;
    public WatchlistController(AppDbContext db, MovieService movies) { _db = db; _movies = movies; }

    public async Task<IActionResult> Index()
    {
        var uid = User.UserId().Value;
        var ids = await _db.Watchlist.Where(w => w.UserId == uid)
            .OrderByDescending(w => w.AddedDate).Select(w => w.MovieId).ToListAsync();
        var all = await _movies.AllAsync();
        var list = ids.Select(id => all.FirstOrDefault(m => m.MovieId == id)).Where(m => m != null);
        return View(await _movies.BuildCardsAsync(list, uid));
    }
}
