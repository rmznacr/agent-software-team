using AgentSoftwareTeam.Infrastructure;

namespace AgentSoftwareTeam.Core.Tests;

public sealed class EvrenProviderOptionsTests
{
    [Fact]
    public void ValidConfigurationPassesAndUsesProbeModelByDefault()
    {
        var options = new EvrenProviderOptions { BaseUrl = "https://endpoint.invalid/v1", ApiKey = "placeholder" };

        Assert.True(options.TryValidate(out var error));
        Assert.Null(error);
        Assert.Equal("qwen/qwen3.8-flash-next", options.Model);
    }

    [Theory]
    [InlineData(null, "placeholder", "model")]
    [InlineData("https://endpoint.invalid/v1", null, "model")]
    [InlineData("https://endpoint.invalid/v1", "placeholder", null)]
    [InlineData("https://endpoint.invalid/v1", "placeholder", " ")]
    public void MissingRequiredConfigurationFailsValidation(string? baseUrl, string? apiKey, string? model)
    {
        var options = new EvrenProviderOptions { BaseUrl = baseUrl, ApiKey = apiKey, Model = model! };

        Assert.False(options.TryValidate(out var error));
        Assert.Equal("Evren configuration incomplete. Required: BaseUrl, ApiKey, Model.", error);
    }

    [Fact]
    public void InvalidBaseUrlFailsValidation()
    {
        var options = new EvrenProviderOptions { BaseUrl = "not a url", ApiKey = "placeholder" };

        Assert.False(options.TryValidate(out var error));
        Assert.Contains("BaseUrl", error ?? string.Empty);
    }
}
