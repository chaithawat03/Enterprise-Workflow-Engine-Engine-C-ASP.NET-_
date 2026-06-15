namespace WorkflowEngine.Api.Dtos;

public record RequestResponseDto(
    int Id,
    string Title,
    string Description,
    string RequesterUserName,
    string CurrentState,
    DateTime CreatedUtc,
    DateTime UpdatedUtc,
    IReadOnlyList<TransitionResponseDto> Transitions);
