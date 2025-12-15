

using Microsoft.AspNetCore.Mvc;
using GitHubService;
using Microsoft.Extensions.Options;

namespace GitHubPortfolioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase
    {
        private readonly IGitHubClientService _gitHubService;
        private readonly GitHubOptions _gitHubOptions;

        public PortfolioController(IGitHubClientService gitHubService, IOptions<GitHubOptions> options)
        {
            _gitHubService = gitHubService;
            _gitHubOptions = options.Value;
        }

        [HttpGet("GetPortfolio")]
        public async Task<IActionResult> GetPortfolio()
        {
            try
            {
                var username = _gitHubOptions.Username;

                if (string.IsNullOrEmpty(username))
                {
                    return BadRequest("GitHub username is not configured.");
                }

                var repositories = await _gitHubService.GetPortfolioAsync(username);
                return Ok(repositories);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        [HttpGet("SearchRepositories")]
        public async Task<IActionResult> SearchRepositories(
                string? repoName,
                [FromQuery] List<string>? languages,
                string? username)
        {
            if (string.IsNullOrEmpty(username))
            {
                username = _gitHubOptions.Username;
            }

            if (string.IsNullOrEmpty(username))
                return BadRequest("Username is required.");

            var repositories = await _gitHubService.GetPortfolioAsync(username);
            var results = new List<RepositoryDetails>();

            foreach (var repo in repositories)
            {
                var details = await _gitHubService.GetRepositoryDetailsAsync(username, repo.Name);

                if (!string.IsNullOrEmpty(repoName) && !details.Name.Contains(repoName, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (languages != null && languages.Any())
                {
                    if (details.Languages == null ||
                        !details.Languages.Intersect(languages, StringComparer.OrdinalIgnoreCase).Any())
                        continue;
                }

                results.Add(details);
            }

            return Ok(results);
        }
    }
}
