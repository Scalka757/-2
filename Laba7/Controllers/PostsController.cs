using Lab7Site.Data;
using Lab7Site.Models;
using Lab7Site.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab7Site.Controllers;

public class PostsController : Controller
{
    private readonly AppDbContext _db;

    public PostsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(int? categoryId, string? search, int page = 1)
    {
        page = page < 1 ? 1 : page;
        const int pageSize = 4;

        var query = _db.Posts.Where(p => p.IsPublished).Include(p => p.Category).AsQueryable();

        if (categoryId is > 0)
        {
            query = query.Where(p => p.CategoryId == categoryId);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Title.Contains(term) || p.Summary.Contains(term));
        }

        var vm = new PostsIndexViewModel
        {
            CategoryId = categoryId,
            Search = search,
            Page = page,
            PageSize = pageSize,
            TotalCount = await query.CountAsync(),
            Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync(),
            Posts = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync()
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var post = await _db.Posts
            .Include(p => p.Category)
            .Include(p => p.Comments)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post is null)
        {
            return NotFound();
        }

        post.Views++;
        await _db.SaveChangesAsync();

        post.Comments = post.Comments.OrderByDescending(c => c.CreatedAt).ToList();

        var vm = new PostDetailsViewModel
        {
            Post = post,
            Related = await _db.Posts
                .Where(p => p.IsPublished && p.Id != post.Id &&
                            (post.CategoryId == null || p.CategoryId == post.CategoryId))
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreatedAt)
                .Take(3)
                .ToListAsync()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(Comment model)
    {
        if (!ModelState.IsValid)
        {
            return View("Details", await BuildDetailsAsync(model.PostId, model));
        }

        model.CreatedAt = DateTime.UtcNow;
        _db.Comments.Add(model);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Комментарий добавлен.";
        return RedirectToAction(nameof(Details), new { id = model.PostId });
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        return View(new Post());
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Post model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
            return View(model);
        }

        model.CreatedAt = DateTime.UtcNow;
        model.Slug = await MakeUniqueSlugAsync(model.Slug, model.Title, null);
        model.Views = 0;

        _db.Posts.Add(model);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Статья создана.";
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var post = await _db.Posts.FindAsync(id);
        if (post is null)
        {
            return NotFound();
        }

        ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        return View(post);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Post model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
            return View(model);
        }

        var post = await _db.Posts.FindAsync(id);
        if (post is null)
        {
            return NotFound();
        }

        post.Title = model.Title;
        post.Summary = model.Summary;
        post.Content = model.Content;
        post.Author = model.Author;
        post.CategoryId = model.CategoryId;
        post.IsPublished = model.IsPublished;
        post.Slug = await MakeUniqueSlugAsync(model.Slug, model.Title, id);
        post.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        TempData["Success"] = "Изменения сохранены.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var post = await _db.Posts
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        return post is null ? NotFound() : View(post);
    }

    [Authorize]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var post = await _db.Posts.FindAsync(id);
        if (post is not null)
        {
            _db.Posts.Remove(post);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Статья удалена.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<PostDetailsViewModel> BuildDetailsAsync(int id, Comment? newComment = null)
    {
        var post = await _db.Posts
            .Include(p => p.Category)
            .Include(p => p.Comments)
            .FirstOrDefaultAsync(p => p.Id == id) ?? new Post();

        post.Comments = post.Comments.OrderByDescending(c => c.CreatedAt).ToList();

        return new PostDetailsViewModel
        {
            Post = post,
            NewComment = newComment ?? new Comment { PostId = id }
        };
    }

    private async Task<string> MakeUniqueSlugAsync(string? slug, string title, int? currentId)
    {
        var baseSlug = string.IsNullOrWhiteSpace(slug) ? DbInitializer.Slugify(title) : DbInitializer.Slugify(slug!);
        var candidate = baseSlug;
        var counter = 2;

        while (await _db.Posts.AnyAsync(p => p.Slug == candidate && p.Id != currentId))
        {
            candidate = $"{baseSlug}-{counter++}";
        }

        return candidate;
    }
}
