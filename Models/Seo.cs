using System.Text.Json;

namespace Tiwari_Suhani_HW3.Models;

// What search engines and link previews read about one page. Title = the browser tab and Google headline (without my name),
// Description = the lines under it, Image = the link preview picture with its real size.
// To add a page: add it to Pages below, then to wwwroot/sitemap.xml.
public record SeoPage(string Title, string Description, string Image, int Width, int Height, string ImageAlt,
    string? Section = null, string? SectionPath = null, string? Published = null);

public static class Seo
{
    public const string Site = "https://suhanitiwari.com";

    // who I am, in my own words: the homepage's Google description and the profile data
    public const string About = "Suhani Tiwari is an MIS and Psychology student at the University of Texas at Austin’s McCombs School of Business. She’s a creative young professional interested in the intersection of marketing, product, and technology.";

    private const string Card = "/images/social-card-8.jpg";
    private const string CardAlt = "The front page of suhanitiwari.com: Suhani Tiwari in a sunlit café, studying Management Information Systems at McCombs, UT Austin";

    private static readonly Dictionary<string, SeoPage> Pages = new()
    {
        ["/marketing"] = new("Marketing and Brand Strategy Case Studies",
            "Marketing case studies by Suhani Tiwari, a UT Austin student: Glossier, Rhode, Netflix, American Eagle, Prime Video, Starbucks, Owala, Wendy’s and more.",
            Card, 1200, 630, CardAlt),
        ["/design"] = new("Product Design Portfolio",
            "Three things Suhani Tiwari designed and built, from a raw data export to the version people use: Listening Galaxy, Search History and The Suhani House.",
            Card, 1200, 630, CardAlt),
        ["/design/listening-galaxy"] = new("Listening Galaxy: a data visualization case study",
            "How I turned four years of Spotify listening into a 3D galaxy: every song a star, every artist a constellation, and 91,160 listens to explore.",
            "/videos/projects/galaxy.jpg", 960, 600, "Listening Galaxy: songs shown as stars in a 3D galaxy", "Design", "/design", "2026-11-17"),
        ["/design/search-history"] = new("Search History: a product design case study",
            "How I designed a browser that answers questions about a year of my Google searches: 12,460 searches, nine chapters and a search box in plain English.",
            "/videos/projects/search.jpg", 960, 600, "Search History: a year of searches inside a browser window", "Design", "/design", "2026-11-17"),
        ["/design/suhani-house"] = new("The Suhani House: a 3D experience case study",
            "How I turned ten personality tests into a 3D house you can walk through, with 22 stops, three ways to visit and a rebuild from 3–5 fps to 60.",
            "/videos/projects/dollhouse.jpg", 960, 540, "The Suhani House: a 3D house you can walk through", "Design", "/design", "2026-11-17"),
        ["/work/starbucks"] = new("Starbucks App Growth: a product management case study",
            "Where the Starbucks app’s growth is hiding: an opportunity solution tree, KANO, RICE and the one metric I’d manage to, Weekly Active Ritual Orders per User.",
            "/videos/projects/starbucks-cover.jpg", 1280, 720, "The cover of Suhani Tiwari’s Starbucks product strategy project"),
        // the Itineraries lists; each address is /trips/ and the city's name (Views/Home/Make.cshtml)
        ["/trips/chicago"] = new("Chicago Edit",
            "Spots I’ve been to in Chicago: Venteux, the Art Institute, SIFR, Aba, 3 Arts Club Cafe and Somerset.",
            "/images/travel/share-chicago.jpg", 1200, 630, "The Chicago skyline at sunset"),
        ["/trips/new-york"] = new("New York Edit",
            "Spots I’ve been to in New York: Venchi, Shuka, Ayah, The Met, Musaafer, Ladurée SoHo and more.",
            "/images/travel/share-new-york.jpg", 1200, 630, "The New York skyline at sunset"),
        ["/trips/miami"] = new("Miami Edit",
            "Spots I’ve been to in Miami: W South Beach, Cafe Americano, the Fisher Island boat tour and more.",
            "/images/travel/share-miami.jpg", 1200, 630, "The Miami Beach coastline at sunset")
    };

    public static bool HasPage(string path) => Pages.ContainsKey(path);

    // one address per page, however someone typed it: /Marketing/ and /marketing are the same page
    public static string PathOf(HttpRequest request)
    {
        var path = (request.Path.Value ?? "/").TrimEnd('/').ToLowerInvariant();
        return path is "" or "/home" or "/home/index" ? "/" : path;
    }

