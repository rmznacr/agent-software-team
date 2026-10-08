using AgentSoftwareTeam.Core.Domain;
using Microsoft.Agents.AI;

namespace AgentSoftwareTeam.Infrastructure;

public static class ProviderProbeAgentFactory
{
    public const string AgentName = "ProviderProbeAgent";

    public static AIAgent Create(EvrenProviderOptions options, string? modelId = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (!options.TryValidate(out var error))
        {
            throw new ArgumentException(error, nameof(options));
        }

        var chatClient = EvrenChatClientFactory.Create(options, modelId ?? options.Model);

        return new ChatClientAgent(
            chatClient,
            name: AgentName,
            description: "Temporary provider connectivity probe.",
            instructions: "Return only the exact JSON object requested by the user. Do not use tools or add commentary.");
    }
}
