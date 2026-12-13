using CvSite.Service.Models;

namespace CvSite.Service;

public interface IGitHubService
{
    Task<List<RepositoryInfo>> GetPortfolioAsync();

    Task<List<RepositorySearchResult>> SearchRepositoriesAsync(string? repoName, string? language, string? userName);

    // מועד הפעולה האחרונה של המשתמש ב-GitHub (בשביל האתגר)
    Task<DateTimeOffset?> GetLastUserActivityAsync();
}
