namespace CvSite.Service.Models;

// תוצאת חיפוש כללי ב-GitHub
public class RepositorySearchResult
{
    public string Name { get; set; } = string.Empty;
    public string Owner { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string HtmlUrl { get; set; } = string.Empty;
    public string? Language { get; set; }
    public int Stars { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
