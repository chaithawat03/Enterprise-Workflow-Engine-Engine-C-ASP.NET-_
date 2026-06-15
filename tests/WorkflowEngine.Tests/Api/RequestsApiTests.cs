using System.Net;
using System.Net.Http.Json;
using WorkflowEngine.Api.Dtos;
using Xunit;

namespace WorkflowEngine.Tests.Api;

public class RequestsApiTests : IClassFixture<TestWebAppFactory>
{
    private readonly TestWebAppFactory _factory;

    public RequestsApiTests(TestWebAppFactory factory) => _factory = factory;

    private HttpClient ClientAs(string? user)
    {
        var client = _factory.CreateClient();
        if (user is not null) client.DefaultRequestHeaders.Add("X-AD-User", user);
        return client;
    }

    [Fact]
    public async Task Anonymous_GetAll_Returns401()
    {
        var resp = await ClientAs(null).GetAsync("/api/requests");
        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task UnknownUser_GetAll_Returns401()
    {
        var resp = await ClientAs("nobody").GetAsync("/api/requests");
        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task Approver_Create_Returns403()
    {
        var resp = await ClientAs("bob").PostAsJsonAsync("/api/requests",
            new CreateRequestDto { Title = "X", Description = "Y" });
        Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);
    }

    [Fact]
    public async Task Requester_CanCreateSubmit_AndApproverCanApprove()
    {
        var requester = ClientAs("alice");
        var create = await requester.PostAsJsonAsync("/api/requests",
            new CreateRequestDto { Title = "New jig", Description = "Tooling" });
        create.EnsureSuccessStatusCode();
        var created = await create.Content.ReadFromJsonAsync<RequestResponseDto>();

        var submit = await requester.PostAsJsonAsync(
            $"/api/requests/{created!.Id}/submit", new WorkflowActionDto());
        submit.EnsureSuccessStatusCode();
        var submitted = await submit.Content.ReadFromJsonAsync<RequestResponseDto>();
        Assert.Equal("PendingReview", submitted!.CurrentState);

        var approve = await ClientAs("bob").PostAsJsonAsync(
            $"/api/requests/{created.Id}/approve", new WorkflowActionDto { Comment = "OK" });
        approve.EnsureSuccessStatusCode();
        var approved = await approve.Content.ReadFromJsonAsync<RequestResponseDto>();
        Assert.Equal("Approved", approved!.CurrentState);
        Assert.Equal(2, approved.Transitions.Count);
    }

    [Fact]
    public async Task Requester_CannotApprove_Returns403()
    {
        var requester = ClientAs("alice");
        var create = await requester.PostAsJsonAsync("/api/requests",
            new CreateRequestDto { Title = "T", Description = "D" });
        var created = await create.Content.ReadFromJsonAsync<RequestResponseDto>();
        await requester.PostAsJsonAsync($"/api/requests/{created!.Id}/submit", new WorkflowActionDto());

        var approve = await requester.PostAsJsonAsync(
            $"/api/requests/{created.Id}/approve", new WorkflowActionDto());
        Assert.Equal(HttpStatusCode.Forbidden, approve.StatusCode);
    }

    [Fact]
    public async Task Approve_FromDraft_Returns409()
    {
        var requester = ClientAs("alice");
        var create = await requester.PostAsJsonAsync("/api/requests",
            new CreateRequestDto { Title = "T2", Description = "D2" });
        var created = await create.Content.ReadFromJsonAsync<RequestResponseDto>();

        // carol is in all groups, so she passes the CanApprove policy but the request is still Draft.
        var approve = await ClientAs("carol").PostAsJsonAsync(
            $"/api/requests/{created!.Id}/approve", new WorkflowActionDto());
        Assert.Equal(HttpStatusCode.Conflict, approve.StatusCode);
    }
}
