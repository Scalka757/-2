using Lab7Site.Models;

namespace Lab7Site.ViewModels;

public class AdminIndexViewModel
{
    public int PostCount { get; set; }
    public int PublishedCount { get; set; }
    public int CommentCount { get; set; }
    public int MessageCount { get; set; }
    public int UnreadMessages { get; set; }
    public List<ContactMessage> LatestMessages { get; set; } = new();
    public List<Post> RecentPosts { get; set; } = new();
}
