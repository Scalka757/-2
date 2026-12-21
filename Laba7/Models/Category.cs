using System.ComponentModel.DataAnnotations;

namespace Lab7Site.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите название категории")]
    [StringLength(60)]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    public List<Post> Posts { get; set; } = new();
}
