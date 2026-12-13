using CvSite.Service;
using CvSite.Service.Models;
using Microsoft.AspNetCore.Mvc;

namespace CvSite.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GitHubController : ControllerBase
{
    private readonly IGitHubService _gitHubService;

    public GitHubController(IGitHubService gitHubService)
    {
        _gitHubService = gitHubService;
    }

    // GET api/github/portfolio
    [HttpGet("portfolio")]
    public async Task<ActionResult<List<RepositoryInfo>>> GetPortfolio()
    {
        return Ok(await _gitHubService.GetPortfolioAsync());
    }

    // GET api/github/search?name=todo&language=csharp&user=octocat
    [HttpGet("search")]
    public async Task<ActionResult<List<RepositorySearchResult>>> SearchRepositories(
        [FromQuery] string? name, [FromQuery] string? language, [FromQuery] string? user)
    {
        if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(language) && string.IsNullOrWhiteSpace(user))
            return BadRequest("יש לשלוח לפחות פרמטר חיפוש אחד: name, language או user");

        return Ok(await _gitHubService.SearchRepositoriesAsync(name, language, user));
    }
}
