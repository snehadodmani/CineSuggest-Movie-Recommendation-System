using CineSuggest.Models;
using CineSuggest.Services;
using Microsoft.AspNetCore.Mvc;

namespace CineSuggest.Controllers;

public class RecommendationsController : Controller
{
    private readonly MovieService _movies;
    private readonly RecommendationService _rec;
    public RecommendationsController(MovieService movies, RecommendationService rec) { _movies = movies; _rec = rec; }

    // Works for guests (quick picker) and signed-in users (saved preferences)
    public async Task<IActionResult> Index(List<string> genres, List<string> languages, decimal minRating = 0)
    {
        var uid = User.UserId();
        bool fromQuery = genres.Count > 0 || languages.Count > 0;
        bool usingSaved = false;

        if (!fromQuery && uid.HasValue)
        {
            (genres, languages) = await _rec.GetSavedPrefsAsync(uid.Value);
            usingSaved = genres.Count > 0 || languages.Count > 0;
        }

        var vm = new RecommendVm
        {
            Genres = genres, Languages = languages,
            Searched = genres.Count > 0 || languages.Count > 0,
            UsingSaved = usingSaved,
            CanSave = uid.HasValue && fromQuery,
            Taste = new TasteVm
            {
                AllGenres = await _movies.GenresAsync(),
                AllLanguages = await _movies.LanguagesAsync(),
                SelGenres = genres.ToHashSet(StringComparer.OrdinalIgnoreCase),
                SelLanguages = languages.ToHashSet(StringComparer.OrdinalIgnoreCase),
                MinRating = minRating,
                Url = Url.Action("Index", "Recommendations"),
                Submit = "Update picks"
            }
        };

        if (vm.Searched)
            vm.Results = await _rec.RecommendAsync(genres, languages, minRating, uid, 30);

        return View(vm);
    }
}
