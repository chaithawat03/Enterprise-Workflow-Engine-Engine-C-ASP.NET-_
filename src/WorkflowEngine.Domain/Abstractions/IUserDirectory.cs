namespace WorkflowEngine.Domain.Abstractions;

/// <summary>
/// Abstraction over a corporate identity directory (Active Directory / LDAP).
/// The mock implementation is DB-backed; a real one would call System.DirectoryServices.
/// </summary>
public interface IUserDirectory
{
    Task<DirectoryUser?> FindByUserNameAsync(string userName, CancellationToken ct = default);
}
