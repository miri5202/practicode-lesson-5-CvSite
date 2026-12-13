using CvSite.Service.Models;
using Microsoft.Extensions.Options;
using Octokit;

namespace CvSite.Service;

public class GitHubService : IGitHubService
{
    private readonly GitHubClient _client;        // מזוהה - לחשבון האישי
    private readonly GitHubClient _publicClient;  // ללא הזדהות - לחיפוש הכללי
    private readonly GitHubIntegrationOptions _options;

    public GitHubService(IOptions<GitHubIntegrationOptions> options)
    {
        _options = options.Value;

        _client = new GitHubClient(new ProductHeaderValue("CvSite"));
        if (!string.IsNullOrEmpty(_options.Token))
            _client.Credentials = new Credentials(_options.Token);

        _publicClient = new GitHubClient(new ProductHeaderValue("CvSite-Search"));
    }

    // ---------- GetPortfolio ----------
    public async Task<List<RepositoryInfo>> GetPortfolioAsync()
    {
        var repos = await _client.Repository.GetAllForUser(_options.UserName);

        // שולפים את המידע לכל ה-repositories במקביל
        var results = await Task.WhenAll(repos.Select(BuildRepositoryInfoAsync));
        return results.OrderByDescending(r => r.LastCommitDate).ToList();
    }

    private async Task<RepositoryInfo> BuildRepositoryInfoAsync(Repository repo)
    {
        var owner = repo.Owner.Login;
        var name = repo.Name;

        var languagesTask = _client.Repository.GetAllLanguages(owner, name);
        var pullsTask = _client.PullRequest.GetAllForRepository(owner, name,
            new PullRequestRequest { State = ItemStateFilter.All });
        var commitTask = GetLastCommitAsync(owner, name);

        await Task.WhenAll(languagesTask, pullsTask, commitTask);

        var lastCommit = commitTask.Result;

        return new RepositoryInfo
        {
            Name = repo.Name,
            Description = repo.Description,
            HtmlUrl = repo.HtmlUrl,
            Homepage = string.IsNullOrWhiteSpace(repo.Homepage) ? null : repo.Homepage,
            Stars = repo.StargazersCount,
            PullRequestsCount = pullsTask.Result.Count,
            Languages = languagesTask.Result.Select(l => l.Name).ToList(),
            LastCommitDate = lastCommit?.Commit.Author.Date,
            LastCommitMessage = lastCommit?.Commit.Message
        };
    }

    private async Task<GitHubCommit?> GetLastCommitAsync(string owner, string name)
    {
        try
        {
            var commits = await _client.Repository.Commit.GetAll(owner, name,
                new ApiOptions { PageSize = 1, PageCount = 1, StartPage = 1 });
            return commits.FirstOrDefault();
        }
        catch (ApiException)
        {
            // repository ריק מחזיר שגיאה (409) - פשוט אין קומיט
            return null;
        }
    }

    // ---------- SearchRepositories ----------
    public async Task<List<RepositorySearchResult>> SearchRepositoriesAsync(string? repoName, string? language, string? userName)
    {
        var request = string.IsNullOrWhiteSpace(repoName)
            ? new SearchRepositoriesRequest()
            : new SearchRepositoriesRequest(repoName) { In = new[] { InQualifier.Name } };

        if (!string.IsNullOrWhiteSpace(userName))
            request.User = userName;

        if (!string.IsNullOrWhiteSpace(language))
        {
            // תמיכה גם ב-"C#" וב-"C++"
            var normalized = language.Replace("#", "Sharp").Replace("+", "Plus").Replace(" ", "");
            if (Enum.TryParse<Language>(normalized, ignoreCase: true, out var lang))
                request.Language = lang;
        }

        var result = await _publicClient.Search.SearchRepo(request);

        return result.Items.Select(r => new RepositorySearchResult
        {
            Name = r.Name,
            Owner = r.Owner.Login,
            Description = r.Description,
            HtmlUrl = r.HtmlUrl,
            Language = r.Language,
            Stars = r.StargazersCount,
            UpdatedAt = r.UpdatedAt
        }).ToList();
    }

    // ---------- בשביל האתגר ----------
    public async Task<DateTimeOffset?> GetLastUserActivityAsync()
    {
        var events = await _client.Activity.Events.GetAllUserPerformed(_options.UserName,
            new ApiOptions { PageSize = 1, PageCount = 1 });
        return events.FirstOrDefault()?.CreatedAt;
    }
}
