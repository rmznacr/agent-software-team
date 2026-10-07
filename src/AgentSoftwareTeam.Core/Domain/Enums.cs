namespace AgentSoftwareTeam.Core.Domain;

public enum AgentRole { Manager, Architect, Backend, Frontend, Security, QA, DevOps }

public enum WorkItemStatus
{
    Created, Planned, ReadyForDevelopment, InProgress, SecurityReview, QA,
    ReadyForReview, Done, Blocked, Failed, Cancelled
}

public enum FailureCategory
{
    BuildFailure, TestFailure, SecurityFailure, ContextFailure, ToolFailure,
    Timeout, ModelOutputInvalid, ContractViolation, EnvironmentFailure
}
