# Agent Software Team

A .NET foundation for a production-oriented AI software development team using Microsoft Agent Framework in a later milestone and a restricted Codex execution worker later still.

**Current milestone: 0 — foundation only.** No model calls or agent implementations are present.

## Structure

- `src/AgentSoftwareTeam.Core` — domain identifiers, roles, workflow metadata, budgets, and artifact/result references.
- `src/AgentSoftwareTeam.Orchestration` — contracts for workflow state, artifacts, agent execution, and approvals.
- `src/AgentSoftwareTeam.Infrastructure` — future provider configuration and sanitized child-process environment concept.
- `src/AgentSoftwareTeam.Cli` — startup/configuration smoke path.
- `tests/AgentSoftwareTeam.Core.Tests` — core unit tests.

## Principles

Keep agent context bounded; separate persistent workflow state, artifacts, and conversation context; use typed contracts and deterministic routing; bound repair attempts; apply least privilege and human approval for dangerous actions; assign repository ownership for concurrent changes; and prefer test results over agent opinion. Secrets belong in .NET User Secrets or environment variables and must not be forwarded to child processes.

## Build and run

```powershell
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AgentSoftwareTeam.Cli
```

## Deferred

Agent implementations, workflow execution, persistence adapters, artifact storage, Microsoft Agent Framework package integration, Evren/OpenAI-compatible model clients, Codex worker execution, real approvals, observability, and deployment infrastructure are intentionally deferred.
