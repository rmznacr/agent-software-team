namespace AgentSoftwareTeam.Infrastructure;

/// <summary>Configuration shape only; M0 does not create model clients or read secrets.</summary>
public sealed class ModelProviderOptions
{
    public string BaseUrl { get; init; } = string.Empty;
    public string ModelId { get; init; } = string.Empty;
    public string ApiKeySource { get; init; } = "Environment";
    public string ApiKeyName { get; init; } = "EVREN_API_KEY";
    public TimeSpan RequestTimeout { get; init; } = TimeSpan.FromSeconds(60);
    public int InputContextBudget { get; init; } = 8_000;
    public int OutputTokenBudget { get; init; } = 2_000;
    public int? ReasoningTokenBudget { get; init; }

    public bool IsValid(out string? error)
    {
        if (RequestTimeout <= TimeSpan.Zero) { error = "RequestTimeout must be positive."; return false; }
        if (InputContextBudget <= 0 || OutputTokenBudget <= 0 || ReasoningTokenBudget is < 0)
        { error = "Token budgets must be positive (reasoning budget may be zero)."; return false; }
        error = null;
        return true;
    }
}
