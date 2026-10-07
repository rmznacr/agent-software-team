using AgentSoftwareTeam.Core.Domain;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

namespace AgentSoftwareTeam.Infrastructure;

public static class ProviderProbeAgentFactory
{
    public const string AgentName = "ProviderProbeAgent";

    public static AIAgent Create(EvrenProviderOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (!options.TryValidate(out var error))
        {
            throw new ArgumentException(error, nameof(options));
        }

        var openAiClient = new OpenAIClient(
            new ApiKeyCredential(options.ApiKey!),
            new OpenAIClientOptions { Endpoint = new Uri(options.BaseUrl!) });
        var chatClient = openAiClient.GetChatClient(options.Model).AsIChatClient();

        return new ChatClientAgent(
            chatClient,
            name: AgentName,
            description: "Temporary provider connectivity probe.",
            instructions: "Return only the exact JSON object requested by the user. Do not use tools or add commentary.");
    }
}
