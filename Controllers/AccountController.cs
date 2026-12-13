using System.Security.Claims;
using CineSuggest.Data;
using CineSuggest.Models;
using CineSuggest.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineSuggest.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _db;
    private readonly MovieService _movies;
    private readonly RecommendationService _rec;

    public AccountController(AppDbContext db, MovieService movies, RecommendationService rec)
    { _db = db; _movies = movies; _rec = rec; }

    [HttpGet]
    public IActionResult Register() =>
        User.Identity.IsAuthenticated ? RedirectToAction(nameof(Dashboard)) : View(new RegisterVm());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVm vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var email = vm.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email))
        {
            ModelState.AddModelError(nameof(vm.Email), "That email is already registered. Try signing in instead.");
            return View(vm);
        }

        var user = new User
        {
            FullName = vm.FullName.Trim(),
            Email = email,
            PasswordHash = PasswordService.Hash(vm.Password),
            Role = "User"
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        await SignInAsync(user);
        TempData["Success"] = "Account created. Pick the genres and languages you like.";
        return RedirectToAction(nameof(Preferences));
    }

    [HttpGet]
    public IActionResult Login(string returnUrl = null)
    {
        if (User.Identity.IsAuthenticated) return RedirectToAction(nameof(Dashboard));
        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginVm());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm vm, string returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid) return View(vm);

        var email = vm.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null || !PasswordService.Verify(vm.Password, user.PasswordHash))
        {
            ModelState.AddModelError(string.Empty, "The email or password is incorrect. Check both and try again.");
            return View(vm);
        }

        await SignInAsync(user, vm.RememberMe);
        TempData["Success"] = $"Welcome back, {user.FullName.Split(' ')[0]}.";

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
        return user.Role == "Admin" ? RedirectToAction("Index", "Admin") : RedirectToAction(nameof(Dashboard));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Clear();
        TempData["Success"] = "You've been signed out.";
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Denied() => View();

    [Authorize]
    public async Task<IActionResult> Dashboard()
    {
        var uid = User.UserId().Value;
        var (genres, langs) = await _rec.GetSavedPrefsAsync(uid);

        var vm = new DashboardVm
        {
            Name = User.Identity.Name,
            RatedCount = await _db.MovieRatings.CountAsync(r => r.UserId == uid),
            WatchlistCount = await _db.Watchlist.CountAsync(w => w.UserId == uid),
            Genres = genres,
            Languages = langs
        };

        if (genres.Any() || langs.Any())
            vm.Picks = await _rec.RecommendAsync(genres, langs, 0, uid, 6);

        var recentIds = await _db.Watchlist.Where(w => w.UserId == uid)
            .OrderByDescending(w => w.AddedDate).Select(w => w.MovieId).Take(4).ToListAsync();
        var all = await _movies.AllAsync();
        vm.Recent = await _movies.BuildCardsAsync(recentIds.Select(id => all.FirstOrDefault(m => m.MovieId == id)).Where(m => m != null), uid);
        return View(vm);
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> Preferences()
    {
        var (genres, langs) = await _rec.GetSavedPrefsAsync(User.UserId().Value);
        var vm = new TasteVm
        {
            AllGenres = await _movies.GenresAsync(),
            AllLanguages = await _movies.LanguagesAsync(),
            SelGenres = genres.ToHashSet(StringComparer.OrdinalIgnoreCase),
            SelLanguages = langs.ToHashSet(StringComparer.OrdinalIgnoreCase),
            Url = Url.Action(nameof(Preferences)),
            Method = "post",
            ShowRating = false,
            Submit = "Save and see my picks"
        };
        return View(vm);
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Preferences(List<string> genres, List<string> languages)
    {
        var uid = User.UserId().Value;
        _db.UserPreferences.RemoveRange(_db.UserPreferences.Where(p => p.UserId == uid));

        foreach (var g in genres.Distinct()) _db.UserPreferences.Add(new UserPreference { UserId = uid, Genre = g });
        foreach (var l in languages.Distinct()) _db.UserPreferences.Add(new UserPreference { UserId = uid, Language = l });
        await _db.SaveChangesAsync();

        TempData["Success"] = "Your tastes are saved.";
        return RedirectToAction("Index", "Recommendations");
    }

    private async Task SignInAsync(User u, bool remember = false)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, u.UserId.ToString()),
            new(ClaimTypes.Name, u.FullName),
            new(ClaimTypes.Email, u.Email),
            new(ClaimTypes.Role, u.Role)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = remember });

        HttpContext.Session.SetString("UserName", u.FullName);
        HttpContext.Session.SetString("Role", u.Role);
    }
}
