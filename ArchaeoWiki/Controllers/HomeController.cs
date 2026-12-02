using ArchaeoWiki.Models;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Diagnostics;

namespace ArchaeoWiki.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStringLocalizer<HomeController> _localizer;

        public HomeController(IStringLocalizer<HomeController> localizer)
        {
            _localizer = localizer;
        }

        private static List<Article> articles = new List<Article>
        {
            new Article
            {
                TitleUk = "Троя", TitleEn = "Troy", TitleDe = "Troja",
                TextUk = "Стародавнє місто з «Іліади» Гомера. Розкопки почав Генріх Шліман у 1871 році.",
                TextEn = "An ancient city from Homer's Iliad. Heinrich Schliemann began excavations in 1871.",
                TextDe = "Eine antike Stadt aus Homers Ilias. Heinrich Schliemann begann 1871 mit den Ausgrabungen."
            },
            new Article
            {
                TitleUk = "Помпеї", TitleEn = "Pompeii", TitleDe = "Pompeji",
                TextUk = "Римське місто, засипане попелом Везувію у 79 році н. е.",
                TextEn = "A Roman city buried by the ash of Vesuvius in 79 AD.",
                TextDe = "Eine römische Stadt, die 79 n. Chr. von der Asche des Vesuvs begraben wurde."
            },
            new Article
            {
                TitleUk = "Гробниця Тутанхамона", TitleEn = "Tomb of Tutankhamun", TitleDe = "Grab des Tutanchamun",
                TextUk = "Знайдена Говардом Картером у 1922 році в Долині царів.",
                TextEn = "Found by Howard Carter in 1922 in the Valley of the Kings.",
                TextDe = "Im Jahr 1922 von Howard Carter im Tal der Könige gefunden."
            }
        };

        private static readonly string[] cultures = { "uk-UA", "en-US", "de-DE" };
        private static readonly string[] themes = { "light", "dark" };

        public IActionResult Index()
        {
            return View(articles);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Article article)
        {
            CheckField(article.TitleUk, "TitleUk", "Title", 2, 100);
            CheckField(article.TitleEn, "TitleEn", "Title", 2, 100);
            CheckField(article.TitleDe, "TitleDe", "Title", 2, 100);
            CheckField(article.TextUk, "TextUk", "Text", 10, 1000);
            CheckField(article.TextEn, "TextEn", "Text", 10, 1000);
            CheckField(article.TextDe, "TextDe", "Text", 10, 1000);

            if (articles.Any(a => SameText(a.TitleUk, article.TitleUk)))
                ModelState.AddModelError("TitleUk", _localizer["Exists"]);

            if (articles.Any(a => SameText(a.TitleEn, article.TitleEn)))
                ModelState.AddModelError("TitleEn", _localizer["Exists"]);

            if (articles.Any(a => SameText(a.TitleDe, article.TitleDe)))
                ModelState.AddModelError("TitleDe", _localizer["Exists"]);

            if (!ModelState.IsValid)
                return View(article);  

            article.TitleUk = article.TitleUk!.Trim();
            article.TitleEn = article.TitleEn!.Trim();
            article.TitleDe = article.TitleDe!.Trim();
            article.TextUk = article.TextUk!.Trim();
            article.TextEn = article.TextEn!.Trim();
            article.TextDe = article.TextDe!.Trim();

            articles.Add(article);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            if (!cultures.Contains(culture))
                culture = "uk-UA";

            if (string.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl))
                returnUrl = "/";

            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) });

            return LocalRedirect(returnUrl);
        }

        [HttpPost]
        public IActionResult SetTheme(string theme, string returnUrl)
        {
            if (!themes.Contains(theme))
                theme = "light";

            if (string.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl))
                returnUrl = "/";

            Response.Cookies.Append("theme", theme,
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) });

            return LocalRedirect(returnUrl);
        }

        private void CheckField(string? value, string field, string labelKey, int min, int max)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                ModelState.AddModelError(field, _localizer["Required", _localizer[labelKey]]);
            }
            else if (value.Trim().Length < min || value.Trim().Length > max)
            {
                ModelState.AddModelError(field, _localizer["Length", _localizer[labelKey], min, max]);
            }
        }

        private static bool SameText(string? a, string? b)
        {
            if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b))
                return false;

            return string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
        }
    }
}