    public static SeoPage? For(string path, MarketingStudy? study) => study is null
        ? Pages.GetValueOrDefault(path)
        : new(study.SearchTitle, study.Line, study.Image, study.Width, study.Height,
            $"The cover of {study.Title}, a marketing study by Suhani Tiwari", "Marketing", "/marketing");

    // the same facts in schema.org form: who I am, what this site is, and (on a case study) what the page is about
    public static string JsonLd(string path, SeoPage? page)
    {
        var me = new { id = $"{Site}/#me" };
        var graph = new List<object>
        {
            new Dictionary<string, object>
            {
                ["@type"] = "Person",
                ["@id"] = me.id,
                ["name"] = "Suhani Tiwari",
                // the other ways people search for me
                ["alternateName"] = new[] { "Suhani Mitra Tiwari", "Tiwari Suhani" },
                ["givenName"] = "Suhani",
                ["additionalName"] = "Mitra",
                ["familyName"] = "Tiwari",
                ["url"] = $"{Site}/",
                ["image"] = $"{Site}/images/headshot.jpg",
                ["jobTitle"] = "Management Information Systems student",
                ["description"] = About,
                ["affiliation"] = new Dictionary<string, object>
                {
                    ["@type"] = "CollegeOrUniversity",
                    ["name"] = "McCombs School of Business, The University of Texas at Austin"
                },
                ["alumniOf"] = new Dictionary<string, object>
                {
                    ["@type"] = "CollegeOrUniversity",
                    ["name"] = "The University of Texas at Austin"
                },
                ["knowsAbout"] = new[] { "Product management", "Product design", "Brand strategy", "Data analytics", "Data visualization", "Management information systems" },
                ["sameAs"] = new[] { "https://www.linkedin.com/in/suhxnitiwari/", "https://github.com/suhxnitiwari" }
            },
            new Dictionary<string, object>
            {
                ["@type"] = "WebSite",
                ["@id"] = $"{Site}/#website",
                ["name"] = "Suhani Tiwari",
                ["alternateName"] = "suhanitiwari.com",
                ["url"] = $"{Site}/",
                ["inLanguage"] = "en",
                ["publisher"] = Ref(me.id)
            }
        };

        if (path == "/")
        {
            graph.Add(new Dictionary<string, object>
            {
                ["@type"] = "ProfilePage",
                ["@id"] = $"{Site}/#profile",
                ["url"] = $"{Site}/",
                ["name"] = "Suhani Tiwari",
                ["isPartOf"] = Ref($"{Site}/#website"),
                ["mainEntity"] = Ref(me.id)
            });
        }
        else if (page is not null)
        {
            var isCase = page.Section is not null || path.StartsWith("/work/");
            var entry = new Dictionary<string, object>
            {
                ["@type"] = isCase ? "Article" : "CollectionPage",
                ["@id"] = $"{Site}{path}#page",
                ["url"] = $"{Site}{path}",
                [isCase ? "headline" : "name"] = page.Title,
                ["description"] = page.Description,
                ["image"] = $"{Site}{page.Image}",
                ["isPartOf"] = Ref($"{Site}/#website"),
                ["author"] = new Dictionary<string, object> { ["@type"] = "Person", ["@id"] = me.id, ["name"] = "Suhani Tiwari", ["url"] = $"{Site}/" }
            };
            if (page.Published is not null) entry["datePublished"] = page.Published;
            graph.Add(entry);

            var trail = new List<(string Name, string Path)> { ("Home", "/") };
            if (page.Section is not null) trail.Add((page.Section, page.SectionPath!));
            trail.Add((page.Title, path));
            graph.Add(new Dictionary<string, object>
            {
                ["@type"] = "BreadcrumbList",
                ["itemListElement"] = trail.Select((t, i) => new Dictionary<string, object>
                {
                    ["@type"] = "ListItem", ["position"] = i + 1, ["name"] = t.Name, ["item"] = $"{Site}{t.Path}"
                }).ToArray()
            });
        }

        // the default encoder escapes < and >, so nothing here can close the script tag early
        return JsonSerializer.Serialize(new Dictionary<string, object> { ["@context"] = "https://schema.org", ["@graph"] = graph });
    }

    private static Dictionary<string, object> Ref(string id) => new() { ["@id"] = id };
}
