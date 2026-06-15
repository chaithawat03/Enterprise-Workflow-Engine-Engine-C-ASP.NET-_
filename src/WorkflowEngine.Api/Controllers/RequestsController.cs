using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Api.Auth;
using WorkflowEngine.Api.Dtos;
using WorkflowEngine.Domain.Abstractions;
using WorkflowEngine.Domain.Entities;
using WorkflowEngine.Domain.Enums;
using WorkflowEngine.Domain.Workflow;

namespace WorkflowEngine.Api.Controllers;

[ApiController]
[Route("api/requests")]
[Authorize(AuthenticationSchemes = MockAdAuthenticationHandler.SchemeName)]
public class RequestsController : ControllerBase
{
    private readonly IWorkflowRepository _repo;
    private readonly WorkflowStateMachine _machine;

    public RequestsController(IWorkflowRepository repo, WorkflowStateMachine machine)
    {
        _repo = repo;
        _machine = machine;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RequestResponseDto>>> GetAll(CancellationToken ct)
    {
        var items = await _repo.GetAllAsync(ct);
        return Ok(items.Select(r => r.ToDto()).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RequestResponseDto>> GetById(int id, CancellationToken ct)
    {
        var req = await _repo.GetByIdAsync(id, ct);
        return req is null ? NotFound() : Ok(req.ToDto());
    }

    [HttpGet("{id:int}/history")]
    public async Task<ActionResult<IReadOnlyList<TransitionResponseDto>>> GetHistory(int id, CancellationToken ct)
    {
        var req = await _repo.GetByIdAsync(id, ct);
        return req is null ? NotFound() : Ok(req.Transitions.OrderBy(t => t.TimestampUtc).Select(t => t.ToDto()).ToList());
    }

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.CanSubmit)]
    public async Task<ActionResult<RequestResponseDto>> Create(CreateRequestDto dto, CancellationToken ct)
    {
        var req = new WorkflowRequest
        {
            Title = dto.Title,
            Description = dto.Description,
            RequesterUserName = User.Identity!.Name!
        };
        await _repo.AddAsync(req, ct);
        await _repo.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = req.Id }, req.ToDto());
    }

    [HttpPost("{id:int}/submit")]
    [Authorize(Policy = AuthorizationPolicies.CanSubmit)]
    public Task<ActionResult<RequestResponseDto>> Submit(int id, WorkflowActionDto dto, CancellationToken ct) =>
        ApplyAction(id, WorkflowAction.Submit, dto, ct);

    [HttpPost("{id:int}/approve")]
    [Authorize(Policy = AuthorizationPolicies.CanApprove)]
    public Task<ActionResult<RequestResponseDto>> Approve(int id, WorkflowActionDto dto, CancellationToken ct) =>
        ApplyAction(id, WorkflowAction.Approve, dto, ct);

    [HttpPost("{id:int}/reject")]
    [Authorize(Policy = AuthorizationPolicies.CanApprove)]
    public Task<ActionResult<RequestResponseDto>> Reject(int id, WorkflowActionDto dto, CancellationToken ct) =>
        ApplyAction(id, WorkflowAction.Reject, dto, ct);

    [HttpPost("{id:int}/recall")]
    [Authorize(Policy = AuthorizationPolicies.CanSubmit)]
    public Task<ActionResult<RequestResponseDto>> Recall(int id, WorkflowActionDto dto, CancellationToken ct) =>
        ApplyAction(id, WorkflowAction.Recall, dto, ct);

    private async Task<ActionResult<RequestResponseDto>> ApplyAction(
        int id, WorkflowAction action, WorkflowActionDto dto, CancellationToken ct)
    {
        var req = await _repo.GetByIdAsync(id, ct);
        if (req is null) return NotFound();

        var groups = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        var context = new TransitionContext
        {
            ActorUserName = User.Identity!.Name!,
            ActorGroups = groups,
            Comment = dto.Comment
        };

        _machine.Apply(req, action, context); // throws WorkflowException -> handled by middleware
        await _repo.SaveChangesAsync(ct);
        return Ok(req.ToDto());
    }
}
