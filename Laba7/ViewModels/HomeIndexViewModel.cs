using Lab7Site.Models;

namespace Lab7Site.ViewModels;

public class HomeIndexViewModel
{
    public List<Post> Latest { get; set; } = new();
    public List<Post> Popular { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public int PostCount { get; set; }
    public int CommentCount { get; set; }
    public int CategoryCount { get; set; }
}
