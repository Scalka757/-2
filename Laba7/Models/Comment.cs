using System.ComponentModel.DataAnnotations;

namespace Lab7Site.Models;

public class Comment
{
    public int Id { get; set; }

    public int PostId { get; set; }
    public Post? Post { get; set; }

    [Required(ErrorMessage = "Представьтесь")]
    [StringLength(60)]
    [Display(Name = "Имя")]
    public string AuthorName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите комментарий")]
    [StringLength(1000)]
    [Display(Name = "Комментарий")]
    public string Text { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
