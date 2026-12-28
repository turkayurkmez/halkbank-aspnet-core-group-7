using System.Diagnostics;
using System.Text;
using System.Text.Json.Serialization;
using ECommerce.Api;
using ECommerce.Api.Authorization;
using ECommerce.Api.Middlewares;
using ECommerce.Api.OpenApi;
using ECommerce.Api.Options;
using ECommerce.Application.Auth;
using ECommerce.Application.Behaviors;
using ECommerce.Application.Features.Products.Commands.CreateProductCommand;
using ECommerce.Application.Mappings;
using ECommerce.Application.Notifications;
using ECommerce.Application.Services;
using ECommerce.Application.Validators;
using ECommerce.Domain.Contracts;
using ECommerce.Infrastructure.Data;
using ECommerce.Infrastructure.Repositories;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Context;



Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateBootstrapLogger();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context,services,configuration)=> 
configuration.ReadFrom.Configuration(context.Configuration)
             .ReadFrom.Services(services)
             .Enrich.FromLogContext()
            );

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
    options.AddOperationTransformer<AuthorizeOperationTransformer>();
});
//builder nesnesinin amacı, request, response vs gibi bileşenleri konfigüre edip bir httpcontext nesnesi oluşturmak.

builder.Services.AddControllers()
                .AddJsonOptions(options => options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);


//REST API: 
//REpresentational (Temsili)  State Transfer
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = JwtService.Issuer,
                        ValidateAudience = true,
                        ValidAudience = JwtService.Audience,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtService.SigningKey)),
                        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                        NameClaimType = "name",
                        RoleClaimType = "role"
                    };

                });

builder.Services.AddAuthorization(option =>
{
    //örnek:
     option.AddPolicy("Editor", builder =>
     {
         builder.RequireAuthenticatedUser().RequireRole("Admin").RequireRole("Editor");
     } );

     option.AddPolicy("MinAge18", builder =>
     {
         builder.RequireAuthenticatedUser()
                .RequireClaim("birthdate")
                .AddRequirements(new MiniumumAgeRequirement(18));
     });
});

builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddSingleton<InMemoryUserService>();
builder.Services.AddSingleton<IAuthorizationHandler, MinimumAgeHandler>();


//IoC: Injection Container: Instance'i alınan nesneleri saklayan bir dictionary türü.




builder.Services.AddScoped<DemoScopedService>();

//git appsettings dosyasından ShopSettings section'unu oku ve ShopSettingsOption instance'ına dönüştür.
builder.Services.Configure<ShopSettingsOption>(builder.Configuration.GetSection(ShopSettingsOption.ShopSettings));

builder.Services.AddSingleton<INotificationChannel, EmailChannel>();
builder.Services.AddSingleton<INotificationChannel, SMSChannel>();
builder.Services.AddSingleton<INotificationChannel, WhatsAppChannel>();

builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
//builder.Services.AddScoped<CreateProductCommandHandler>();

builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssemblyContaining<CreateProductCommandHandler>();
    config.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

//Scoped: her http isteğinde yeni instance alsın. Ama o istek boyunca aynı instance'ı kullansın
//Transient: Her nesneye ihtiyaç duyulduğunda yeni instance alsın.
//Singleton: Bir kere instance alsın. Sürekli onu kullansın.,

//Bir sınıfın bulunduğu dll'dek, tüm diğer Validatörler:
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductRequestValidator>();

// Eğer özel mapping yapılandırmalarınız varsa aşağıdaki ayarlar ile bu yapılandırma sınıflarını 
// eklemeniz gerekiyor:

// TypeAdapterConfig.GlobalSettings.Default.RequireDestinationMemberSource(true);
// TypeAdapterConfig.GlobalSettings.Scan(typeof(ProductMapping).Assembly);
// builder.Services.AddMapster();
// TypeAdapterConfig.GlobalSettings.Compile();


var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(option => option.UseSqlite(connectionString));

var app = builder.Build();



if (app.Environment.IsDevelopment())
{

    app.MapOpenApi();
    app.MapScalarApiReference(opt=>opt.AddPreferredSecuritySchemes(JwtBearerDefaults.AuthenticationScheme));

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbSeeder.SeedAsync(db);
}

app.Logger.LogInformation("Aktif para birimi: {curr} ", app.Configuration["ShopSettings:Currency"]);

//kimlik doğrulama
//hata yakalama
//loglama
//Response'a müdahale.

//İstek -> Logging -> Kronometre -> /ping
//Yanıt <-         <-            <-
//Logging middleware
// app.Use(async (context, next) =>
// {
//     app.Logger.LogInformation("1. Http isteği, loglama işlemine geldi.");
//     await next(context);
//     app.Logger.LogInformation("5. Response oluştu: {Method} {Path} -> {StatusCode} döndürdü",
//                             context.Request.Method, context.Request.Path, context.Response.StatusCode);
// });

//app.UseMiddleware<LoggingMiddleware>();
app.UseSerilogRequestLogging(options =>
{
   options.EnrichDiagnosticContext = (diagContext, httpContext) =>
   {
       diagContext.Set("UserId", httpContext.User.FindFirst("sub")?.Value) ;
   } ;
});





//timing middleware
app.UseMiddleware<RequestTimingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.Use(async (context, next) =>
{
    using (LogContext.PushProperty("UserId",context.User.FindFirst("sub")?.Value))
    {
        await next();
    }     
});

app.MapGet("/ping", () => Results.Ok(new { message = "Uygulama çalışıyor...Burası 3. nokta " }));

app.MapControllers();


app.Run();

