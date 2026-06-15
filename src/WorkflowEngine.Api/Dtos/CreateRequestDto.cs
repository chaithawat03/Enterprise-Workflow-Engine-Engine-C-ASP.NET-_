using System.ComponentModel.DataAnnotations;

namespace WorkflowEngine.Api.Dtos;

public class CreateRequestDto
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;
}
