using System.Collections.Immutable;
using AgentSoftwareTeam.Core.Domain;

namespace AgentSoftwareTeam.Orchestration;

public sealed class DeterministicTaskRouter
{
    public TaskRoutePlan CreatePlan(TaskClassification classification)
    {
        ArgumentNullException.ThrowIfNull(classification);
        if (!classification.TryValidate(out var error))
        {
            throw new ArgumentException(error, nameof(classification));
        }

        var roles = ImmutableArray.CreateBuilder<AgentRole>(6);
        if (classification.ArchitectureRequired)
        {
            roles.Add(AgentRole.Architect);
        }

        if (classification.BackendRequired)
        {
            roles.Add(AgentRole.Backend);
        }

        if (classification.FrontendRequired)
        {
            roles.Add(AgentRole.Frontend);
        }

        if (classification.SecuritySensitive)
        {
            roles.Add(AgentRole.Security);
        }

        if (classification.BackendRequired || classification.FrontendRequired)
        {
            roles.Add(AgentRole.QA);
        }

        if (classification.DevOpsRequired)
        {
            roles.Add(AgentRole.DevOps);
        }

        return new TaskRoutePlan(roles.ToImmutable());
    }
}
