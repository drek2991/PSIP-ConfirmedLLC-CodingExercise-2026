using System.Text.Json;
using GitHubReposConsole.Models;
using GitHubReposConsole.Services;

const string OutputFileName = "repos.json";

Console.WriteLine("GitHub Top Repositories");
Console.WriteLine("----------------------");

string? username = args.Length > 0 ? args[0] : null;
if (string.IsNullOrWhiteSpace(username))
{
    Console.Write("Enter GitHub username: ");
    username = Console.ReadLine()?.Trim();
}

if (string.IsNullOrWhiteSpace(username))
{
    Console.WriteLine("Error: No username provided.");
    Environment.Exit(1);
}

var service = new GitHubService();
List<NormalizedRepo> normalized;

try
{
    var repos = await service.GetPublicRepositoriesAsync(username);
    if (repos.Count == 0)
    {
        Console.WriteLine($"No public repositories found for user '{username}'.");
        await WriteEmptyJsonToOutputAsync(OutputFileName);
        Environment.Exit(0);
        return;
    }
    normalized = GitHubService.ToNormalizedTopFive(repos);
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"Network/API error: {ex.Message}");
    Environment.Exit(1);
    return;
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
    Environment.Exit(1);
    return;
}

// Console output
Console.WriteLine($"\nTop 5 repositories by stars for '{username}':\n");
for (var i = 0; i < normalized.Count; i++)
{
    var r = normalized[i];
    Console.WriteLine($"{i + 1}. {r.Name}");
    Console.WriteLine($"   Description: {r.Description}");
    Console.WriteLine($"   Stars: {r.Stars}  |  Language: {r.PrimaryLanguage}");
    Console.WriteLine($"   URL: {r.RepositoryUrl}");
    Console.WriteLine($"   Last updated: {r.LastUpdated}");
    Console.WriteLine();
}

// Write JSON for React app (solution root and react-app/public so dev server can serve it)
var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
var json = JsonSerializer.Serialize(normalized, jsonOptions);
var projectDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
var solutionDir = Path.GetFullPath(Path.Combine(projectDir, ".."));
var outputPath = Path.Combine(solutionDir, OutputFileName);
await File.WriteAllTextAsync(outputPath, json);
Console.WriteLine($"Results written to: {outputPath}");
var reactPublicPath = Path.Combine(solutionDir, "react-app", "public", OutputFileName);
try
{
    await File.WriteAllTextAsync(reactPublicPath, json);
    Console.WriteLine($"Also written to: {reactPublicPath}");
}
catch (IOException) { /* ignore if react-app not present */ }

static async Task WriteEmptyJsonToOutputAsync(string fileName)
{
    var projectDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
    var solutionDir = Path.GetFullPath(Path.Combine(projectDir, ".."));
    var path = Path.Combine(solutionDir, fileName);
    await File.WriteAllTextAsync(path, "[]");
    Console.WriteLine($"Empty results written to: {path}");
    var reactPublicPath = Path.Combine(solutionDir, "react-app", "public", fileName);
    try { await File.WriteAllTextAsync(reactPublicPath, "[]"); } catch (IOException) { }
}
