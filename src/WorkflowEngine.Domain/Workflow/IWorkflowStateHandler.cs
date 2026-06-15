using WorkflowEngine.Domain.Entities;
using WorkflowEngine.Domain.Enums;

namespace WorkflowEngine.Domain.Workflow;

public interface IWorkflowStateHandler
{
    WorkflowState State { get; }
    bool CanHandle(WorkflowAction action);

    /// <summary>The AD group required to perform <paramref name="action"/>, or null if not handled.</summary>
    string? RequiredGroupFor(WorkflowAction action);

    /// <summary>Validates and applies the transition, recording history on success.</summary>
    void Transition(WorkflowRequest request, WorkflowAction action, TransitionContext context);
}
