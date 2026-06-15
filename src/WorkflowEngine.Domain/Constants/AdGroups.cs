namespace WorkflowEngine.Domain.Constants;

/// <summary>
/// Canonical names of the simulated Active Directory security groups used for RBAC.
/// These map 1:1 to <c>AppRole.Name</c> values and to authorization policies.
/// </summary>
public static class AdGroups
{
    public const string Requesters = "WF-Requesters";
    public const string Approvers = "WF-Approvers";
    public const string Admins = "WF-Admins";
}
