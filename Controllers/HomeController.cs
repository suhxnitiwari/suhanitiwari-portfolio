using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Tiwari_Suhani_HW3.Models;

namespace Tiwari_Suhani_HW3.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    // The whole site is one long home page now. Old page addresses land on their part of it, and a #section
    // on the old address carries over (/home/study#marketing opens the Marketing Minor tab on the home page).
    // A server redirect can't see the #part, so this tiny page does the hop in the browser.
    private ContentResult ToHome(string section) => Content(
        $"<!doctype html><meta charset=\"utf-8\"><title>Suhani Tiwari</title><link rel=\"canonical\" href=\"https://suhanitiwari.com/\">" +
        $"<script>location.replace('/' + (location.hash.replace('#mk-title-', '#mk-proj-').replace(/^#marketing$/, '#marketing-work') || '#{section}'))</script>" +
        $"<a href=\"/#{section}\">Continue to suhanitiwari.com</a>", "text/html");

    // everything lives on the one home page again; old /study links land on their part of it
    [Route("study")]
    [Route("home/study")]
    public IActionResult Study() => ToHome("why-mis");

    // Marketing: my Marketing minor's projects on their own page
    [Route("marketing")]
    public IActionResult Marketing() => View();

    // one marketing study, shareable: suhanitiwari.com/marketing/glossier is the home page opened to the Glossier deck,
    // and its link preview shows that study's title, cover line and cover (the address bar shows the same link while you read it)
    [Route("marketing/{study}")]
    public IActionResult MarketingStudy(string study)
    {
        var found = MarketingStudies.Find(study);
        if (found is null) return Redirect("/#marketing-work");
        if (found.Slug != study) return RedirectPermanent($"/marketing/{found.Slug}");   // one spelling per study
        ViewData["Study"] = found;
        return View("Index");
    }

    // one trip, shareable: suhanitiwari.com/trips/new-york is the home page with that city's list open,
    // and its link preview shows the city (titles and pictures are in Models/Seo.cs)
    [Route("trips/{city}")]
    public IActionResult Trip(string city)
    {
        var slug = city.ToLowerInvariant();
        if (!Seo.HasPage($"/trips/{slug}")) return Redirect("/#traveling");
        if (slug != city) return RedirectPermanent($"/trips/{slug}");
        return View("Index");
    }

    public IActionResult Education() => ToHome("education");

    public IActionResult Coursework() => ToHome("coursework");

    public IActionResult BeyondTheClassroom() => ToHome("beyond");

    // How I Work moved to its own site; old links land there
    public IActionResult HowIWork() => Redirect("https://suhxnitiwari.github.io/how-i-work/");

    // Work, Study and the old Pursue page are parts of the home page now
    public IActionResult Work() => ToHome("experience");

    public IActionResult Pursue() => ToHome("experience");

    // Case studies: one editorial page per project, linked from the Projects board
    // Design: my product design portfolio, and one case study per project (suhanitiwari.com/design/listening-galaxy)
    [Route("design")]
    public IActionResult Design() => View();

    [Route("design/{study}")]
    public IActionResult DesignStudy(string study) => study switch
    {
        "listening-galaxy" => View("DesignGalaxy"),
        "search-history" => View("DesignSearch"),
        "suhani-house" => View("DesignHouse"),
        _ => Redirect("/design")
    };

    [Route("work/starbucks")]
    public IActionResult Starbucks() => View("CaseStarbucks");

    // /career: the one link to send a recruiter, the Work page
    [Route("career")]
    public IActionResult Career() => Redirect("/#experience");

    public IActionResult ScholarshipsAndAwards() => ToHome("awards");

    // Off the Clock (my favorites) moved to its own site; old links land there
    public IActionResult Favorites() => Redirect("https://suhxnitiwari.github.io/off-the-clock/");

    // "Résumé": my résumé once wwwroot/resume.pdf exists, a short holding page until then
    // suhanitiwari.com/quiz: a direct link for people who just want to take How Well Do You Know Me?
    [Route("quiz")]
    public IActionResult Quiz() => Redirect("/world/you-know");

    // suhanitiwari.com/mis: how I define the MIS major, opened straight to the MIS Major tab of Coursework
    [Route("mis")]
    public IActionResult Mis() => Redirect("/#mis");

    // suhanitiwari.com/projects: straight to the things I've built
    [Route("projects")]
    public IActionResult Projects() => Redirect("/#selected-work");

    [Route("resume")]
    public IActionResult Resume([FromServices] IWebHostEnvironment environment)
    {
        if (System.IO.File.Exists(Path.Combine(environment.WebRootPath, "resume.pdf")))
        {
            return Redirect("/Tiwari_Suhani_Resume.pdf");
        }
        return View();
    }

    // The résumé opens in the browser, and saving it from there names the file Tiwari_Suhani_Resume.pdf
    [Route("Tiwari_Suhani_Resume.pdf")]
    public IActionResult ResumeFile([FromServices] IWebHostEnvironment environment)
    {
        var path = Path.Combine(environment.WebRootPath, "resume.pdf");
        if (!System.IO.File.Exists(path)) return Redirect("/resume");
        Response.Headers.ContentDisposition = "inline; filename=\"Tiwari_Suhani_Resume.pdf\"";
        return PhysicalFile(path, "application/pdf");
    }

    // suhanitiwari.com/resume/download: the PDF saved as Tiwari_Suhani_Resume.pdf
    [Route("resume/download")]
    public IActionResult ResumeDownload([FromServices] IWebHostEnvironment environment)
    {
        var path = Path.Combine(environment.WebRootPath, "resume.pdf");
        if (!System.IO.File.Exists(path)) return Redirect("/resume");
        return PhysicalFile(path, "application/pdf", "Tiwari_Suhani_Resume.pdf");
    }

    // Passions is the last big part of the home page
    public IActionResult Make() => ToHome("playground");

    // World moved out into its own project: github.com/suhxnitiwari/suhani-world

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
