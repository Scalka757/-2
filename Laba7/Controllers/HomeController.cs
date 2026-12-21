using System.Diagnostics;
using Lab7Site.Data;
using Lab7Site.Models;
using Lab7Site.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab7Site.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var vm = new HomeIndexViewModel
        {
            Latest = await _db.Posts
                .Where(p => p.IsPublished)
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreatedAt)
                .Take(3)
                .ToListAsync(),
            Popular = await _db.Posts
                .Where(p => p.IsPublished)
                .Include(p => p.Category)
                .OrderByDescending(p => p.Views)
                .Take(4)
                .ToListAsync(),
            Categories = await _db.Categories
                .OrderBy(c => c.Name)
                .ToListAsync(),
            PostCount = await _db.Posts.CountAsync(),
            CommentCount = await _db.Comments.CountAsync(),
            CategoryCount = await _db.Categories.CountAsync()
        };

        return View(vm);
    }

    public IActionResult About() => View();

    [HttpGet]
    public IActionResult Contact() => View(new ContactMessage());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactMessage model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        model.CreatedAt = DateTime.UtcNow;
        _db.ContactMessages.Add(model);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Спасибо! Ваше сообщение отправлено.";
        return RedirectToAction(nameof(Contact));
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
