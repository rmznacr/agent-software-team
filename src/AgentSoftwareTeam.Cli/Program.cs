using AgentSoftwareTeam.Infrastructure;

var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";
var modelOptions = new ModelProviderOptions();
if (!modelOptions.IsValid(out var configurationError))
{
    Console.Error.WriteLine($"Configuration invalid: {configurationError}");
    return 1;
}

Console.WriteLine("Agent Software Team");
Console.WriteLine($"Environment: {environment}");
Console.WriteLine("Agents configured: 7");
Console.WriteLine("LLM calls: disabled in Milestone 0");
Console.WriteLine("Status: foundation ready");
return 0;
