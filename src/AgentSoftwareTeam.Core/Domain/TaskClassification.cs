using System.Text.Json.Serialization;

namespace AgentSoftwareTeam.Core.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<TaskArea>))]
public enum TaskArea
{
    Backend,
    Frontend,
    FullStack,
    Architecture,
    Security,
    DevOps,
    General
}

[JsonConverter(typeof(JsonStringEnumConverter<TaskComplexity>))]
public enum TaskComplexity
{
    Low,
    Medium,
    High
}

public sealed record TaskClassification(
    TaskArea PrimaryArea,
    TaskComplexity Complexity,
    bool ArchitectureRequired,
    bool BackendRequired,
    bool FrontendRequired,
    bool SecuritySensitive,
    bool DevOpsRequired,
    string Summary)
{
    public const int MaximumSummaryLength = 200;

    public bool TryValidate(out string? error)
    {
        if (!Enum.IsDefined(PrimaryArea) || !Enum.IsDefined(Complexity))
        {
            error = "Classification contains an unknown enum value.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(Summary) || Summary.Length > MaximumSummaryLength)
        {
            error = $"Summary must contain 1 to {MaximumSummaryLength} characters.";
            return false;
        }

        if (PrimaryArea == TaskArea.FullStack && (!BackendRequired || !FrontendRequired))
        {
            error = "FullStack classification requires both backend and frontend work.";
            return false;
        }

        error = null;
        return true;
    }
}

public sealed record TaskRoutePlan(System.Collections.Immutable.ImmutableArray<AgentRole> RequiredRoles);
