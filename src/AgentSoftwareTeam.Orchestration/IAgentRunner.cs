using AgentSoftwareTeam.Core.Domain;

namespace AgentSoftwareTeam.Orchestration;

public interface IAgentRunner
{
    ValueTask<AgentExecutionResult> RunAsync(AgentRole role, string task, ContextBudget budget, CancellationToken cancellationToken = default);
}
