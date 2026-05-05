using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace HRReportServer.WebApi.Extensions.Environments;

public static class ServiceSwaggerGen
{
    private const string jwtDesc = "JWT Authorization header using the Bearer scheme. \r\n\r\n " +
                                   "Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\"";

    public static void AddServicesSwaggerGens(this IServiceCollection services)
    {
        services.AddSwaggerGen(swagger =>
        {
            // This is to generate the Default UI of Swagger Documentation  
            swagger.SwaggerDoc("v1", new OpenApiInfo
            {
                Version = "HRReportServer v1",
                Title = "HRReportServer",
                Description = "Human Resource Information System Report"
            });

            // To Enable authorization using Swagger (JWT)
            AddSecurityDefinitions(swagger, "Bearer", "Authorization");
            AddSecurityRequirements(swagger, "Bearer");
        });
    }

    public static void AddSecurityDefinitions(SwaggerGenOptions swagger, string scheme, string name)
    {
        swagger.AddSecurityDefinition(scheme, new OpenApiSecurityScheme()
        {
            Name = name,
            Type = SecuritySchemeType.ApiKey,
            Scheme = scheme,
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = jwtDesc
        });
    }

    public static void AddSecurityRequirements(SwaggerGenOptions swagger, string id)
    {
        swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = id
                    }
                },
                new string[] {}
            }
        });
    }
}