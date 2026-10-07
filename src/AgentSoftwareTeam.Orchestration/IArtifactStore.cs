using AgentSoftwareTeam.Core.Domain;

namespace AgentSoftwareTeam.Orchestration;

public interface IArtifactStore
{
    ValueTask<ArtifactReference> SaveAsync(string kind, Stream content, string? mediaType = null, CancellationToken cancellationToken = default);
    ValueTask<Stream?> OpenReadAsync(ArtifactReference artifact, CancellationToken cancellationToken = default);
}
