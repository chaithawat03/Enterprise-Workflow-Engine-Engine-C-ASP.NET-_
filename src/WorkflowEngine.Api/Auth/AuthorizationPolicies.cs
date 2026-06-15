using Microsoft.AspNetCore.Authorization;
using WorkflowEngine.Domain.Constants;

namespace WorkflowEngine.Api.Auth;

public static class AuthorizationPolicies
{
    public const string CanSubmit = "CanSubmit";
    public const string CanApprove = "CanApprove";
    public const string IsAdmin = "IsAdmin";

    public static AuthorizationOptions AddWorkflowPolicies(this AuthorizationOptions options)
    {
        options.AddPolicy(CanSubmit, p => p.RequireRole(AdGroups.Requesters));
        options.AddPolicy(CanApprove, p => p.RequireRole(AdGroups.Approvers));
        options.AddPolicy(IsAdmin, p => p.RequireRole(AdGroups.Admins));
        return options;
    }
}
