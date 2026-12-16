using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Extensions;
using Swashbuckle.AspNetCore.Swagger;
using Xunit;

namespace ShiftPlanner.IntegrationTests;

// deploy/firewizz/openapi.json is the Firewizz request policy: Firewizz blocks every /api request
// that doesn't match it. It's generated from the code, never hand-edited, and this test fails
// whenever an endpoint or request DTO changes without regenerating it — otherwise the next
// deploy would start blocking the changed endpoint. Regenerate with:
//   UPDATE_FIREWIZZ_POLICY=1 dotnet test src/ShiftPlanner.IntegrationTests --filter FirewizzPolicy
// Needs no database: generating the spec never touches Postgres, so this class deliberately
// doesn't use the shared Testcontainers fixture.
public sealed class FirewizzPolicyTests
{
    private sealed class SpecOnlyFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("ConnectionStrings:Default", "Host=127.0.0.1;Port=1;Database=unused;Username=unused;Password=unused;Timeout=1");
            builder.UseSetting("Jwt:SigningKey", "spec-only-signing-key-at-least-32-bytes-long");
            builder.UseSetting("Jwt:Issuer", "ShiftPlanner");
            builder.UseSetting("Jwt:Audience", "ShiftPlanner");
        }
    }

    [Fact]
    public void CommittedFirewizzPolicyMatchesTheGeneratedSpec()
    {
        using var factory = new SpecOnlyFactory();
        var document = factory.Services.GetRequiredService<ISwaggerProvider>().GetSwagger("v1");
        var generated = document.SerializeAsJson(OpenApiSpecVersion.OpenApi3_0).ReplaceLineEndings("\n") + "\n";

        var path = Path.Combine(RepoRoot(), "deploy", "firewizz", "openapi.json");
        if (Environment.GetEnvironmentVariable("UPDATE_FIREWIZZ_POLICY") == "1")
            File.WriteAllText(path, generated);

        Assert.True(File.Exists(path), $"Missing {path}; regenerate it (see this test's header comment).");
        Assert.True(
            File.ReadAllText(path).ReplaceLineEndings("\n") == generated,
            "deploy/firewizz/openapi.json is out of date with the API. Regenerate it with " +
            "UPDATE_FIREWIZZ_POLICY=1 dotnet test src/ShiftPlanner.IntegrationTests --filter FirewizzPolicy " +
            "and commit the result; Firewizz would otherwise block the changed endpoints.");
    }

    // Starts from this source file (compile-time path), so it also works when build output lives
    // outside the repo (e.g. dotnet build --artifacts-path).
    private static string RepoRoot([CallerFilePath] string sourceFile = "")
    {
        var directory = new DirectoryInfo(Path.GetDirectoryName(sourceFile) ?? AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "ShiftPlanner.sln")))
            directory = directory.Parent;
        return directory?.FullName ?? throw new InvalidOperationException("ShiftPlanner.sln not found above the test output directory.");
    }
}
