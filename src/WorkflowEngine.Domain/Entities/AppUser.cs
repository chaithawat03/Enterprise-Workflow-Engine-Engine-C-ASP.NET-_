namespace WorkflowEngine.Domain.Entities;

public class AppUser
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public List<AppUserRole> UserRoles { get; set; } = new();
}
