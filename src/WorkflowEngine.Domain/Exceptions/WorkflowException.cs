namespace WorkflowEngine.Domain.Exceptions;

public enum WorkflowErrorReason
{
    InvalidTransition,
    Forbidden,
    NotFound
}

/// <summary>Domain-level error raised when a transition is illegal or unauthorized.</summary>
public class WorkflowException : Exception
{
    public WorkflowErrorReason Reason { get; }

    public WorkflowException(WorkflowErrorReason reason, string message) : base(message)
    {
        Reason = reason;
    }
}
