using WorkflowEngine.Domain.Enums;

namespace WorkflowEngine.Domain.Entities;

/// <summary>Immutable, append-only audit record of a single state change.</summary>
public class WorkflowTransition
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    public WorkflowState FromState { get; set; }
    public WorkflowState ToState { get; set; }
    public WorkflowAction Action { get; set; }
    public string ActorUserName { get; set; } = string.Empty;
    public string ActorGroup { get; set; } = string.Empty;
    public string? Comment { get; set; }
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;

    public WorkflowRequest? Request { get; set; }
}
