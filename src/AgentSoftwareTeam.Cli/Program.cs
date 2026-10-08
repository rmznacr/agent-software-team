using AgentSoftwareTeam.Core.Domain;
using AgentSoftwareTeam.Infrastructure;
using AgentSoftwareTeam.Orchestration;
using Microsoft.Extensions.Configuration;

if (args.Length == 0)
{
    PrintStartupSummary();
    return 0;
}

if (args[0].Equals("probe-provider", StringComparison.OrdinalIgnoreCase) && args.Length == 1)
{
    return await RunProviderProbeAsync();
}

if (args[0].Equals("classify-task", StringComparison.OrdinalIgnoreCase) && args.Length >= 2)
{
    var request = string.Join(' ', args.Skip(1));
    return await RunClassificationAsync(request);
}

Console.Error.WriteLine("Usage: AgentSoftwareTeam.Cli [probe-provider | classify-task \"<software request>\"]");
return 2;

static async Task<int> RunProviderProbeAsync()
{
    var configuration = LoadConfiguration();
    var options = LoadEvrenOptions(configuration);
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
}

static async Task<int> RunClassificationAsync(string request)
{
    var configuration = LoadConfiguration();
    var options = LoadEvrenOptions(configuration);
    if (!options.TryValidate(out var configurationError))
    {
        Console.Error.WriteLine(configurationError);
        return 2;
    }

    var managerModel = configuration["AgentModels:Manager"] ?? ManagerAgentFactory.DefaultModel;
    try
    {
        var manager = ManagerAgentFactory.Create(options, managerModel);
        var classificationService = new ManagerClassificationService(manager, timeout: options.RequestTimeout);
        var classification = await classificationService.ClassifyAsync(request);
        var route = new DeterministicTaskRouter().CreatePlan(classification);

        Console.WriteLine("Task classification:");
        Console.WriteLine($"Area: {classification.PrimaryArea}");
        Console.WriteLine($"Complexity: {classification.Complexity}");
        Console.WriteLine($"Architecture: {YesNo(classification.ArchitectureRequired)}");
        Console.WriteLine($"Backend: {YesNo(classification.BackendRequired)}");
        Console.WriteLine($"Frontend: {YesNo(classification.FrontendRequired)}");
        Console.WriteLine($"Security: {YesNo(classification.SecuritySensitive)}");
        Console.WriteLine($"DevOps: {YesNo(classification.DevOpsRequired)}");
        Console.WriteLine($"Summary: {classification.Summary}");
        Console.WriteLine();
        Console.WriteLine("Route:");
        Console.WriteLine(route.RequiredRoles.IsEmpty ? "(no downstream roles)" : string.Join(" -> ", route.RequiredRoles));
        return 0;
    }
    catch (ManagerClassificationException exception)
    {
        Console.Error.WriteLine($"Task classification failed: {FormatFailureCategory(exception.Category)}");
        Console.Error.WriteLine(exception.Message);
        return 1;
    }
    catch (Exception)
    {
        Console.Error.WriteLine("Task classification failed: ENVIRONMENT_FAILURE");
        Console.Error.WriteLine("Manager could not be initialized. Check local configuration.");
        return 1;
    }
}

static IConfigurationRoot LoadConfiguration() => new ConfigurationBuilder()
    .AddUserSecrets<Program>(optional: true)
    .AddEnvironmentVariables()
    .Build();

static EvrenProviderOptions LoadEvrenOptions(IConfiguration configuration) => new()
{
    BaseUrl = configuration["Evren:BaseUrl"],
    ApiKey = configuration["Evren:ApiKey"] ?? configuration["EVREN_API_KEY"],
    Model = configuration["Evren:Model"] ?? "qwen/qwen3.8-flash-next"
};

static string YesNo(bool value) => value ? "yes" : "no";

static string FormatFailureCategory(FailureCategory category) => category switch
{
    FailureCategory.Timeout => "TIMEOUT",
    FailureCategory.ModelOutputInvalid => "MODEL_OUTPUT_INVALID",
    FailureCategory.ContextFailure => "CONTEXT_FAILURE",
    FailureCategory.ContractViolation => "CONTRACT_VIOLATION",
    FailureCategory.EnvironmentFailure => "ENVIRONMENT_FAILURE",
    _ => "ENVIRONMENT_FAILURE"
};

static void PrintStartupSummary()
{
    var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";
    Console.WriteLine("Agent Software Team");
    Console.WriteLine($"Environment: {environment}");
    Console.WriteLine("Agents configured: 1 temporary provider probe + Manager classifier");
    Console.WriteLine("LLM calls: disabled unless an explicit provider command is requested");
    Console.WriteLine("Status: M2 deterministic classification foundation ready");
}
