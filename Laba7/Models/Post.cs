using System.ComponentModel.DataAnnotations;

namespace Lab7Site.Models;

public class Post
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите заголовок")]
    [StringLength(150, MinimumLength = 3)]
    [Display(Name = "Заголовок")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Адрес (slug)")]
    [StringLength(160)]
    public string? Slug { get; set; }

    [Required(ErrorMessage = "Введите краткое описание")]
    [StringLength(300)]
    [Display(Name = "Краткое описание")]
    public string Summary { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите текст статьи")]
    [Display(Name = "Текст статьи")]
    public string Content { get; set; } = string.Empty;

    [Display(Name = "Автор")]
    [StringLength(80)]
    public string? Author { get; set; } = "Редакция";

    [Display(Name = "Опубликовано")]
    public bool IsPublished { get; set; } = true;

    [Display(Name = "Дата создания")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    [Display(Name = "Просмотры")]
    public int Views { get; set; }

    [Display(Name = "Категория")]
    public int? CategoryId { get; set; }

    public Category? Category { get; set; }

    public List<Comment> Comments { get; set; } = new();
}
