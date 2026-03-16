using System.Text.Json.Serialization;

namespace GitHubReposConsole.Models;

/// <summary>
/// Internal normalized model written to JSON for the React app.
/// </summary>
public class NormalizedRepo
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("stars")]
    public int Stars { get; set; }

    [JsonPropertyName("primaryLanguage")]
    public string PrimaryLanguage { get; set; } = string.Empty;

    [JsonPropertyName("repositoryUrl")]
    public string RepositoryUrl { get; set; } = string.Empty;

    [JsonPropertyName("lastUpdated")]
    public string LastUpdated { get; set; } = string.Empty;
}
