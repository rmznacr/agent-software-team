namespace AgentSoftwareTeam.Core.Domain;

public sealed record ContextBudget(
    int MaxInputTokens = 8_000,
    int MaxOutputTokens = 2_000,
    int ReservedOutputTokens = 1_000,
    int MaxToolOutputCharacters = 20_000,
    int MaxArtifactCharacters = 50_000,
    int MaxInputCharacters = 4_000);
