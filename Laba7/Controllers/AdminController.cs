using Lab7Site.Data;
using Lab7Site.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab7Site.Controllers;

[Authorize]
public class AdminController : Controller
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var vm = new AdminIndexViewModel
        {
            PostCount = await _db.Posts.CountAsync(),
            PublishedCount = await _db.Posts.CountAsync(p => p.IsPublished),
            CommentCount = await _db.Comments.CountAsync(),
            MessageCount = await _db.ContactMessages.CountAsync(),
            UnreadMessages = await _db.ContactMessages.CountAsync(m => !m.IsRead),
            LatestMessages = await _db.ContactMessages
                .OrderByDescending(m => m.CreatedAt)
                .Take(5)
                .ToListAsync(),
            RecentPosts = await _db.Posts
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreatedAt)
                .Take(5)
                .ToListAsync()
        };

        return View(vm);
    }

    public async Task<IActionResult> Messages()
    {
        var messages = await _db.ContactMessages
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();
        return View(messages);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleRead(int id)
    {
        var message = await _db.ContactMessages.FindAsync(id);
        if (message is not null)
        {
            message.IsRead = !message.IsRead;
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Messages));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMessage(int id)
    {
        var message = await _db.ContactMessages.FindAsync(id);
        if (message is not null)
        {
            _db.ContactMessages.Remove(message);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Сообщение удалено.";
        }

        return RedirectToAction(nameof(Messages));
    }
}
