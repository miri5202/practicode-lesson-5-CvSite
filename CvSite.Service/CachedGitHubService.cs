using CvSite.Service.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CvSite.Service;

// Decorator: עוטף את GitHubService ומוסיף Cache ל-GetPortfolio
public class CachedGitHubService : IGitHubService
{
    private const string PortfolioCacheKey = "portfolio";

    private readonly IGitHubService _inner;
    private readonly IMemoryCache _cache;

    public CachedGitHubService(IGitHubService inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<List<RepositoryInfo>> GetPortfolioAsync()
    {
        if (_cache.TryGetValue(PortfolioCacheKey, out CachedPortfolio? cached) && cached != null)
        {
            // אתגר: בודקים אם המשתמש עשה פעולה ב-GitHub מאז השליפה האחרונה
            var lastActivity = await _inner.GetLastUserActivityAsync();
            if (lastActivity == null || lastActivity <= cached.FetchedAt)
                return cached.Data;   // אין שינוי - מחזירים מה-Cache
        }

        // אין Cache או שהמידע לא טרי - שולפים מחדש
        var fresh = await _inner.GetPortfolioAsync();

        _cache.Set(PortfolioCacheKey,
            new CachedPortfolio(fresh, DateTimeOffset.UtcNow),
            new MemoryCacheEntryOptions
            {
                // גם ניקוי כל כמה דקות (הדרישה הבסיסית)
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
            });

        return fresh;
    }

    // החיפוש לא נשמר ב-Cache - מעבירים הלאה
    public Task<List<RepositorySearchResult>> SearchRepositoriesAsync(string? repoName, string? language, string? userName)
        => _inner.SearchRepositoriesAsync(repoName, language, userName);

    public Task<DateTimeOffset?> GetLastUserActivityAsync()
        => _inner.GetLastUserActivityAsync();

    private record CachedPortfolio(List<RepositoryInfo> Data, DateTimeOffset FetchedAt);
}
