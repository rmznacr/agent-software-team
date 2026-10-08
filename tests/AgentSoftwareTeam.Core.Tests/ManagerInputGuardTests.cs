using AgentSoftwareTeam.Core.Domain;
using AgentSoftwareTeam.Infrastructure;

namespace AgentSoftwareTeam.Core.Tests;

public sealed class ManagerInputGuardTests
{
    [Fact]
    public async Task OversizedInputIsRejectedBeforeClassifierInvocation()
    {
        var classifierInvoked = false;
        var service = new ManagerClassificationService(
            (_, _) =>
            {
                classifierInvoked = true;
                return Task.FromResult(TaskClassificationTests.FullStackClassification());
            },
            new ContextBudget(MaxInputCharacters: 5));

        var exception = await Assert.ThrowsAsync<ManagerClassificationException>(
            () => service.ClassifyAsync("123456"));

        Assert.Equal(FailureCategory.ContextFailure, exception.Category);
        Assert.False(classifierInvoked);
    }
}
