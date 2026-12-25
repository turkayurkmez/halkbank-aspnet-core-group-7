using System;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace ECommerce.Api.OpenApi;

  //OpenApi dokümanına Bearer scheme bilgisini eklemek için bu sınıfı kullanacağız.
public class BearerSecuritySchemeTransformer(IAuthenticationSchemeProvider schemes) : IOpenApiDocumentTransformer
{
  
    public async Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        if (!(await schemes.GetAllSchemesAsync()).Any(s=>s.Name == JwtBearerDefaults.AuthenticationScheme))
        {
            return;
        }
        
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
        {
            [JwtBearerDefaults.AuthenticationScheme] = new OpenApiSecurityScheme
            {
               BearerFormat ="JWT",
               Scheme = "bearer",
               Type = SecuritySchemeType.Http      
            }
        };
        
      
       
    }
}

//[Authorize] içeren metotları dokümana işleyen nesne:
public class AuthorizeOperationTransformer : IOpenApiOperationTransformer
{
    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        var metadata = context.Description.ActionDescriptor.EndpointMetadata;
        var requiresAuth = metadata.OfType<IAuthorizeData>().Any() &&  !metadata.OfType<IAllowAnonymous>().Any();
        if (!requiresAuth || context.Document is null)
        {
            return Task.CompletedTask;
        }  

        operation.Security ??= [];
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer",context.Document)] = []
        });
        return Task.CompletedTask;
    }


}