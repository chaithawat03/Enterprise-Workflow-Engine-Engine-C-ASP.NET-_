using WorkflowEngine.Domain.Constants;
using WorkflowEngine.Domain.Entities;
using WorkflowEngine.Domain.Enums;

namespace WorkflowEngine.Domain.Workflow;

public class DraftStateHandler : IWorkflowStateHandler
{
    public WorkflowState State => WorkflowState.Draft;

    public bool CanHandle(WorkflowAction action) => action == WorkflowAction.Submit;

    public string? RequiredGroupFor(WorkflowAction action) =>
        action == WorkflowAction.Submit ? AdGroups.Requesters : null;

    public void Transition(WorkflowRequest request, WorkflowAction action, TransitionContext context)
    {
        StateTransitionGuard.Apply(this, request, action, context, WorkflowState.PendingReview);
    }
}
