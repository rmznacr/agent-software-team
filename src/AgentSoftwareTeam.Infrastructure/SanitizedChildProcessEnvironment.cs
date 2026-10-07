namespace AgentSoftwareTeam.Infrastructure;

/// <summary>Explicit allowlist for future restricted workers. Never forwards the parent process environment wholesale.</summary>
public sealed record SanitizedChildProcessEnvironment(IReadOnlyDictionary<string, string> Variables);
