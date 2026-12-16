using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using ShiftPlanner.Api.Middleware;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ShiftPlanner.Api.OpenApi;

/// <summary>
/// Declares the optional X-Api-Key header on every operation whose authorization policy accepts the
/// API-key scheme. Firewizz forwards only declared headers, so without this every external API-key
/// client would be blocked before reaching the API.
/// </summary>
public sealed class ApiKeyHeaderOperationFilter(IOptions<AuthorizationOptions> authorization) : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;
        if (metadata.OfType<IAllowAnonymous>().Any())
            return;

        var acceptsApiKey = metadata.OfType<IAuthorizeData>()
            .Select(a => a.Policy is null ? null : authorization.Value.GetPolicy(a.Policy))
            .Any(p => p?.AuthenticationSchemes.Contains(ApiKeyAuthenticationHandler.SchemeName) == true);
        if (!acceptsApiKey)
            return;

        operation.Parameters ??= [];
        operation.Parameters.Add(new OpenApiParameter
        {
            Name = "X-Api-Key",
            In = ParameterLocation.Header,
            Required = false,
            Schema = new OpenApiSchema { Type = "string", MaxLength = 256 },
        });
    }
}
