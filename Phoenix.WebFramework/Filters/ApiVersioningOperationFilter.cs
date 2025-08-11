using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

public class ApiVersioningOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        operation.Description ??= "";
        operation.Description +=
            "<br><b>Supported API Version Methods:</b><br>" +
            "1. URL Segment: /api/v{version}/resource<br>" +
            "2. Query String: ?api-version={version}<br>" +
            "3. Header: Api-Version: {version}<br>";

        // QueryString param
        operation.Parameters.Add(new OpenApiParameter
        {
            Name = "api-version",
            In = ParameterLocation.Query,
            Required = false,
            Schema = new OpenApiSchema { Type = "string" },
            Description = "API Version (e.g., 1 or 2)"
        });

        // Header param
        operation.Parameters.Add(new OpenApiParameter
        {
            Name = "Api-Version",
            In = ParameterLocation.Header,
            Required = false,
            Schema = new OpenApiSchema { Type = "string" },
            Description = "API Version (e.g., 1 or 2)"
        });
    }
}
