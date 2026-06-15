namespace WorkflowEngine.Domain.Workflow;

/// <summary>Carries the acting identity and metadata into a state transition.</summary>
public class TransitionContext
{
    public required string ActorUserName { get; init; }
    public required IReadOnlyCollection<string> ActorGroups { get; init; }
    public string? Comment { get; init; }
}
