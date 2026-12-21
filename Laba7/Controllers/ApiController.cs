using Lab7Site.Data;
using Lab7Site.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab7Site.Controllers;

[ApiController]
[Route("api")]
public class ApiController : ControllerBase
{
    private readonly AppDbContext _db;

    public ApiController(AppDbContext db) => _db = db;

    [HttpGet("posts")]
    public async Task<IActionResult> GetPosts(int? categoryId, string? search, int page = 1)
    {
        page = page < 1 ? 1 : page;
        const int pageSize = 5;

        var query = _db.Posts.Where(p => p.IsPublished).AsQueryable();

        if (categoryId is > 0)
        {
            query = query.Where(p => p.CategoryId == categoryId);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Title.Contains(term) || p.Summary.Contains(term));
        }

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new
            {
                p.Id,
                p.Title,
                p.Slug,
                p.Summary,
                p.Author,
                p.Views,
                p.CreatedAt,
                Category = p.Category == null ? null : p.Category.Name
            })
            .ToListAsync();

        return Ok(new { page, pageSize, total, items });
    }

    [HttpGet("posts/{id:int}")]
    public async Task<IActionResult> GetPost(int id)
    {
        var post = await _db.Posts
            .Include(p => p.Category)
            .Include(p => p.Comments)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post is null)
        {
            return NotFound(new { message = "Статья не найдена" });
        }

        return Ok(new
        {
            post.Id,
            post.Title,
            post.Slug,
            post.Summary,
            post.Content,
            post.Author,
            post.Views,
            post.CreatedAt,
            Category = post.Category?.Name,
            Comments = post.Comments
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new { c.Id, c.AuthorName, c.Text, c.CreatedAt })
        });
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var items = await _db.Categories
            .OrderBy(c => c.Name)
            .Select(c => new { c.Id, c.Name, c.Description, PostCount = c.Posts.Count })
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        return Ok(new
        {
            posts = await _db.Posts.CountAsync(),
            published = await _db.Posts.CountAsync(p => p.IsPublished),
            categories = await _db.Categories.CountAsync(),
            comments = await _db.Comments.CountAsync(),
            messages = await _db.ContactMessages.CountAsync(),
            totalViews = await _db.Posts.SumAsync(p => (int?)p.Views) ?? 0,
            generatedAt = DateTime.UtcNow
        });
    }

    [HttpPost("comments")]
    public async Task<IActionResult> AddComment([FromBody] CommentRequest request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.AuthorName) || string.IsNullOrWhiteSpace(request.Text))
        {
            return BadRequest(new { message = "Укажите имя и текст комментария" });
        }

        var postExists = await _db.Posts.AnyAsync(p => p.Id == request.PostId);
        if (!postExists)
        {
            return NotFound(new { message = "Статья не найдена" });
        }

        var comment = new Comment
        {
            PostId = request.PostId,
            AuthorName = request.AuthorName.Trim(),
            Text = request.Text.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPost), new { id = request.PostId },
            new { comment.Id, comment.PostId, comment.AuthorName, comment.Text, comment.CreatedAt });
    }

    public record CommentRequest(int PostId, string AuthorName, string Text);
}
