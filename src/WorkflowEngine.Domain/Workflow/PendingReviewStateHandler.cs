using WorkflowEngine.Domain.Constants;
using WorkflowEngine.Domain.Entities;
using WorkflowEngine.Domain.Enums;

namespace WorkflowEngine.Domain.Workflow;

public class PendingReviewStateHandler : IWorkflowStateHandler
{
    public WorkflowState State => WorkflowState.PendingReview;

    public bool CanHandle(WorkflowAction action) =>
        action is WorkflowAction.Approve or WorkflowAction.Reject or WorkflowAction.Recall;

    public string? RequiredGroupFor(WorkflowAction action) => action switch
    {
        WorkflowAction.Approve => AdGroups.Approvers,
        WorkflowAction.Reject => AdGroups.Approvers,
        WorkflowAction.Recall => AdGroups.Requesters,
        _ => null
    };

    public void Transition(WorkflowRequest request, WorkflowAction action, TransitionContext context)
    {
        var target = action switch
        {
            WorkflowAction.Approve => WorkflowState.Approved,
            WorkflowAction.Reject => WorkflowState.Rejected,
            WorkflowAction.Recall => WorkflowState.Draft,
            _ => request.CurrentState
        };
        StateTransitionGuard.Apply(this, request, action, context, target);
    }
}
