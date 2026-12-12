namespace Cvsite.Services.Models
{
    public class PortfolioRepository
    {
        public string Name { get; set; } = string.Empty;

        public List<string> Languages { get; set; } = new();

        public DateTimeOffset? LastCommit { get; set; }

        public int Stars { get; set; }

        public int PullRequests { get; set; }

        public string? WebsiteUrl { get; set; }

        public string RepositoryUrl { get; set; } = string.Empty;
    }
}