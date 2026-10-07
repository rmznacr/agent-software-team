namespace AgentSoftwareTeam.Core.Domain;

/// <summary>Operational workflow metadata only. Prompts, conversation history, and repository contents belong elsewhere.</summary>
public sealed record WorkflowState(
    RunId RunId,
    TaskId TaskId,
    WorkItemStatus CurrentStatus,
    int RepairCount = 0,
    AgentRole? CurrentAgent = null,
    IReadOnlyList<string>? ChangedFiles = null,
    FailureCategory? LastFailureCategory = null);
