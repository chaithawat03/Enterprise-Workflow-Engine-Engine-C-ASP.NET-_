using Microsoft.EntityFrameworkCore;
using WorkflowEngine.Domain.Constants;
using WorkflowEngine.Domain.Entities;
using WorkflowEngine.Infrastructure.Persistence;

namespace WorkflowEngine.Infrastructure.Seeding;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(WorkflowDbContext db, CancellationToken ct = default)
    {
        if (await db.AppRoles.AnyAsync(ct)) return; // already seeded

        var requesters = new AppRole { Name = AdGroups.Requesters, DistinguishedName = "CN=WF-Requesters,OU=Groups,DC=contoso,DC=com" };
        var approvers = new AppRole { Name = AdGroups.Approvers, DistinguishedName = "CN=WF-Approvers,OU=Groups,DC=contoso,DC=com" };
        var admins = new AppRole { Name = AdGroups.Admins, DistinguishedName = "CN=WF-Admins,OU=Groups,DC=contoso,DC=com" };
        db.AppRoles.AddRange(requesters, approvers, admins);

        var alice = new AppUser { UserName = "alice", DisplayName = "Alice Requester" };
        var bob = new AppUser { UserName = "bob", DisplayName = "Bob Approver" };
        var carol = new AppUser { UserName = "carol", DisplayName = "Carol Admin" };
        db.AppUsers.AddRange(alice, bob, carol);

        db.AppUserRoles.AddRange(
            new AppUserRole { User = alice, Role = requesters },
            new AppUserRole { User = bob, Role = approvers },
            new AppUserRole { User = carol, Role = admins },
            new AppUserRole { User = carol, Role = requesters },
            new AppUserRole { User = carol, Role = approvers });

        db.WorkflowRequests.Add(new WorkflowRequest
        {
            Title = "Replace CNC spindle motor on Line 3",
            Description = "Spindle motor showing vibration beyond tolerance; request replacement.",
            RequesterUserName = "alice"
        });

        await db.SaveChangesAsync(ct);
    }
}
