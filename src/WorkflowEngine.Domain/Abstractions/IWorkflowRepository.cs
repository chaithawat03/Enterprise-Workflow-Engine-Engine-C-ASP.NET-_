using WorkflowEngine.Domain.Entities;

namespace WorkflowEngine.Domain.Abstractions;

public interface IWorkflowRepository
{
    Task<WorkflowRequest?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<WorkflowRequest>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(WorkflowRequest request, CancellationToken ct = default);

    /// <summary>Persists pending changes as one atomic unit of work.</summary>
    Task SaveChangesAsync(CancellationToken ct = default);
}
