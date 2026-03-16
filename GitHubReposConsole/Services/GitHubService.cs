using System.Net.Http.Headers;
using System.Text.Json;
using GitHubReposConsole.Models;

namespace GitHubReposConsole.Services;

public class GitHubService
{
    private static readonly HttpClient HttpClient = new()
    {
        BaseAddress = new Uri("https://api.github.com"),
        DefaultRequestHeaders =
        {
            UserAgent = { new ProductInfoHeaderValue("GitHubReposConsole", "1.0") },
            Accept = { new MediaTypeWithQualityHeaderValue("application/vnd.github.v3+json") }
        }
    };

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<List<GitHubApiRepo>> GetPublicRepositoriesAsync(string username, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty.", nameof(username));

        var url = $"/users/{Uri.EscapeDataString(username.Trim())}/repos?per_page=100&sort=updated";
        var response = await HttpClient.GetAsync(url, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                throw new InvalidOperationException($"User '{username}' not found.");
            response.EnsureSuccessStatusCode();
        }

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var repos = JsonSerializer.Deserialize<List<GitHubApiRepo>>(content, JsonOptions);
        return repos ?? new List<GitHubApiRepo>();
    }

    public static List<NormalizedRepo> ToNormalizedTopFive(IEnumerable<GitHubApiRepo> repos)
    {
        return repos
            .OrderByDescending(r => r.StargazersCount)
            .Take(5)
            .Select(r => new NormalizedRepo
            {
                Name = r.Name,
                Description = r.Description ?? "",
                Stars = r.StargazersCount,
                PrimaryLanguage = r.Language ?? "",
                RepositoryUrl = r.HtmlUrl,
                LastUpdated = r.UpdatedAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? ""
            })
            .ToList();
    }
}
