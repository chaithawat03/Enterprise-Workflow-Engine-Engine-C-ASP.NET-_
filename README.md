# Enterprise Workflow Engine Prototype

## Overview

The Enterprise Workflow Engine Prototype is an ASP.NET Core 8 reference implementation of a multi-stage manufacturing approval workflow with simulated Active Directory (AD) / LDAP authentication and role-based access control (RBAC). It models the kind of request-approval system commonly deployed within secure manufacturing networks — supporting lifecycle states from initial draft through pending review to final approval or rejection — while keeping every architectural boundary explicit and replaceable. This repository is a **showcase prototype** intended to demonstrate design patterns, layered architecture, and enterprise security integration strategies; it is not intended for direct production use.

---

## Architecture

The solution follows a clean layered architecture in which all compile-time dependencies point inward. The **Api** project references both **Infrastructure** and **Domain**; **Infrastructure** references only **Domain**; and **Domain** has no external dependencies at all. This arrangement ensures that domain invariants can never be bypassed by infrastructure or presentation concerns, and that the core business logic is independently testable.

```
src/
  WorkflowEngine.Domain/          # entities, enums, State Pattern, contracts (no external deps)
  WorkflowEngine.Infrastructure/  # EF Core DbContext, repositories, mock AD/LDAP directory, seeding
  WorkflowEngine.Api/             # Web API, AuthenticationHandler, authz policies, controllers, Swagger
tests/
  WorkflowEngine.Tests/           # xUnit unit + integration tests
```

### Domain

`WorkflowEngine.Domain` owns all business rules: the `WorkflowRequest` and `WorkflowTransition` entities, the `WorkflowState` and `WorkflowAction` enums, the State Pattern implementation (`IWorkflowStateHandler`, `DraftStateHandler`, `PendingReviewStateHandler`, `WorkflowStateMachine`), and the domain contracts (`IWorkflowRepository`, `IUserDirectory`). No NuGet dependency is introduced at this layer; the project compiles against the .NET 8 base class libraries only.

### Infrastructure

`WorkflowEngine.Infrastructure` implements the domain contracts using Entity Framework Core (SQL Server provider). `WorkflowDbContext` contains Fluent API configuration for all five tables. `WorkflowRepository` provides the `IWorkflowRepository` implementation backed by EF Core. `MockAdLdapDirectoryService` implements `IUserDirectory` by resolving `sAMAccountName` values against an in-memory user/group table that mirrors the structure of a real `System.DirectoryServices` LDAP lookup. `DatabaseSeeder` populates the database with canonical user identities and a sample request on first run.

### Api

`WorkflowEngine.Api` hosts the ASP.NET Core Web API. `MockAdAuthenticationHandler` resolves the `X-AD-User` request header into a `ClaimsPrincipal` populated with AD group membership claims. Authorization policies (`CanSubmit`, `CanApprove`, `IsAdmin`) are registered as named policies in `AuthorizationPolicies`. `RequestsController` surfaces the workflow endpoints and delegates all state-mutation logic to the domain's `WorkflowStateMachine`. `ExceptionHandlingMiddleware` translates domain `WorkflowException` instances into the correct HTTP status codes. Swagger / OpenAPI documentation is available at the `/swagger` endpoint in development and testing environments.

### Tests

`WorkflowEngine.Tests` contains two categories of tests. Domain unit tests (`Domain/StateHandlerTests.cs`, `Domain/WorkflowStateMachineTests.cs`) exercise state handler logic in isolation without any I/O. API integration tests (`Api/RequestsApiTests.cs`) use `WebApplicationFactory<Program>` with the EF Core InMemory provider to exercise the full HTTP stack — authentication, authorization, controller routing, domain logic, and response serialization — without requiring a running SQL Server instance.

---

## Design Patterns Used

