using AgentSoftwareTeam.Core.Domain;

namespace AgentSoftwareTeam.Core.Tests;

public sealed class TaskClassificationTests
{
    [Fact]
    public void ValidClassificationPassesValidation()
    {
        Assert.True(FullStackClassification().TryValidate(out var error));
        Assert.Null(error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void BlankSummaryFailsValidation(string summary)
    {
        Assert.False((FullStackClassification() with { Summary = summary }).TryValidate(out _));
    }

    [Fact]
    public void OversizedSummaryFailsValidation()
    {
        var classification = FullStackClassification() with { Summary = new string('x', TaskClassification.MaximumSummaryLength + 1) };

        Assert.False(classification.TryValidate(out _));
    }

    [Fact]
    public void FullStackRequiresBothBackendAndFrontend()
    {
        var classification = FullStackClassification() with { FrontendRequired = false };

        Assert.False(classification.TryValidate(out _));
    }

    [Fact]
    public void UnknownEnumValuesFailValidation()
    {
        var classification = FullStackClassification() with { Complexity = (TaskComplexity)999 };

        Assert.False(classification.TryValidate(out _));
    }

    internal static TaskClassification FullStackClassification() => new(
        TaskArea.FullStack,
        TaskComplexity.Medium,
        ArchitectureRequired: true,
        BackendRequired: true,
        FrontendRequired: true,
        SecuritySensitive: true,
        DevOpsRequired: false,
        Summary: "Add authenticated full-stack sign-in.");
}
