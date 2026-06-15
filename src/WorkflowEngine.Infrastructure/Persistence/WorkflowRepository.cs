using Microsoft.EntityFrameworkCore;
using WorkflowEngine.Domain.Abstractions;
using WorkflowEngine.Domain.Entities;

namespace WorkflowEngine.Infrastructure.Persistence;

public class WorkflowRepository : IWorkflowRepository
{
    private readonly WorkflowDbContext _db;

    public WorkflowRepository(WorkflowDbContext db) => _db = db;

    public Task<WorkflowRequest?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _db.WorkflowRequests
            .Include(r => r.Transitions)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<IReadOnlyList<WorkflowRequest>> GetAllAsync(CancellationToken ct = default) =>
        await _db.WorkflowRequests.AsNoTracking().OrderByDescending(r => r.CreatedUtc).ToListAsync(ct);

    public async Task AddAsync(WorkflowRequest request, CancellationToken ct = default) =>
        await _db.WorkflowRequests.AddAsync(request, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
