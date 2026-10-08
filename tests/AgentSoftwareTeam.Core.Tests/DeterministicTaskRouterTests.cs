using AgentSoftwareTeam.Core.Domain;
using AgentSoftwareTeam.Orchestration;

namespace AgentSoftwareTeam.Core.Tests;

public sealed class DeterministicTaskRouterTests
{
    private readonly DeterministicTaskRouter _router = new();

    [Fact]
    public void FrontendOnlyRoutesToFrontendThenQa()
    {
        var plan = _router.CreatePlan(Classification(TaskArea.Frontend, frontend: true));

        Assert.Equal(new[] { AgentRole.Frontend, AgentRole.QA }, plan.RequiredRoles);
    }

    [Fact]
    public void BackendOnlyRoutesToBackendThenQa()
    {
        var plan = _router.CreatePlan(Classification(TaskArea.Backend, backend: true));

        Assert.Equal(new[] { AgentRole.Backend, AgentRole.QA }, plan.RequiredRoles);
    }

    [Fact]
    public void FullStackSecurityRouteHasStableOrder()
    {
        var classification = TaskClassificationTests.FullStackClassification();
        var plan = _router.CreatePlan(classification);

        Assert.Equal(
            new[] { AgentRole.Architect, AgentRole.Backend, AgentRole.Frontend, AgentRole.Security, AgentRole.QA },
            plan.RequiredRoles);
    }

    [Fact]
    public void ArchitectureRequiredRouteStartsWithArchitect()
    {
        var plan = _router.CreatePlan(Classification(TaskArea.Architecture, architecture: true));

        Assert.Equal(AgentRole.Architect, plan.RequiredRoles[0]);
    }

    [Fact]
    public void DevOpsOnlyDoesNotAddImplementationRolesOrQa()
    {
        var plan = _router.CreatePlan(Classification(TaskArea.DevOps, devOps: true));

        Assert.Equal(new[] { AgentRole.DevOps }, plan.RequiredRoles);
        Assert.DoesNotContain(AgentRole.Backend, plan.RequiredRoles);
        Assert.DoesNotContain(AgentRole.Frontend, plan.RequiredRoles);
        Assert.DoesNotContain(AgentRole.QA, plan.RequiredRoles);
    }

    [Fact]
    public void PlanContainsNoDuplicatesOrManagerRole()
    {
        var plan = _router.CreatePlan(TaskClassificationTests.FullStackClassification());

        Assert.Equal(plan.RequiredRoles.Length, plan.RequiredRoles.Distinct().Count());
        Assert.DoesNotContain(AgentRole.Manager, plan.RequiredRoles);
    }

    private static TaskClassification Classification(
        TaskArea area,
        bool architecture = false,
        bool backend = false,
        bool frontend = false,
        bool security = false,
        bool devOps = false) => new(
            area,
            TaskComplexity.Low,
            architecture,
            backend,
            frontend,
            security,
            devOps,
            "Small bounded task summary.");
}
