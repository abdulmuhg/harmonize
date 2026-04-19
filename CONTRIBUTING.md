# Contributing to Harmonize

Thank you for your interest in contributing!

## Getting Started

1. Fork the repository
2. Clone your fork: `git clone https://github.com/abdulmuhg/harmonize.git`
3. Follow the setup steps in [README.md](README.md)
4. Copy the example config: `cp src/Harmonize.Api/appsettings.Development.example.json src/Harmonize.Api/appsettings.Development.json`
5. Fill in your Spotify and YouTube credentials

## Development Workflow

1. Create a branch: `git checkout -b feat/your-feature`
2. Write tests first (the project uses xUnit)
3. Make your changes
4. Run tests: `dotnet test`
5. Commit and open a pull request against `main`

## Commit Message Style

Use [Conventional Commits](https://www.conventionalcommits.org/):
- `feat:` new feature
- `fix:` bug fix
- `chore:` maintenance (deps, config, etc.)
- `test:` test changes only
- `docs:` documentation only

## Pull Requests

- Keep PRs focused — one concern per PR
- All tests must pass
- Add or update tests for any changed behavior
- Describe *why* the change is needed, not just what it does

## Reporting Issues

Use the GitHub issue templates. Include steps to reproduce and expected vs actual behavior.
