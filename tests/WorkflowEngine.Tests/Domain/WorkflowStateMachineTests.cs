using WorkflowEngine.Domain.Constants;
using WorkflowEngine.Domain.Entities;
using WorkflowEngine.Domain.Enums;
using WorkflowEngine.Domain.Exceptions;
using WorkflowEngine.Domain.Workflow;
using Xunit;

namespace WorkflowEngine.Tests.Domain;

public class WorkflowStateMachineTests
{
    private static WorkflowStateMachine Machine() =>
        new(new IWorkflowStateHandler[] { new DraftStateHandler(), new PendingReviewStateHandler() });

    private static TransitionContext Ctx(params string[] groups) =>
        new() { ActorUserName = "tester", ActorGroups = groups };

    [Fact]
    public void Apply_DraftSubmit_MovesToPendingReview()
    {
        var req = new WorkflowRequest { CurrentState = WorkflowState.Draft };

        Machine().Apply(req, WorkflowAction.Submit, Ctx(AdGroups.Requesters));

        Assert.Equal(WorkflowState.PendingReview, req.CurrentState);
    }

    [Fact]
    public void Apply_OnTerminalState_Throws_InvalidTransition()
    {
        var req = new WorkflowRequest { CurrentState = WorkflowState.Approved };

        var ex = Assert.Throws<WorkflowException>(() =>
            Machine().Apply(req, WorkflowAction.Approve, Ctx(AdGroups.Approvers)));

        Assert.Equal(WorkflowErrorReason.InvalidTransition, ex.Reason);
    }
}
