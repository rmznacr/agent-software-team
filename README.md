# Agent Software Team

A .NET foundation for an AI software development team, designed around typed handoffs, bounded context, separately stored state and artifacts, deterministic routing, bounded repair, least-privilege execution, and approval for dangerous actions.

**Current milestone: 2 — Manager classification and deterministic routing.** Manager classifies a software request only; deterministic C# routing produces a plan. Architect, Backend, Frontend, Security, QA, and DevOps agents and workflow execution are not implemented yet.

## Structure

- `src/AgentSoftwareTeam.Core` — domain types, task classification, route plan, and typed provider probe result.
- `src/AgentSoftwareTeam.Orchestration` — deterministic task router and future workflow, artifact, runner, and approval contracts.
- `src/AgentSoftwareTeam.Infrastructure` — shared Evren chat client factory, Manager AIAgent/classifier, and provider probe.
- `src/AgentSoftwareTeam.Cli` — startup summary, provider probe, and task classification commands.
- `tests/AgentSoftwareTeam.Core.Tests` — contract, routing, and input-boundary tests.

## Evren configuration

The Infrastructure factory builds an OpenAI .NET chat client with the configured custom endpoint, adapts it to Microsoft Agent Framework's `AIAgent`, and sends one tiny request. The CLI loads .NET User Secrets first and environment variables second. Environment keys use double underscores: `Evren__BaseUrl`, `Evren__ApiKey`, and `Evren__Model`. As a key-only fallback, `EVREN_API_KEY` is also accepted.

Set local values (replace placeholders; do not commit them):

```powershell
dotnet user-secrets set "Evren:BaseUrl" "<EVREN_BASE_URL>" --project src/AgentSoftwareTeam.Cli
dotnet user-secrets set "Evren:ApiKey" "<EVREN_API_KEY>" --project src/AgentSoftwareTeam.Cli
dotnet user-secrets set "Evren:Model" "qwen/qwen3.8-flash-next" --project src/AgentSoftwareTeam.Cli
```

Run the explicit probe with `dotnet run --project src/AgentSoftwareTeam.Cli -- probe-provider`. It requests strict JSON and validates the exact expected shape locally. It has a bounded timeout and reports sanitized failure categories. Default CLI execution makes zero LLM calls and does not require provider configuration.

Run `dotnet run --project src/AgentSoftwareTeam.Cli -- classify-task "Add JWT login with refresh tokens and a React login page"` to make one bounded Manager call. The Manager returns a typed classification; the deterministic C# router decides the downstream role order. The Manager receives only concise instructions and the current request, limited to 4,000 characters. The default Manager model is `qwen/qwen3.8-flash-next`; `AgentModels:Manager` can override it. Default CLI execution still performs zero LLM calls.

## Build and test

```powershell
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AgentSoftwareTeam.Cli
```

## Deferred

Architect, Backend, Frontend, Security, QA, and DevOps agents; workflow execution; persistence; Codex worker; retries; and telemetry are deferred. Manager classifies only and does not execute the route. Provider-specific code stays in Infrastructure; no Responses API dependency is assumed, while domain contracts remain provider-neutral.
