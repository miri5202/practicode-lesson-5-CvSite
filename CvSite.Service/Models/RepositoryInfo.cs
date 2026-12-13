namespace CvSite.Service.Models;

// מידע על repository בתיק העבודות
public class RepositoryInfo
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string HtmlUrl { get; set; } = string.Empty;
    public string? Homepage { get; set; }          // קישור לאתר (אם יש)
    public int Stars { get; set; }
    public int PullRequestsCount { get; set; }
    public DateTimeOffset? LastCommitDate { get; set; }
    public string? LastCommitMessage { get; set; }
    public List<string> Languages { get; set; } = new();
}
