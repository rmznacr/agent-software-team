namespace AgentSoftwareTeam.Core.Domain;

public sealed record AgentExecutionResult(
    AgentRole Agent,
    bool Succeeded,
    string? Summary = null,
    FailureCategory? FailureCategory = null,
    IReadOnlyList<ArtifactReference>? Artifacts = null);
