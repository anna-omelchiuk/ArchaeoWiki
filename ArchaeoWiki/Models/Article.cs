using System.Globalization;

namespace ArchaeoWiki.Models
{
    public class Article
    {
        public string? TitleUk { get; set; }
        public string? TitleEn { get; set; }
        public string? TitleDe { get; set; }

        public string? TextUk { get; set; }
        public string? TextEn { get; set; }
        public string? TextDe { get; set; }

        public string? GetTitle(string culture)
        {
            switch (culture)
            {
                case "en-US": return TitleEn;
                case "de-DE": return TitleDe;
                default: return TitleUk;
            }
        }

        public string? GetText(string culture)
        {
            switch (culture)
            {
                case "en-US": return TextEn;
                case "de-DE": return TextDe;
                default: return TextUk;
            }
        }
    }
}
