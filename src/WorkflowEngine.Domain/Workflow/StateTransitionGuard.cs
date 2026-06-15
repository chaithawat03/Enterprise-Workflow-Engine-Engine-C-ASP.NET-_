using WorkflowEngine.Domain.Entities;
using WorkflowEngine.Domain.Enums;
using WorkflowEngine.Domain.Exceptions;

namespace WorkflowEngine.Domain.Workflow;

/// <summary>
/// Shared validation + mutation logic used by all state handlers: checks the action is
/// legal for the current state, enforces the required AD group, applies the new state,
/// and records an immutable transition. Keeps handlers DRY.
/// </summary>
internal static class StateTransitionGuard
{
    public static void Apply(
        IWorkflowStateHandler handler,
        WorkflowRequest request,
        WorkflowAction action,
        TransitionContext context,
        WorkflowState target)
    {
        if (!handler.CanHandle(action))
        {
            throw new WorkflowException(
                WorkflowErrorReason.InvalidTransition,
                $"Action '{action}' is not valid from state '{handler.State}'.");
        }

        var requiredGroup = handler.RequiredGroupFor(action)!;
        if (!context.ActorGroups.Contains(requiredGroup))
        {
            throw new WorkflowException(
                WorkflowErrorReason.Forbidden,
                $"Action '{action}' requires membership of AD group '{requiredGroup}'.");
        }

        var from = request.CurrentState;
        request.CurrentState = target;
        request.UpdatedUtc = DateTime.UtcNow;
        request.Transitions.Add(new WorkflowTransition
        {
            FromState = from,
            ToState = target,
            Action = action,
            ActorUserName = context.ActorUserName,
            ActorGroup = requiredGroup,
            Comment = context.Comment,
            TimestampUtc = DateTime.UtcNow
        });
    }
}
