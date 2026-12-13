using CineSuggest.Models;
using CineSuggest.Services;
using Microsoft.AspNetCore.Mvc;

namespace CineSuggest.Controllers;

public class HomeController : Controller
{
    private readonly MovieService _movies;
    private readonly AppStats _stats;
    public HomeController(MovieService movies, AppStats stats) { _movies = movies; _stats = stats; }

    public async Task<IActionResult> Index()
    {
        _stats.Hit();
        var all = await _movies.AllAsync();
        var genres = await _movies.GenresAsync();
        var languages = await _movies.LanguagesAsync();

        var tiles = genres
            .Select(g => (Name: g, Count: all.Count(m => m.GenreList.Contains(g, StringComparer.OrdinalIgnoreCase))))
            .OrderByDescending(t => t.Count).ToList();

        var top = all.OrderByDescending(m => m.AverageRating).ThenByDescending(m => m.RatingCount).Take(8);

        var vm = new HomeVm
        {
            TopRated = await _movies.BuildCardsAsync(top, User.UserId()),
            GenreTiles = tiles,
            MovieCount = all.Count,
            GenreCount = genres.Count,
            LanguageCount = languages.Count,
            Taste = new TasteVm
            {
                AllGenres = tiles.Take(10).Select(t => t.Name).ToList(),
                AllLanguages = all.GroupBy(m => m.Language).OrderByDescending(g => g.Count()).Take(5).Select(g => g.Key).ToList(),
                Url = Url.Action("Index", "Recommendations"),
                Css = "ticket",
                Title = "What are you in the mood for?",
                Submit = "Find my film"
            }
        };
        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
