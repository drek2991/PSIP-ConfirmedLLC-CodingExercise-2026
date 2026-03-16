using System.Text.Json.Serialization;

namespace GitHubReposConsole.Models;

/// <summary>
/// Model for GitHub API repository response (list repos endpoint).
/// </summary>
public class GitHubApiRepo
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    [JsonPropertyName("stargazers_count")]
    public int StargazersCount { get; set; }

    public string? Language { get; set; }

    [JsonPropertyName("html_url")]
    public string HtmlUrl { get; set; } = string.Empty;

    [JsonPropertyName("updated_at")]
    public DateTime? UpdatedAt { get; set; }
}
