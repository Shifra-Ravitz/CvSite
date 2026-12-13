using Cvsite.Services.Models;

namespace Cvsite.Services.Interfaces
{
    public interface IGitHubService
    {
        Task<List<PortfolioRepository>> GetPortfolio();

        Task<List<RepositorySearchResult>> SearchRepositories(
            string? name = null,
            string? language = null,
            string? username = null);
        Task<bool> HasNewActivity(DateTimeOffset since);
    }
}