using AgentSoftwareTeam.Core.Domain;
using AgentSoftwareTeam.Infrastructure;
using Microsoft.Extensions.Configuration;

if (args.Length == 0)
{
    PrintStartupSummary();
    return 0;
}

if (args.Length != 1 || !string.Equals(args[0], "probe-provider", StringComparison.OrdinalIgnoreCase))
{
    Console.Error.WriteLine("Usage: AgentSoftwareTeam.Cli [probe-provider]");
    return 2;
}

var configuration = new ConfigurationBuilder()
    .AddUserSecrets<Program>(optional: true)
    .AddEnvironmentVariables()
    .Build();

var options = new EvrenProviderOptions
{
    BaseUrl = configuration["Evren:BaseUrl"],
    ApiKey = configuration["Evren:ApiKey"] ?? configuration["EVREN_API_KEY"],
    Model = configuration["Evren:Model"] ?? "qwen/qwen3.8-flash-next"
};

if (!options.TryValidate(out var configurationError))
{
    Console.Error.WriteLine(configurationError);
    return 2;
}

try
{
    var result = await new ProviderProbeService(options).RunAsync();
    Console.WriteLine($"Provider probe: {result.Status}");
    Console.WriteLine(result.Message);
    return 0;
}
catch (ProviderProbeException exception)
{
    Console.Error.WriteLine($"Provider probe failed: {FormatFailureCategory(exception.Category)}");
    Console.Error.WriteLine(exception.Message);
    return 1;
}
catch (Exception)
{
    Console.Error.WriteLine("Provider probe failed: ENVIRONMENT_FAILURE");
    Console.Error.WriteLine("Provider probe could not be initialized. Check local configuration.");
    return 1;
}

static void PrintStartupSummary()
{
    var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";
    Console.WriteLine("Agent Software Team");
    Console.WriteLine($"Environment: {environment}");
    Console.WriteLine("Agents configured: 1 temporary provider probe");
    Console.WriteLine("LLM calls: disabled unless probe-provider is explicitly requested");
    Console.WriteLine("Status: M1 provider foundation ready");
}

static string FormatFailureCategory(FailureCategory category) => category switch
{
    FailureCategory.Timeout => "TIMEOUT",
    FailureCategory.ModelOutputInvalid => "MODEL_OUTPUT_INVALID",
    FailureCategory.EnvironmentFailure => "ENVIRONMENT_FAILURE",
    _ => "ENVIRONMENT_FAILURE"
};
