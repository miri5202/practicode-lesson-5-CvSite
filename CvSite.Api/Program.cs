using CvSite.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Options: קורא את הסקשן GitHubIntegrationOptions מה-Configuration (כולל secrets.json)
builder.Services.Configure<GitHubIntegrationOptions>(
    builder.Configuration.GetSection(nameof(GitHubIntegrationOptions)));

// Cache + Decorator עם Scrutor
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IGitHubService, GitHubService>();
builder.Services.Decorate<IGitHubService, CachedGitHubService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();