using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ShiftPlanner.Api.OpenApi;

/// <summary>
/// Copies validation limits declared on positional record parameters
/// (<c>record X([MaxLength(200)] string Name)</c>) into the OpenAPI schema. MVC validates those
/// parameter attributes, but Swashbuckle only reads property attributes, so without this filter
/// the published spec claims every string and number is unbounded. The spec is the Firewizz
/// request policy (deploy/firewizz/openapi.json), which requires explicit bounds.
/// Only length, range and required are carried over: they map 1:1 to JSON Schema. Format-like
/// attributes ([EmailAddress], [RegularExpression]) stay backend-only on purpose.
/// </summary>
public sealed class RecordParameterValidationSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (schema.Properties.Count == 0)
            return;
        var constructor = context.Type.GetConstructors()
            .OrderByDescending(c => c.GetParameters().Length)
            .FirstOrDefault();
        if (constructor is null)
            return;

        foreach (var parameter in constructor.GetParameters())
        {
            var name = schema.Properties.Keys
                .FirstOrDefault(key => string.Equals(key, parameter.Name, StringComparison.OrdinalIgnoreCase));
            if (name is null || schema.Properties[name].Reference is not null)
                continue;
            var property = schema.Properties[name];

            foreach (var attribute in parameter.GetCustomAttributes<ValidationAttribute>())
            {
                switch (attribute)
                {
                    case MaxLengthAttribute max when property.Type == "array":
                        property.MaxItems = max.Length;
                        break;
                    case MaxLengthAttribute max:
                        property.MaxLength = max.Length;
                        break;
                    case MinLengthAttribute min when property.Type == "array":
                        property.MinItems = min.Length;
                        break;
                    case MinLengthAttribute min:
                        property.MinLength = min.Length;
                        break;
                    case StringLengthAttribute length:
                        property.MaxLength = length.MaximumLength;
                        if (length.MinimumLength > 0)
                            property.MinLength = length.MinimumLength;
                        break;
                    case RangeAttribute range:
                        property.Minimum = Convert.ToDecimal(range.Minimum, CultureInfo.InvariantCulture);
                        property.Maximum = Convert.ToDecimal(range.Maximum, CultureInfo.InvariantCulture);
                        break;
                    case RequiredAttribute:
                        schema.Required.Add(name);
                        property.Nullable = false;
                        break;
                }
            }
        }
    }
}
