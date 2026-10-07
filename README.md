# Agent Software Team

A .NET foundation for an AI software development team, designed around typed handoffs, bounded context, separately stored state and artifacts, deterministic routing, bounded repair, least-privilege execution, and approval for dangerous actions.

**Current milestone: 1 — Evren provider probe.** The only agent is a temporary provider connectivity probe. The seven production roles and workflow execution are intentionally not implemented.

## Structure

- `src/AgentSoftwareTeam.Core` — domain types and the typed provider probe result.
- `src/AgentSoftwareTeam.Orchestration` — future workflow, artifact, runner, and approval contracts.
- `src/AgentSoftwareTeam.Infrastructure` — Evren options, OpenAI-compatible Chat Completions client, and probe AIAgent.
- `src/AgentSoftwareTeam.Cli` — startup summary and explicit provider probe command.
- `tests/AgentSoftwareTeam.Core.Tests` — core contract tests.

## Evren configuration

The Infrastructure factory builds an OpenAI .NET chat client with the configured custom endpoint, adapts it to Microsoft Agent Framework's `AIAgent`, and sends one tiny request. The CLI loads .NET User Secrets first and environment variables second. Environment keys use double underscores: `Evren__BaseUrl`, `Evren__ApiKey`, and `Evren__Model`. As a key-only fallback, `EVREN_API_KEY` is also accepted.

Set local values (replace placeholders; do not commit them):

```powershell
dotnet user-secrets set "Evren:BaseUrl" "<EVREN_BASE_URL>" --project src/AgentSoftwareTeam.Cli
dotnet user-secrets set "Evren:ApiKey" "<EVREN_API_KEY>" --project src/AgentSoftwareTeam.Cli
dotnet user-secrets set "Evren:Model" "qwen/qwen3.8-flash-next" --project src/AgentSoftwareTeam.Cli
```

Run the explicit probe with `dotnet run --project src/AgentSoftwareTeam.Cli -- probe-provider`. It requests strict JSON and validates the exact expected shape locally. It has a bounded timeout and reports sanitized failure categories. Default CLI execution makes zero LLM calls and does not require provider configuration.

## Build and test

```powershell
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AgentSoftwareTeam.Cli
```

## Deferred

The real Manager, Architect, Backend, Frontend, Security, QA, and DevOps agents; workflows; persistence; Codex worker; retries; and telemetry are deferred. Provider-specific code stays in Infrastructure; no Responses API dependency is assumed, while the domain result is provider-neutral.
