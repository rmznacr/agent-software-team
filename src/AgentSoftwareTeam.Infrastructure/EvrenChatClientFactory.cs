using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

namespace AgentSoftwareTeam.Infrastructure;

internal static class EvrenChatClientFactory
{
    public static IChatClient Create(EvrenProviderOptions options, string modelId)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentException.ThrowIfNullOrWhiteSpace(modelId);
        if (!options.TryValidate(out var error))
        {
            throw new ArgumentException(error, nameof(options));
        }

        var openAiClient = new OpenAIClient(
            new ApiKeyCredential(options.ApiKey!),
            new OpenAIClientOptions { Endpoint = new Uri(options.BaseUrl!) });
        return openAiClient.GetChatClient(modelId).AsIChatClient();
    }
}
