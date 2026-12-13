namespace CvSite.Service;

// ההגדרות נטענות מ-secrets.json (בפיתוח) או ממשתני סביבה (ב-production)
public class GitHubIntegrationOptions
{
    public string UserName { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}
