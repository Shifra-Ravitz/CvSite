using Microsoft.AspNetCore.Mvc;
using Cvsite.Services.Interfaces;
using Cvsite.Services.Models;

namespace Cvsite.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GitHubController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public GitHubController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet("portfolio")]
        public async Task<ActionResult<List<PortfolioRepository>>> GetPortfolio()
        {
            var portfolio = await _gitHubService.GetPortfolio();

            return Ok(portfolio);
        }
        [HttpGet("search")]
        public async Task<ActionResult<List<RepositorySearchResult>>> SearchRepositories(
    [FromQuery] string? name = null,
    [FromQuery] string? language = null,
    [FromQuery] string? username = null)
        {
            var repositories = await _gitHubService.SearchRepositories(
                name,
                language,
                username);

            return Ok(repositories);
        }
    }
}
