using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Bibliotek.Core.Repository;
using Bibliotek.Api.Repository;
using Bibliotek.Api.Data;
using Bibliotek.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;


var builder = WebApplication.CreateBuilder(args);

var keycloak = builder.Configuration.GetSection("Keycloak");
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
var issuer = keycloak["Issuer"];

// OpenAPI configuration
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();

        document.Components.SecuritySchemes ??=
            new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes["OAuth2"] =
            new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,

                Flows = new OpenApiOAuthFlows
                {
                    AuthorizationCode = new OpenApiOAuthFlow
                    {
                        AuthorizationUrl = new Uri(
                            $"{issuer.TrimEnd('/')}/protocol/openid-connect/auth"),

                        TokenUrl = new Uri(
                            $"{issuer.TrimEnd('/')}/protocol/openid-connect/token"),

                        Scopes = new Dictionary<string, string>
                        {
                            ["openid"] = "OpenID",
                            ["profile"] = "Profile"
                        }
                    }
                }
            };

        document.Security ??= [];

        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("OAuth2", document)] =
                ["openid", "profile"]
        });

        return Task.CompletedTask;
    });
});
builder.Services.AddControllers();


builder.Services.AddDbContext<BibliotekDbContext>(options =>
options.UseNpgsql(
    builder.Configuration.GetConnectionString("Default")
));

builder.Services.AddScoped<
IBookRepository, 
EfBibliotekRepository>();


builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MetadataAddress = keycloak["MetadataAddress"];
        options.RequireHttpsMetadata = false;
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new Microsoft.IdentityModel.Tokens.TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = keycloak["Issuer"],

                ValidateAudience = true,
                ValidAudience = keycloak["Audience"]
            };

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine(
                    $"Authentication failed: {context.Exception}");

                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<
ICurrentUser, 
CurrentUser>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference(options =>
        {
            options
                .AddPreferredSecuritySchemes("OAuth2")
                .AddAuthorizationCodeFlow("OAuth2", flow =>
                {
                    flow.ClientId = "Bibliotek-FrontEnd";
                    flow.Pkce = Pkce.Sha256;
                    flow.SelectedScopes = ["openid", "profile"];
                });
        });
    }

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Urls.Add("http://0.0.0.0:80");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BibliotekDbContext>();
    db.Database.Migrate();
}

app.Run();
