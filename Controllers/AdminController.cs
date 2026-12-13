using CineSuggest.Data;
using CineSuggest.Models;
using CineSuggest.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineSuggest.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;
    private readonly MovieService _movies;
    public AdminController(AppDbContext db, MovieService movies) { _db = db; _movies = movies; }

    public async Task<IActionResult> Index()
    {
        var all = await _movies.AllAsync();
        var saved = await _db.Watchlist.GroupBy(w => w.MovieId)
            .Select(g => new { MovieId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count).Take(5).ToListAsync();

        var vm = new AdminDashVm
        {
            Users = await _db.Users.CountAsync(),
            Movies = all.Count,
            Ratings = await _db.MovieRatings.CountAsync(),
            WatchlistItems = await _db.Watchlist.CountAsync(),
            GenreBars = all.SelectMany(m => m.GenreList).GroupBy(g => g)
                .Select(g => new NamedCount { Name = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count).Take(8).ToList(),
            TopRated = all.OrderByDescending(m => m.AverageRating).Take(5).ToList(),
            MostSaved = saved.Select(s => new NamedCount
            {
                Name = all.FirstOrDefault(m => m.MovieId == s.MovieId)?.Title ?? "Deleted movie",
                Count = s.Count
            }).ToList(),
            RecentRatings = await _db.MovieRatings.Include(r => r.User).Include(r => r.Movie)
                .OrderByDescending(r => r.RatedOn).Take(8).ToListAsync()
        };
        return View(vm);
    }

    public async Task<IActionResult> Movies(string q)
    {
        ViewBag.Q = q;
        var list = await _movies.SearchAsync(q, null, null, null, "title");
        return View(list);
    }

    [HttpGet]
    public async Task<IActionResult> CreateMovie() =>
        View("MovieForm", await Fill(new MovieFormVm { ReleaseYear = DateTime.Now.Year, Language = "English" }));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateMovie(MovieFormVm vm)
    {
        var trailerId = YouTubeId(vm.TrailerUrl);
        if (!string.IsNullOrWhiteSpace(vm.TrailerUrl) && trailerId == null)
            ModelState.AddModelError(nameof(vm.TrailerUrl), "Paste a valid YouTube link.");
        if (!ModelState.IsValid) return View("MovieForm", await Fill(vm));
        _db.Movies.Add(new Movie
        {
            Title = vm.Title.Trim(), Genre = NormaliseGenres(vm.Genre), Language = vm.Language.Trim(),
            ReleaseYear = vm.ReleaseYear, Description = vm.Description.Trim(),
            PosterUrl = PosterFor(vm.PosterUrl, trailerId),
            TrailerId = trailerId
        });
        await _db.SaveChangesAsync();
        _movies.Invalidate();
        TempData["Success"] = $"Added \"{vm.Title}\".";
        return RedirectToAction(nameof(Movies));
    }

    [HttpGet]
    public async Task<IActionResult> EditMovie(int id)
    {
        var m = await _db.Movies.FindAsync(id);
        if (m == null) return NotFound();
        return View("MovieForm", await Fill(new MovieFormVm
        {
            MovieId = m.MovieId, Title = m.Title, Genre = m.Genre, Language = m.Language,
            ReleaseYear = m.ReleaseYear, Description = m.Description, PosterUrl = m.PosterUrl,
            TrailerUrl = string.IsNullOrEmpty(m.TrailerId) ? null : "https://www.youtube.com/watch?v=" + m.TrailerId
        }));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditMovie(MovieFormVm vm)
    {
        var trailerId = YouTubeId(vm.TrailerUrl);
        if (!string.IsNullOrWhiteSpace(vm.TrailerUrl) && trailerId == null)
            ModelState.AddModelError(nameof(vm.TrailerUrl), "Paste a valid YouTube link.");
        if (!ModelState.IsValid) return View("MovieForm", await Fill(vm));
        var m = await _db.Movies.FindAsync(vm.MovieId);
        if (m == null) return NotFound();

        m.Title = vm.Title.Trim(); m.Genre = NormaliseGenres(vm.Genre); m.Language = vm.Language.Trim();
        m.ReleaseYear = vm.ReleaseYear; m.Description = vm.Description.Trim();
        m.PosterUrl = PosterFor(vm.PosterUrl, trailerId);
        m.TrailerId = trailerId;
        await _db.SaveChangesAsync();
        _movies.Invalidate();
        TempData["Success"] = $"Saved changes to \"{m.Title}\".";
        return RedirectToAction(nameof(Movies));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var m = await _db.Movies.FindAsync(id);
        if (m != null)
        {
            _db.Movies.Remove(m);
            await _db.SaveChangesAsync();
            _movies.Invalidate();
            TempData["Success"] = $"Deleted \"{m.Title}\".";
        }
        return RedirectToAction(nameof(Movies));
    }

    public async Task<IActionResult> Users()
    {
        var rows = await _db.Users.OrderBy(u => u.UserId).Select(u => new UserRow
        {
            UserId = u.UserId, FullName = u.FullName, Email = u.Email, Role = u.Role, CreatedAt = u.CreatedAt,
            Ratings = u.Ratings.Count, Watchlist = u.Watchlist.Count
        }).ToListAsync();
        return View(rows);
    }

    public async Task<IActionResult> Categories()
    {
        var all = await _movies.AllAsync();
        var list = all.SelectMany(m => m.GenreList).GroupBy(g => g)
            .Select(g => new NamedCount { Name = g.Key, Count = g.Count() })
            .OrderBy(x => x.Name).ToList();
        return View(list);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RenameCategory(string oldName, string newName)
    {
        newName = (newName ?? "").Trim();
        if (string.IsNullOrEmpty(oldName) || string.IsNullOrEmpty(newName))
        {
            TempData["Error"] = "Enter a new name for the category.";
            return RedirectToAction(nameof(Categories));
        }

        var movies = await _db.Movies.ToListAsync();
        int changed = 0;
        foreach (var m in movies)
        {
            var g = m.GenreList;
            if (!g.Contains(oldName, StringComparer.OrdinalIgnoreCase)) continue;
            m.Genre = string.Join(", ", g.Select(x => x.Equals(oldName, StringComparison.OrdinalIgnoreCase) ? newName : x)
                .Distinct(StringComparer.OrdinalIgnoreCase));
            changed++;
        }
        await _db.SaveChangesAsync();
        _movies.Invalidate();
        TempData["Success"] = $"Renamed \"{oldName}\" to \"{newName}\" on {changed} movies.";
        return RedirectToAction(nameof(Categories));
    }

    private async Task<MovieFormVm> Fill(MovieFormVm vm)
    {
        vm.KnownGenres = await _movies.GenresAsync();
        vm.KnownLanguages = await _movies.LanguagesAsync();
        return vm;
    }

    private static string PosterFor(string posterUrl, string trailerId) =>
        !string.IsNullOrWhiteSpace(posterUrl) ? posterUrl.Trim()
        : trailerId != null ? $"https://img.youtube.com/vi/{trailerId}/maxresdefault.jpg" : null;

    private static string YouTubeId(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;
        input = input.Trim();
        var m = System.Text.RegularExpressions.Regex.Match(input, @"(?:v=|youtu\.be/|embed/|shorts/)([A-Za-z0-9_-]{11})");
        if (m.Success) return m.Groups[1].Value;
        return System.Text.RegularExpressions.Regex.IsMatch(input, "^[A-Za-z0-9_-]{11}$") ? input : null;
    }

    private static string NormaliseGenres(string raw) =>
        string.Join(", ", (raw ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase));
}
