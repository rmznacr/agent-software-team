namespace AgentSoftwareTeam.Core.Domain;

public sealed record ArtifactReference(string Id, string Kind, string Location, string? MediaType = null);
