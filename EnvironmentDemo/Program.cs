var builder = WebApplication.CreateBuilder(args);

var configuredEnvironment =
    Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

Console.WriteLine($"ENVIRONMENT VARIABLE: {configuredEnvironment}");





var labels = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
{
    ["Development"] = "Dev",
    ["Test"] = "Test",
    ["UAT"] = "UAT",
    ["Production"] = "Prod"
};

if (configuredEnvironment is null ||
    !labels.TryGetValue(configuredEnvironment, out var label) ||
    !string.Equals(
        configuredEnvironment,
        builder.Environment.EnvironmentName,
        StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException(
        "The application environment is missing, invalid, or conflicting.");
}

var app = builder.Build();

app.MapGet("/", () => $"Welcome to {label}!");

app.Run();
