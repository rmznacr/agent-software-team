using System.Text.Json;
using AgentSoftwareTeam.Core.Domain;
using Microsoft.Agents.AI;

namespace AgentSoftwareTeam.Infrastructure;

public sealed class ProviderProbeService
{
    private const string ProbeMessage = "Return exactly this JSON object and nothing else: {\"status\":\"OK\",\"message\":\"provider connection successful\"}";
    private readonly AIAgent _agent;
    private readonly TimeSpan _timeout;

    public ProviderProbeService(EvrenProviderOptions options)
    {
        if (!options.TryValidate(out var error))
        {
            throw new ArgumentException(error, nameof(options));
        }

        _agent = ProviderProbeAgentFactory.Create(options);
        _timeout = options.RequestTimeout;
    }

    public async Task<ProviderProbeResult> RunAsync(CancellationToken cancellationToken = default)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(_timeout);

        try
        {
            var response = await _agent.RunAsync(ProbeMessage, cancellationToken: timeout.Token);
            return ProviderProbeResult.Parse(response.Text);
        }
        catch (JsonException)
        {
            throw new ProviderProbeException(FailureCategory.ModelOutputInvalid, "Provider returned an invalid probe response.");
        }
        catch (OperationCanceledException)
        {
            throw new ProviderProbeException(FailureCategory.Timeout, "Provider probe timed out or was cancelled.");
        }
        catch (ProviderProbeException)
        {
            throw;
        }
        catch (Exception)
        {
            throw new ProviderProbeException(FailureCategory.EnvironmentFailure, "Provider probe failed. Check the endpoint and local configuration.");
        }
    }
}

public sealed class ProviderProbeException(FailureCategory category, string safeMessage) : Exception(safeMessage)
{
    public FailureCategory Category { get; } = category;
}
