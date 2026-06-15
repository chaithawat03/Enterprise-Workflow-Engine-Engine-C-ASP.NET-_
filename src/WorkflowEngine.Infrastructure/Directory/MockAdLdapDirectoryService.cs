using Microsoft.EntityFrameworkCore;
using WorkflowEngine.Domain.Abstractions;
using WorkflowEngine.Infrastructure.Persistence;

namespace WorkflowEngine.Infrastructure.Directory;

/// <summary>
/// Simulates an Active Directory / LDAP lookup using the local identity tables.
/// A production implementation would query System.DirectoryServices instead; the
/// method shape (lookup by sAMAccountName -> user + group memberships) is identical.
/// </summary>
public class MockAdLdapDirectoryService : IUserDirectory
{
    private readonly WorkflowDbContext _db;

    public MockAdLdapDirectoryService(WorkflowDbContext db) => _db = db;

    public async Task<DirectoryUser?> FindByUserNameAsync(string userName, CancellationToken ct = default)
    {
        var user = await _db.AppUsers
            .AsNoTracking()
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.UserName == userName, ct);

        if (user is null) return null;

        var groups = user.UserRoles.Select(ur => ur.Role!.Name).ToList();
        return new DirectoryUser(user.UserName, user.DisplayName, groups);
    }
}
