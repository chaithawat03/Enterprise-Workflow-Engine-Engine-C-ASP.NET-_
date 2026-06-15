using System.ComponentModel.DataAnnotations;

namespace WorkflowEngine.Api.Dtos;

public class WorkflowActionDto
{
    [MaxLength(1000)]
    public string? Comment { get; set; }
}
