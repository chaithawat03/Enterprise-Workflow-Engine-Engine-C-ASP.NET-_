using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WorkflowEngine.Domain.Abstractions;
using WorkflowEngine.Domain.Workflow;
using WorkflowEngine.Infrastructure.Directory;
using WorkflowEngine.Infrastructure.Persistence;

namespace WorkflowEngine.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<WorkflowDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("WorkflowDb")));

        services.AddScoped<IWorkflowRepository, WorkflowRepository>();
        services.AddScoped<IUserDirectory, MockAdLdapDirectoryService>();

        // State Pattern handlers + machine
        services.AddScoped<IWorkflowStateHandler, DraftStateHandler>();
        services.AddScoped<IWorkflowStateHandler, PendingReviewStateHandler>();
        services.AddScoped<WorkflowStateMachine>();

        return services;
    }
}
