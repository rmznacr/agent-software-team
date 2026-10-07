using System.Text.Json;

namespace AgentSoftwareTeam.Core.Domain;

public sealed record ProviderProbeResult(string Status, string Message)
{
    public const string ExpectedStatus = "OK";
    public const string ExpectedMessage = "provider connection successful";

    public static ProviderProbeResult Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object || root.EnumerateObject().Count() != 2 ||
            !root.TryGetProperty("status", out var status) || status.ValueKind != JsonValueKind.String ||
            !root.TryGetProperty("message", out var message) || message.ValueKind != JsonValueKind.String)
        {
            throw new JsonException("Probe response must contain only string status and message fields.");
        }

        var result = new ProviderProbeResult(status.GetString()!, message.GetString()!);
        if (result.Status != ExpectedStatus || result.Message != ExpectedMessage)
        {
            throw new JsonException("Probe response did not match the expected success result.");
        }

        return result;
    }
}
