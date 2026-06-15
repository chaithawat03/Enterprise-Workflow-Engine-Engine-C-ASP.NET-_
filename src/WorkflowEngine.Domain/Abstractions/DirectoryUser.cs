namespace WorkflowEngine.Domain.Abstractions;

/// <summary>A user resolved from the (mock) corporate directory.</summary>
public record DirectoryUser(string UserName, string DisplayName, IReadOnlyList<string> Groups);
