using System.ComponentModel.DataAnnotations;

namespace Lab7Site.Models;

public class ContactMessage
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Представьтесь")]
    [StringLength(80)]
    [Display(Name = "Имя")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите e-mail")]
    [EmailAddress(ErrorMessage = "Некорректный e-mail")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите сообщение")]
    [StringLength(2000)]
    [Display(Name = "Сообщение")]
    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; }
}
