using AgentSoftwareTeam.Core.Domain;

namespace AgentSoftwareTeam.Core.Tests;

public sealed class DomainContractTests
{
    [Fact]
    public void ContextBudgetHasConservativeDefaults()
    {
        var budget = new ContextBudget();

        Assert.Equal(8_000, budget.MaxInputTokens);
        Assert.Equal(2_000, budget.MaxOutputTokens);
        Assert.Equal(1_000, budget.ReservedOutputTokens);
        Assert.True(budget.MaxToolOutputCharacters > 0);
        Assert.True(budget.MaxArtifactCharacters > 0);
    }

    [Fact]
    public void WorkflowStateContainsOperationalMetadata()
    {
        var state = new WorkflowState(RunId.New(), TaskId.New(), WorkItemStatus.Created);

        Assert.Equal(WorkItemStatus.Created, state.CurrentStatus);
        Assert.Equal(0, state.RepairCount);
        Assert.Null(state.CurrentAgent);
        Assert.Null(state.LastFailureCategory);
    }
}
