namespace AgentSoftwareTeam.Orchestration;

public interface IApprovalGate
{
    ValueTask<bool> RequestApprovalAsync(string action, CancellationToken cancellationToken = default);
}
