# Architecture decisions

## M0

- **State is not context.** `WorkflowState` contains operational metadata only; prompts, chat histories, and repository contents are separate.
- **Artifacts are not chat history.** Artifacts are referenced separately through `ArtifactReference` and `IArtifactStore`.
- **Typed contracts and deterministic routing.** Domain types define roles, statuses, failures, budgets, and results; future orchestration will route explicitly.
- **Bounded repair.** Future repair loops must have explicit limits persisted in operational state.
- **Least privilege and approval.** Child processes must use a sanitized allowlist; dangerous actions require human approval.

## M1

- **Chat Completions first.** Evren is integrated through the OpenAI-compatible Chat Completions client path for broad provider compatibility. A future Responses API adapter can be added in Infrastructure without changing domain contracts.
- **Provider isolation.** Endpoint, credential, OpenAI client, and AIAgent construction remain in Infrastructure.
- **Explicit network opt-in.** Only `probe-provider` contacts Evren. Default CLI execution makes no model calls.
- **Secret handling.** The API key comes from User Secrets or environment variables and is never printed. No child process is launched or given the key.
- **Minimal probe context.** One short system instruction and one fixed user request are sent; there are no tools, memory providers, project files, or reused conversation sessions.
- **Fail closed on output.** The response must parse as exactly the expected two-field JSON object; invalid output maps to `MODEL_OUTPUT_INVALID`.
