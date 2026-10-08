using AgentSoftwareTeam.Core.Domain;
using Microsoft.Agents.AI;

namespace AgentSoftwareTeam.Infrastructure;

public static class ManagerAgentFactory
{
    public const string AgentName = "ManagerAgent";
    public const string DefaultModel = "qwen/qwen3.8-flash-next";

    private const string Instructions = "Classify the supplied software-development request. Return only the requested structured classification. Do not plan workflow steps, choose agents, ask questions, use tools, or provide hidden reasoning. Keep Summary to one short sentence of at most 200 characters.";

    public static AIAgent Create(EvrenProviderOptions options, string? modelId = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (!options.TryValidate(out var error))
        {
            throw new ArgumentException(error, nameof(options));
        }

        var chatClient = EvrenChatClientFactory.Create(options, modelId ?? DefaultModel);

        return new ChatClientAgent(chatClient, name: AgentName, instructions: Instructions);
    }
}