- **State Pattern** — `IWorkflowStateHandler` defines the transition contract; `DraftStateHandler` and `PendingReviewStateHandler` each encapsulate the legal transitions out of a given state. `WorkflowStateMachine` dispatches to the correct handler at runtime. Adding a new workflow state requires only adding a new handler class and registering it — no `switch` statements need editing elsewhere.
- **Repository + Unit of Work** — `IWorkflowRepository` (defined in Domain) exposes aggregate-level read and write operations; `WorkflowDbContext` acts as the Unit of Work, making each state transition an atomic `SaveChanges` call that updates the request record and appends a history row in a single database round-trip.
- **Dependency Inversion** — Domain-owned interfaces (`IWorkflowRepository`, `IUserDirectory`) are implemented in Infrastructure; the Domain layer never references Infrastructure types, so the persistence and directory implementations are interchangeable without modifying business logic.
- **Policy-based Authorization (RBAC)** — ASP.NET Core's `IAuthorizationPolicy` mechanism maps AD group membership claims to named policies (`CanSubmit`, `CanApprove`, `IsAdmin`), keeping authorization rules declarative and centralized.
- **Options / DI Configuration** — All service registrations are encapsulated in extension methods (`DependencyInjection.cs`) following the ASP.NET Core conventions, keeping `Program.cs` concise and each layer's wiring self-contained.
- **DTO / Mapping Separation** — API request and response shapes (`CreateRequestDto`, `WorkflowActionDto`, `RequestResponseDto`, `TransitionResponseDto`) are distinct from domain entities; `WorkflowMappings` handles projection, preventing domain model leakage into the HTTP surface.

---

## Workflow State Model

```mermaid
stateDiagram-v2
    [*] --> Draft
    Draft --> PendingReview: Submit (WF-Requesters)
    PendingReview --> Approved: Approve (WF-Approvers)
    PendingReview --> Rejected: Reject (WF-Approvers)
    PendingReview --> Draft: Recall (WF-Requesters)
    Approved --> [*]
    Rejected --> [*]
```

`Approved` and `Rejected` are terminal states; no further transitions are permitted once either is reached. Any attempt to trigger an action on a terminal state, or any out-of-sequence transition (e.g., approving a `Draft`), returns HTTP 409 Conflict.

---

## Security Model

### Authentication

Every request must carry an `X-AD-User` HTTP header containing a `sAMAccountName` (Windows login name). `MockAdAuthenticationHandler` calls `IUserDirectory.FindUserAsync` to resolve the account name. If the user is not found in the directory, or if the header is absent, the handler returns HTTP 401 Unauthorized. On success, the handler builds a `ClaimsPrincipal` containing the user's display name and one role claim per AD group membership, exactly as a production implementation using `System.DirectoryServices.Protocols` would do.

`MockAdLdapDirectoryService` is the concrete `IUserDirectory` registered in the DI container. Its internal data structure and method signatures mirror those of a real LDAP directory lookup, so replacing it with a live-directory implementation is a **single-class substitution** — no changes to the authentication handler, controllers, or domain logic are required.

### Authorization

Authorization is enforced at two independent layers, providing defense in depth.

**Layer 1 — API policy gate (coarse check).** ASP.NET Core `[Authorize(Policy = "...")]` attributes on controller actions evaluate the role claims on the `ClaimsPrincipal` before any application code runs. A user without the required AD group membership receives HTTP 403 Forbidden immediately.

**Layer 2 — Domain state machine (fine-grained check).** `WorkflowStateMachine` independently re-validates the caller's AD group membership before mutating any state. This means authorization cannot be bypassed by calling the service layer directly from code that circumvents the HTTP middleware stack.

### AD Group to Policy Mapping

| AD Group | Policy | Allows |
|---|---|---|
| WF-Requesters | CanSubmit | Create, Submit, Recall |
| WF-Approvers | CanApprove | Approve, Reject |
| WF-Admins | IsAdmin | Administrative (reserved) |

### Error Mapping

| Condition | HTTP Status |
|---|---|
| Unknown or missing `X-AD-User` identity | 401 Unauthorized |
| Authenticated user lacks required AD group | 403 Forbidden |
| Transition not valid for current workflow state | 409 Conflict |
| Referenced request does not exist | 404 Not Found |

---

## Data Model & ACID Guarantees

The relational schema comprises five tables managed by EF Core:

| Table | Purpose |
|---|---|
| `WorkflowRequests` | One row per workflow request; holds current state and metadata |
| `WorkflowTransitions` | Append-only audit trail; one row per state change |
| `AppUsers` | Directory of known user accounts (`UserName` unique) |
| `AppRoles` | AD group definitions (`Name` unique) |
| `AppUserRoles` | Many-to-many join with composite primary key |

