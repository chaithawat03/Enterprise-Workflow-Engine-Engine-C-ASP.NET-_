using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using WorkflowEngine.Api.Auth;
using WorkflowEngine.Api.Middleware;
using WorkflowEngine.Infrastructure;
using WorkflowEngine.Infrastructure.Persistence;
using WorkflowEngine.Infrastructure.Seeding;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddAuthentication(MockAdAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, MockAdAuthenticationHandler>(
        MockAdAuthenticationHandler.SchemeName, _ => { });

builder.Services.AddAuthorization(options => options.AddWorkflowPolicies());

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Enterprise Workflow Engine API", Version = "v1" });
    // Surface the simulated AD identity header in Swagger UI.
    c.AddSecurityDefinition("MockAd", new OpenApiSecurityScheme
    {
        Name = MockAdAuthenticationHandler.UserHeader,
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Description = "Simulated AD user (sAMAccountName), e.g. alice / bob / carol"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "MockAd" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Apply migrations (relational only) and seed on startup (dev convenience).
// The IsRelational() guard lets the InMemory provider used in tests skip MigrateAsync.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WorkflowDbContext>();
    if (db.Database.IsRelational())
        await db.Database.MigrateAsync();
    await DatabaseSeeder.SeedAsync(db);
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { } // exposed for WebApplicationFactory in tests
