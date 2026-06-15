namespace WorkflowEngine.Domain.Entities;

/// <summary>Mirror of an AD security group.</summary>
public class AppRole
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DistinguishedName { get; set; } = string.Empty;
    public List<AppUserRole> UserRoles { get; set; } = new();
}
