# GitHub Top Repositories – Confirmed LLC Coding Exercise

This is a **C#/.NET console app** that fetches a user’s top 5 GitHub repos by stars and writes normalized JSON, and a **React** UI that displays that data with search, sort, and expand/collapse.

## What’s included

- **Part A – Console app** (`GitHubReposConsole/`): Accepts a GitHub username (argument or prompt), calls the GitHub API, maps to an internal model, selects top 5 by stargazer count, prints readable output, and writes `repos.json` (solution root and `react-app/public/` when possible).
- **Part B – React app** (`react-app/`): Loads `repos.json` from the dev server’s `public` folder, shows repos in a list with **search** (name/description/language), **sort** (stars, name, last updated, language), and **expand/collapse** details per repo.

## Development Process

As a developer primarily experienced in Ruby on Rails, Python, and SML, I approached this project as an opportunity to rapidly learn and apply the C#/.NET and React ecosystems. I utilized the **Cursor AI** code editor to assist with C# syntax, boilerplate setup, and React hooks. This allowed me to focus my energy on high-level architectural decisions, such as data normalization and the decoupled pipeline.

## How to run

### Part A – Console app

1. From the repo root:
   ```bash
   cd GitHubReposConsole
   dotnet run
   ```
   When prompted, enter a GitHub username. Or pass it as an argument:
   ```bash
   dotnet run -- octocat
   ```
2. The app prints the top 5 repos and writes `repos.json` to the solution root and, if present, to `react-app/public/repos.json` so the React app can serve it.

### Part B – React app

1. From the repo root:
   ```bash
   cd react-app
   npm run dev
   ```
2. Open the URL shown. The app loads `/repos.json`; use the sample data in `public/repos.json` or run the console app first so `repos.json` is written into `react-app/public/`.

## Assumptions

- GitHub’s public API is used without authentication (rate limits apply).
- “Top 5” means by `stargazers_count`; the console fetches up to 100 repos per user (API limit) and then takes the top 5.
- The React app expects `repos.json` at the path served as `/repos.json` (from `react-app/public/repos.json`).
- JSON schema: array of `{ name, description, stars, primaryLanguage, repositoryUrl, lastUpdated }`.

---

# Short design note

## 1. Supporting multiple CRM providers in the future

- **Abstraction**: Use abstraction for fetching repos from a provider: e.g. `IRepoSource` or `IProviderClient` with a method like `GetRepositoriesAsync(username)` to return a common output.
- **Implementing adapters for different APIs**: Implement one adapter per provider (e.g. `GitHubRepoSource`, `GitLabRepoSource`, future CRM-specific clients). Each adapter handles that provider’s API and maps into the shared model.
- **Normalization**: Keep normalization in one place (e.g. a shared service or inside each adapter) so the rest of the app only sees/interacts with the normalized format.

## 2. Main technical concerns for a real Google or HubSpot integration

- **Authentication and API handling**: OAuth2 or API keys, moving away from anonymous requests; secure storage and refresh of tokens; handling rate limits
- **Data model**: Aligning our domain model with each provider’s; handling missing or optional fields and provider-specific enums. This would require further understanding of business logic.
- **Security and compliance**: Validating and sanitizing data; compliance with provider terms of API use.
- **Observability**: Logging, metrics, and alerting so we can detect and debug integration failures quickly.

## 3. What to add next for production

- **Testing**: Unit and integration tests for models, code logic, API clients, mapping, and UI implementation.
- **Configuration for APIs**: Externalized config (e.g. `appsettings`, env vars) for API URLs, keys (via secret manager), and feature flags.
- **Logging and monitoring**: Structured logging and correlation IDs for debugging/security; metrics (e.g. request count, latency, error rate); alerts on failures.
- **Security**: Validation of inputs and outputs; secure handling when the integration touches customer and private data.
