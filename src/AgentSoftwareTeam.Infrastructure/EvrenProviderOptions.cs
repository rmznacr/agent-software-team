namespace AgentSoftwareTeam.Infrastructure;

public sealed class EvrenProviderOptions
{
    public string? BaseUrl { get; init; }
    public string? ApiKey { get; init; }
    public string Model { get; init; } = "qwen/qwen3.8-flash-next";
    public TimeSpan RequestTimeout { get; init; } = TimeSpan.FromSeconds(45);

    public bool TryValidate(out string? error)
    {
        if (string.IsNullOrWhiteSpace(BaseUrl) || string.IsNullOrWhiteSpace(ApiKey) || string.IsNullOrWhiteSpace(Model))
        {
            error = "Evren configuration incomplete. Required: BaseUrl, ApiKey, Model.";
            return false;
        }

        if (!Uri.TryCreate(BaseUrl, UriKind.Absolute, out var endpoint) ||
            (endpoint.Scheme != Uri.UriSchemeHttps && endpoint.Scheme != Uri.UriSchemeHttp))
        {
            error = "Evren configuration invalid. BaseUrl must be an absolute HTTP or HTTPS URL.";
            return false;
        }

        if (RequestTimeout <= TimeSpan.Zero)
        {
            error = "Evren configuration invalid. RequestTimeout must be positive.";
            return false;
        }

        error = null;
        return true;
    }
}
