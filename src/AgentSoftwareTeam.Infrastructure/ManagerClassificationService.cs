using System.Text.Json;
using AgentSoftwareTeam.Core.Domain;
using Microsoft.Agents.AI;

namespace AgentSoftwareTeam.Infrastructure;

public sealed class ManagerClassificationService
{
    private readonly Func<string, CancellationToken, Task<TaskClassification>> _classify;
    private readonly ContextBudget _contextBudget;
    private readonly TimeSpan _timeout;

    public ManagerClassificationService(AIAgent agent, ContextBudget? contextBudget = null, TimeSpan? timeout = null)
        : this(CreateClassifier(agent), contextBudget, timeout)
    {
    }

    // Delegate injection keeps input-boundary tests independent of a live model.
    public ManagerClassificationService(
        Func<string, CancellationToken, Task<TaskClassification>> classify,
        ContextBudget? contextBudget = null,
        TimeSpan? timeout = null)
    {
        _classify = classify ?? throw new ArgumentNullException(nameof(classify));
        _contextBudget = contextBudget ?? new ContextBudget();
        _timeout = timeout ?? TimeSpan.FromSeconds(45);
        if (_contextBudget.MaxInputCharacters <= 0 || _timeout <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(contextBudget), "Input and timeout limits must be positive.");
        }
    }

    public async Task<TaskClassification> ClassifyAsync(string request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request))
        {
            throw new ManagerClassificationException(FailureCategory.ContractViolation, "Task request must not be blank.");
        }

        if (request.Length > _contextBudget.MaxInputCharacters)
        {
            throw new ManagerClassificationException(
                FailureCategory.ContextFailure,
                $"Task request exceeds the configured {_contextBudget.MaxInputCharacters}-character input limit.");
        }

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(_timeout);

        try
        {
            var classification = await _classify(request, timeout.Token);
            if (classification is null || !classification.TryValidate(out _))
            {
                throw new ManagerClassificationException(FailureCategory.ModelOutputInvalid, "Manager returned an invalid classification.");
            }

            return classification;
        }
        catch (JsonException)
        {
            throw new ManagerClassificationException(FailureCategory.ModelOutputInvalid, "Manager returned malformed structured output.");
        }
        catch (OperationCanceledException)
        {
            throw new ManagerClassificationException(FailureCategory.Timeout, "Manager classification timed out or was cancelled.");
        }
        catch (ManagerClassificationException)
        {
            throw;
        }
        catch (Exception)
        {
            throw new ManagerClassificationException(FailureCategory.EnvironmentFailure, "Manager classification failed. Check provider configuration and connectivity.");
        }
    }

    private static Func<string, CancellationToken, Task<TaskClassification>> CreateClassifier(AIAgent agent)
    {
        ArgumentNullException.ThrowIfNull(agent);
        return async (request, cancellationToken) =>
        {
            var response = await agent.RunAsync<TaskClassification>(request, cancellationToken: cancellationToken);
            return response.Result;
        };
    }
}

public sealed class ManagerClassificationException(FailureCategory category, string safeMessage) : Exception(safeMessage)
{
    public FailureCategory Category { get; } = category;
}
