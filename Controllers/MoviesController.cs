using CineSuggest.Models;
using CineSuggest.Services;
using Microsoft.AspNetCore.Mvc;

namespace CineSuggest.Controllers;

public class MoviesController : Controller
{
    private readonly MovieService _movies;
    public MoviesController(MovieService movies) { _movies = movies; }

    public async Task<IActionResult> Index(string q, string genre, string language, int? year, string sort = "rating")
    {
        var found = await _movies.SearchAsync(q, genre, language, year, sort);
        var vm = new BrowseVm
        {
            Q = q, Genre = genre, Language = language, Year = year, Sort = sort,
            Genres = await _movies.GenresAsync(),
            Languages = await _movies.LanguagesAsync(),
            Years = (await _movies.AllAsync()).Select(m => m.ReleaseYear).Distinct().OrderByDescending(y => y).ToList(),
            Cards = await _movies.BuildCardsAsync(found, User.UserId())
        };
        return View(vm);
    }

    // Called by AJAX for live search and filtering
    public async Task<IActionResult> Grid(string q, string genre, string language, int? year, string sort = "rating")
    {
        var found = await _movies.SearchAsync(q, genre, language, year, sort);
        return PartialView("_MovieGrid", await _movies.BuildCardsAsync(found, User.UserId()));
    }

    [Route("movie/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var all = await _movies.AllAsync();
        var movie = all.FirstOrDefault(m => m.MovieId == id);
        if (movie == null) return NotFound();

        var genres = movie.GenreList;
        var similar = all.Where(m => m.MovieId != id)
            .Select(m => new { Movie = m, Overlap = m.GenreList.Count(g => genres.Contains(g, StringComparer.OrdinalIgnoreCase)) })
            .Where(x => x.Overlap > 0)
            .OrderByDescending(x => x.Overlap).ThenByDescending(x => x.Movie.AverageRating)
            .Take(6).Select(x => x.Movie).ToList();

        var uid = User.UserId();
        var vm = new MovieDetailsVm
        {
            Card = (await _movies.BuildCardsAsync(new[] { movie }, uid)).First(),
            Similar = await _movies.BuildCardsAsync(similar, uid)
        };
        return View(vm);
    }
}
