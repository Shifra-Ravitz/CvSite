using Octokit;
using Microsoft.Extensions.Options;
using Cvsite.Services.Options;
using Cvsite.Services.Models;
using Cvsite.Services.Interfaces;

namespace Cvsite.Services.Services
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly string _username;
        private readonly GitHubClient _publicClient;
        public GitHubService(IOptions<GitHubOptions> options)
        {
            _username = options.Value.Username;

            _client = new GitHubClient(
                new ProductHeaderValue("CvSite"));

            _client.Credentials =
                new Credentials(options.Value.Token);
            _publicClient = new GitHubClient(
                new ProductHeaderValue("CvSite"));
        }

        public async Task<List<PortfolioRepository>> GetPortfolio()
        {
            var repositories =
                await _client.Repository.GetAllForCurrent();

            List<PortfolioRepository> portfolio = new();

            foreach (var repo in repositories)
            {
                // Filter repositories
                if (!string.Equals(repo.Owner.Login, _username,
                    StringComparison.OrdinalIgnoreCase) || repo.Private)
                {
                    continue;
                }

                // Get programming languages
                var languages = await _client.Repository
                    .GetAllLanguages(repo.Id);

                // Get last commit
                DateTimeOffset? lastCommit = null;

                try
                {
                    var commits = await _client.Repository.Commit.GetAll(
                        repo.Id,
                        new CommitRequest(),
                        new ApiOptions
                        {
                            PageSize = 1,
                            PageCount = 1
                        });

                    lastCommit = commits.FirstOrDefault()
                        ?.Commit.Committer.Date;
                }
                catch (ApiException ex)
                    when (ex.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    lastCommit = null;
                }

                // Get all pull requests
                var pullRequests = await _client.PullRequest
                    .GetAllForRepository(
                        repo.Id,
                        new PullRequestRequest
                        {
                            State = ItemStateFilter.All
                        });

                // Create portfolio object
                portfolio.Add(new PortfolioRepository
                {
                    Name = repo.Name,
                    Languages = languages.Select(l => l.Name).ToList(),
                    LastCommit = lastCommit,
                    Stars = repo.StargazersCount,
                    PullRequests = pullRequests.Count,
                    WebsiteUrl = repo.Homepage,
                    RepositoryUrl = repo.HtmlUrl
                });
            }

            return portfolio;
        }
        public async Task<List<RepositorySearchResult>> SearchRepositories(
    string? name = null,
    string? language = null,
    string? username = null)
        {
            List<string> filters = new();

            if (!string.IsNullOrWhiteSpace(name))
            {
                filters.Add($"\"{name.Trim()}\" in:name");
            }

            if (!string.IsNullOrWhiteSpace(language))
            {
                filters.Add($"language:\"{language.Trim()}\"");
            }

            if (!string.IsNullOrWhiteSpace(username))
            {
                filters.Add($"user:{username.Trim()}");
            }

            filters.Add("is:public");

            string query = string.Join(" ", filters);

            var request = new SearchRepositoriesRequest(query)
            {
                PerPage = 30
            };

            var result = await _publicClient.Search.SearchRepo(request);

            return result.Items
                .Where(repo => !repo.Private)
                .Select(repo => new RepositorySearchResult
                {
                    Name = repo.Name,
                    Owner = repo.Owner.Login,
                    Language = repo.Language,
                    Description = repo.Description,
                    Stars = repo.StargazersCount,
                    RepositoryUrl = repo.HtmlUrl
                })
                .ToList();
        }
        public async Task<bool> HasNewActivity(DateTimeOffset since)
        {
            var events = await _client.Activity.Events
                .GetAllUserPerformed(_username);

            return events.Any(e => e.CreatedAt > since);
        }
    }
}