Key data integrity characteristics:

- **Optimistic concurrency** — `WorkflowRequests` carries a `RowVersion` concurrency token. If two approvers attempt to approve the same request simultaneously, EF Core detects the conflict on `SaveChanges` and raises a `DbUpdateConcurrencyException`, preventing a lost update.
- **Atomic transitions** — Each workflow action is a single `SaveChanges` call that atomically updates the request's `CurrentState` and inserts the corresponding `WorkflowTransitions` row, satisfying ACID requirements at the database level.
- **Audit trail index** — A composite index on `(RequestId, TimestampUtc)` on the `WorkflowTransitions` table optimizes the common read pattern of fetching the ordered history for a given request.
- **Append-only history** — Transition rows are never modified or deleted in application logic; cascade delete is configured only to keep the schema consistent if a request is removed, which is not a supported application operation.

---

## Getting Started (Local)

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server LocalDB (included with Visual Studio, or installable separately via the [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) installer)

### Setup and Run

```bash
# 1. Restore & build
dotnet build

# 2. Install the EF Core CLI (one-time, if not already installed)
dotnet tool install --global dotnet-ef

# 3. Generate the initial migration (first time only)
dotnet ef migrations add InitialCreate \
  --project src/WorkflowEngine.Infrastructure \
  --startup-project src/WorkflowEngine.Api

# 4. Run the API (applies migrations and seeds data automatically on startup)
dotnet run --project src/WorkflowEngine.Api
```

Once running, open the Swagger UI at the `https://localhost:<port>/swagger` URL printed in the console. In Swagger, click **Authorize** and enter a username (`alice`, `bob`, or `carol`) as the value for the `X-AD-User` header to authenticate as that identity.

---

## Seeded Identities

The `DatabaseSeeder` populates the following users and group memberships on first startup:

| Username | Display Name | AD Groups |
|---|---|---|
| alice | Alice Requester | WF-Requesters |
| bob | Bob Approver | WF-Approvers |
| carol | Carol Admin | WF-Admins, WF-Requesters, WF-Approvers |

A sample `WorkflowRequest` in the `Draft` state is also seeded so that the system is immediately explorable after startup.

---

## Trying It via curl

The examples below use port `7001`; substitute whatever port the application prints at startup.

```bash
# Create a draft as alice (Requester)
curl -k -X POST https://localhost:7001/api/requests \
  -H "X-AD-User: alice" -H "Content-Type: application/json" \
  -d '{"title":"Replace bearing on Line 2","description":"Conveyor bearing worn"}'

# Submit it (alice), then approve it as bob (Approver)
curl -k -X POST https://localhost:7001/api/requests/2/submit  -H "X-AD-User: alice"
curl -k -X POST https://localhost:7001/api/requests/2/approve -H "X-AD-User: bob"

# Inspect the audit trail
curl -k https://localhost:7001/api/requests/2/history -H "X-AD-User: bob"
```

---

## Testing

```bash
dotnet test
```

The integration tests run against the EF Core InMemory provider via `WebApplicationFactory<Program>`, so **no SQL Server instance is required** to run the test suite. The test suite covers:

- State Pattern transitions: legal transitions succeed; illegal transitions return 409 Conflict.
- RBAC outcomes: unauthenticated requests return 401; insufficient-role requests return 403; authorized requests succeed with 200/201.
- Full workflow flow: create (Draft) → submit (PendingReview) → approve (Approved), with audit trail verification.

---

## Project Notes / Disclaimer

This repository is a **prototype for demonstration purposes only**. The Active Directory / LDAP integration is simulated via an in-memory implementation of `IUserDirectory`, and the `X-AD-User` HTTP header is **not a secure authentication mechanism** for production use — it is trivially spoofable and carries no cryptographic proof of identity. A production deployment would replace `MockAdLdapDirectoryService` with a real LDAP or Azure AD integration and would use a proper authentication protocol such as Kerberos, NTLM negotiate, or OpenID Connect (MSAL / Entra ID) to establish verified identity before any claims are trusted.
