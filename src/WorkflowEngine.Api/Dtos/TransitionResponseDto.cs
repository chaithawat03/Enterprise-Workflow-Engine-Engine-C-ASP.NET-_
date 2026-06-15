namespace WorkflowEngine.Api.Dtos;

public record TransitionResponseDto(
    int Id,
    string FromState,
    string ToState,
    string Action,
    string ActorUserName,
    string ActorGroup,
    string? Comment,
    DateTime TimestampUtc);
