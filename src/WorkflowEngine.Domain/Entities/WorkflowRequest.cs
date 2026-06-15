using WorkflowEngine.Domain.Enums;

namespace WorkflowEngine.Domain.Entities;

public class WorkflowRequest
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RequesterUserName { get; set; } = string.Empty;
    public WorkflowState CurrentState { get; set; } = WorkflowState.Draft;
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Optimistic concurrency token (maps to SQL Server <c>rowversion</c>).</summary>
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public List<WorkflowTransition> Transitions { get; set; } = new();
}
