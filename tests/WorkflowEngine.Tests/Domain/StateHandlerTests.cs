using WorkflowEngine.Domain.Constants;
using WorkflowEngine.Domain.Entities;
using WorkflowEngine.Domain.Enums;
using WorkflowEngine.Domain.Exceptions;
using WorkflowEngine.Domain.Workflow;
using Xunit;

namespace WorkflowEngine.Tests.Domain;

public class StateHandlerTests
{
    private static TransitionContext Ctx(params string[] groups) =>
        new() { ActorUserName = "tester", ActorGroups = groups };

    [Fact]
    public void Draft_Submit_WithRequesterGroup_MovesToPendingReview()
    {
        var handler = new DraftStateHandler();
        var req = new WorkflowRequest { CurrentState = WorkflowState.Draft };

        handler.Transition(req, WorkflowAction.Submit, Ctx(AdGroups.Requesters));

        Assert.Equal(WorkflowState.PendingReview, req.CurrentState);
        var t = Assert.Single(req.Transitions);
        Assert.Equal(WorkflowState.Draft, t.FromState);
        Assert.Equal(WorkflowState.PendingReview, t.ToState);
        Assert.Equal(AdGroups.Requesters, t.ActorGroup);
    }

    [Fact]
    public void Draft_Submit_WithoutRequesterGroup_Throws_Forbidden()
    {
        var handler = new DraftStateHandler();
        var req = new WorkflowRequest { CurrentState = WorkflowState.Draft };

        var ex = Assert.Throws<WorkflowException>(() =>
            handler.Transition(req, WorkflowAction.Submit, Ctx(AdGroups.Approvers)));

        Assert.Equal(WorkflowErrorReason.Forbidden, ex.Reason);
        Assert.Equal(WorkflowState.Draft, req.CurrentState);
    }

    [Fact]
    public void Draft_Approve_Throws_InvalidTransition()
    {
        var handler = new DraftStateHandler();
        var req = new WorkflowRequest { CurrentState = WorkflowState.Draft };

        var ex = Assert.Throws<WorkflowException>(() =>
            handler.Transition(req, WorkflowAction.Approve, Ctx(AdGroups.Approvers)));

        Assert.Equal(WorkflowErrorReason.InvalidTransition, ex.Reason);
    }

    [Fact]
    public void PendingReview_Approve_WithApproverGroup_MovesToApproved()
    {
        var handler = new PendingReviewStateHandler();
        var req = new WorkflowRequest { CurrentState = WorkflowState.PendingReview };

        handler.Transition(req, WorkflowAction.Approve, Ctx(AdGroups.Approvers));

        Assert.Equal(WorkflowState.Approved, req.CurrentState);
    }

    [Fact]
    public void PendingReview_Recall_WithRequesterGroup_MovesToDraft()
    {
        var handler = new PendingReviewStateHandler();
        var req = new WorkflowRequest { CurrentState = WorkflowState.PendingReview };

        handler.Transition(req, WorkflowAction.Recall, Ctx(AdGroups.Requesters));

        Assert.Equal(WorkflowState.Draft, req.CurrentState);
    }

    [Fact]
    public void PendingReview_Approve_WithoutApproverGroup_Throws_Forbidden()
    {
        var handler = new PendingReviewStateHandler();
        var req = new WorkflowRequest { CurrentState = WorkflowState.PendingReview };

        var ex = Assert.Throws<WorkflowException>(() =>
            handler.Transition(req, WorkflowAction.Approve, Ctx(AdGroups.Requesters)));

        Assert.Equal(WorkflowErrorReason.Forbidden, ex.Reason);
    }
}
