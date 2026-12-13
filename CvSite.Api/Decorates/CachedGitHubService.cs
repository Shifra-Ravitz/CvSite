using Cvsite.Services.Interfaces;
using Cvsite.Services.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CvSite.Api.Decorators
{
    public class CachedGitHubService : IGitHubService
    {
        private readonly IGitHubService _innerService;
        private readonly IMemoryCache _cache;

        private const string PortfolioCacheKey = "Portfolio";

        public CachedGitHubService(
            IGitHubService innerService,
            IMemoryCache cache)
        {
            _innerService = innerService;
            _cache = cache;
        }

        public async Task<List<PortfolioRepository>> GetPortfolio()
        {
            if (_cache.TryGetValue(
                PortfolioCacheKey,
                out PortfolioCacheEntry? entry)
                && entry != null)
            {
                bool hasNewActivity =
                    await _innerService.HasNewActivity(
                        entry.LastFetchedAt);

                if (!hasNewActivity)
                {
                    return entry.Portfolio;
                }

                _cache.Remove(PortfolioCacheKey);
            }

            var fetchedAt = DateTimeOffset.UtcNow;

            var portfolio = await _innerService.GetPortfolio();

            var newEntry = new PortfolioCacheEntry
            {
                Portfolio = portfolio,
                LastFetchedAt = fetchedAt
            };

            _cache.Set(PortfolioCacheKey, newEntry);

            return portfolio;
        }

        public Task<List<RepositorySearchResult>> SearchRepositories(
            string? name = null,
            string? language = null,
            string? username = null)
        {
            return _innerService.SearchRepositories(
                name,
                language,
                username);
        }

        public Task<bool> HasNewActivity(DateTimeOffset since)
        {
            return _innerService.HasNewActivity(since);
        }
    }
}