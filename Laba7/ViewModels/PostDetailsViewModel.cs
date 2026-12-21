using Lab7Site.Models;

namespace Lab7Site.ViewModels;

public class PostDetailsViewModel
{
    public Post Post { get; set; } = new();
    public List<Post> Related { get; set; } = new();
    public Comment NewComment { get; set; } = new();
}
