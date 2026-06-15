using WorkflowEngine.Domain.Entities;

namespace WorkflowEngine.Api.Dtos;

public static class WorkflowMappings
{
    public static TransitionResponseDto ToDto(this WorkflowTransition t) => new(
        t.Id, t.FromState.ToString(), t.ToState.ToString(), t.Action.ToString(),
        t.ActorUserName, t.ActorGroup, t.Comment, t.TimestampUtc);

    public static RequestResponseDto ToDto(this WorkflowRequest r) => new(
        r.Id, r.Title, r.Description, r.RequesterUserName, r.CurrentState.ToString(),
        r.CreatedUtc, r.UpdatedUtc,
        r.Transitions.OrderBy(t => t.TimestampUtc).Select(t => t.ToDto()).ToList());
}
