# Architecture decisions — M0

- **State is not context.** `WorkflowState` stores bounded operational metadata; prompts, full chat histories, and repository contents do not belong there.
- **Artifacts are not chat history.** Artifacts are referenced by typed `ArtifactReference` values and have a separate store contract.
- **Typed contracts.** Roles, statuses, failures, budgets, and execution results use explicit domain types.
- **Deterministic orchestration.** Routing belongs in orchestration contracts and future workflow code, rather than implicit shared conversation.
- **Bounded repair.** Future repair loops must have explicit limits and persisted counters (`RepairCount`).
- **Least privilege.** A future child process receives only an explicit sanitized environment allowlist; parent secrets are not inherited wholesale.
- **Human approval.** Dangerous operations pass through an approval contract before execution.
- **Keep M0 small.** No model framework dependency, model calls, persistence backend, or worker is needed to establish the compiling foundation.
