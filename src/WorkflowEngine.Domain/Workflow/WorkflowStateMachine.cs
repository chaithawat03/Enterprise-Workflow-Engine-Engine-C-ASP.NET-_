using WorkflowEngine.Domain.Entities;
using WorkflowEngine.Domain.Enums;
using WorkflowEngine.Domain.Exceptions;

namespace WorkflowEngine.Domain.Workflow;

/// <summary>
/// Resolves the handler for a request's current state and delegates the action to it.
/// Terminal states (Approved/Rejected) have no handler, so any action is rejected.
/// </summary>
public class WorkflowStateMachine
{
    private readonly IReadOnlyDictionary<WorkflowState, IWorkflowStateHandler> _handlers;

    public WorkflowStateMachine(IEnumerable<IWorkflowStateHandler> handlers)
    {
        _handlers = handlers.ToDictionary(h => h.State);
    }

    public void Apply(WorkflowRequest request, WorkflowAction action, TransitionContext context)
    {
        if (!_handlers.TryGetValue(request.CurrentState, out var handler))
        {
            throw new WorkflowException(
                WorkflowErrorReason.InvalidTransition,
                $"State '{request.CurrentState}' is terminal; no actions are permitted.");
        }

        handler.Transition(request, action, context);
    }
}
