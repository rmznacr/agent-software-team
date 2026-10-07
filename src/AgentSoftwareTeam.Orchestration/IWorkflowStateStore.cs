using AgentSoftwareTeam.Core.Domain;

namespace AgentSoftwareTeam.Orchestration;

public interface IWorkflowStateStore
{
    ValueTask<WorkflowState?> GetAsync(RunId runId, CancellationToken cancellationToken = default);
    ValueTask SaveAsync(WorkflowState state, CancellationToken cancellationToken = default);
}
