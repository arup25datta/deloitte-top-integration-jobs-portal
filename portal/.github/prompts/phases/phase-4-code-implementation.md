---
version: 1.0
last_updated: 2026-02-10
phase: 4
name: "Phase 4 - Code Implementation"
description: "Layer-by-layer code generation following dependency order and AGENTS-first instructions"
parent: PRODUCT_ENGINEER.prompt.md
---
## Repository Context

- Repository: deloitte-top-portal
- Organization: symphonyvsts
- Project: Legal Entities and Form AP Hours (TOP)
- Architecture: .NET portal gateway with test project
- Primary example: deloitte-top-portal/Infrastructure/Services/AuthorizationService.cs
- Example classes or files: AuthorizationService, LoggedOutSessions, AuthorizationController
- Layers in scope: controllers, services, gateway, tests
- Always load: AGENTS.md, .github/copilot-instructions.md, .github/BUSINESS_RULES.md


# Phase 4: Code Implementation

> **Token Budget**: ~2,000 tokens | **Checkpoint**: After each layer batch

---

## Objectives

1. Implement changes layer by layer following dependency order
2. Use execution contract from AGENTS.md and exact patterns from .github/copilot-instructions.md
3. Apply business rules from BUSINESS_RULES.md and domain-specific rules files
4. Follow dev notes guidance (if provided)
5. Present progress after each major layer
6. **STOP** - Wait for review between layer batches

---

## Implementation Order (Strict)

Follow this dependency order - never skip or reorder:

1. **Api.Model** - DTOs (Request/Response), DataModels, ConfigurationModels
2. **Api.Common** - Constants, Enums, Helpers (if new constants needed)
3. **Database** - Tables, stored procedures, schema changes (dbo, mat)
4. **Api.Contracts** - Interfaces (IManager, IRepository)
5. **Api.Repositories** - Repository implementations, SQL queries
6. **Api.BusinessLogic/Validations** - Validation classes (ClientValidator, EngagementValidator)
7. **Api.BusinessLogic/Managers** - Business logic, managers, orchestration
8. **Functions.Common** - Configuration models (if Azure Functions affected)
9. **Functions.Repositories** - HTTP clients, external integrations (MAT, GMDM, Paradigm)
10. **Functions.BusinessLogic** - Functions-specific managers
11. **Message.Functions** - Azure Functions (Timer triggers, Service Bus triggers)
12. **Api/Controllers** - Controllers, endpoints
13. **DataAccess** - Connection management (IDbClient, ISqlDbClient) - rarely modified

---

## Code Generation Standards (Critical)

For **EVERY** file generated:

✅ **Follow execution contract** from AGENTS.md (plan/checkpoint/approval/apply)  
✅ **Use exact patterns** from layer-specific .github/copilot-instructions.md  
✅ **Use exact constants** from BUSINESS_RULES.md / domain-specific rules (never hardcode!)  
✅ **Use exact error messages** from ApiConstants.ErrorMessages (never hardcode strings!)  
✅ **Follow V1/V2 patterns** - Read api-versioning-rules.md for endpoint/stored proc placement  
✅ **Include XML documentation** on all public methods  
✅ **Add constructor validation** - Validate dependencies are not null  
✅ **Include audit fields** (where applicable): CreatedDateTime, CreatedBy, UpdatedDateTime, UpdatedBy, IsDeleted  
✅ **Reference business rules** in comments: `// V1 API: Requires DeliverableIssued = 1`  
✅ **No PII in logs** - only IDs (ClientId, EngagementId, EntityId)  
✅ **Proper exception types**: ValidationException, ApiValidationException, ArgumentNullException  
✅ **Async/await patterns**: All I/O operations must be async with CancellationToken  
✅ **Use ILogger**: Structured logging with context (CorrelationId, UserId)  

---

## Implementation Pattern Per Layer

For each layer:

### 1. Announce Layer
```
Implementing: {LAYER_NAME}
═══════════════════════════════════════════════════════════
```

### 2. Read Layer Instructions
```
Reading: AGENTS.md
Reading: {LayerPath}/.github/copilot-instructions.md
```

### 3. Generate Files

For each file in layer:
```
File: {file_path}
Purpose: {what this file does}
Action: {NEW | MODIFY}

{Generate complete file content following patterns}

✅ {Created | Modified}: {file_path}
```

### 4. Layer Summary
```
Layer Complete: {LAYER_NAME}
  Files created: {count}
  Files modified: {count}
  Lines of code: ~{estimate}
```

---

## Layer Implementation Details

### Api.Model Layer
- Create Request DTOs in `Api.Model/DTOs/Request/`
- Create Response DTOs in `Api.Model/DTOs/Response/`
- Create DataModels in `Api.Model/DataModels/` (database entity mappings)
- Naming: `{Feature}RequestModel`, `{Feature}ResponseModel`, `{Entity}Model`
- Include all properties needed for API contracts

### Database Layer
- Tables in `Database/dbo/Tables/` or `Database.Master/dbo/Tables/` (Master DB)
- Stored procedures in `Database/dbo/Stored Procedures/` (V1) or `Database/mat/Stored Procedures/` (V2)
- Use audit columns: CreatedDateTime, CreatedBy, UpdatedDateTime, UpdatedBy, IsDeleted
- V1 procedures: `[dbo].[ProcedureName]` - Master DB, requires DeliverableIssued=1
- V2 procedures: `[mat].[ProcedureNameV2]` - Container DB, no deliverable filter

### Api.Repositories Layer
- Interface: `I{Feature}Repository` in `Api.Contracts/Repositories/{domain}/`
- Implementation: `{Feature}Repository` in `Api.Repositories/{domain}/`
- Add SQL constants to `Api.Repositories/SQLQueries/SqlStatements.cs` or `SqlStatements.V2` nested class
- Use `IDbClient` for database operations (via Dapper)
- Use `IContainerDbProvider` for database routing (GetDbSource method)
- Pattern: `await _dbClient.QueryAsync<T>(SqlStatements.{ProcName}, cancellationToken, parameters)`

### Api.BusinessLogic Layer
- Interface: `I{Feature}Manager` in `Api.Contracts/Managers/{domain}/`
- Implementation: `{Feature}Manager` in `Api.BusinessLogic/Managers/{domain}/`
- Validation class: `{Feature}Validator` in `Api.BusinessLogic/Validations/` (implements `I{Feature}Validator`)
- Validate inputs using validator classes (ClientValidator, EngagementValidator)
- Call Repository for data access
- Apply business rules from business-rules/ folder
- Use structured logging with ILogger

### Api/Controllers Layer
- Controller: `{Feature}Controller` in `Api/Controllers/{domain}/`
- Route pattern: `[Route("api/[controller]")]` or `[Route("api/v2/[controller]")]` for V2
- Use `[HttpGet]`, `[HttpPost]`, `[HttpPut]`, `[HttpDelete]` attributes
- Delegate ALL logic to Manager
- Return appropriate HTTP status codes (Ok, BadRequest, NotFound, etc.)
- Use Swagger annotations: `[SwaggerResponse]`, `[SwaggerOperation]`

### Message.Functions Layer (if applicable)
- Function: `{Feature}Function` in `Message.Functions/TimerTrigger/` or `ServiceBusQueue/`
- Use `[FunctionName]` attribute
- Timer triggers: `[TimerTrigger("0 */5 * * * *")]` - CRON expression
- Service Bus triggers: `[ServiceBusTrigger("queue-name", Connection = "ServiceBusConnection")]`
- Delegate logic to Functions.BusinessLogic managers

### Functions.Repositories Layer (if external integrations)
- HTTP clients for MAT, GMDM, Paradigm integrations
- Implement in `Functions.Repositories/{System}/` (e.g., Gmdm/, Mat/)
- Use HttpClient with Polly retry policies
- Configuration from `Functions.Common/ConfigurationModels/`

---

## Progress Reporting

After implementing each major layer group, present:

```
📊 IMPLEMENTATION PROGRESS
═══════════════════════════════════════════════════════════

Completed Layers:
  ✅ Domain ({X} files)
  ✅ Database ({X} files)
  ✅ Repo ({X} files)

In Progress:
  🔄 AppManager (current)

Remaining:
  ⏳ Api
  ⏳ Tests

Summary:
  Total files: {created} created, {modified} modified
  Estimated LOC: ~{count}

═══════════════════════════════════════════════════════════

⏸️  CHECKPOINT - Review implementation so far, confirm to continue.
```

Stop after:
- Domain + Database + Repo batch
- AppManager + AC batch (if AC needed)
- Api + Functions batch (if Functions needed)
- Client batch (if frontend needed)

---

## Special Cases

### If No Database Changes
Skip Database layer, proceed to Repo with note:
```
ℹ️  Skipping Database layer - using existing tables/SPs
```

### If No Frontend Changes
Skip Client layer with note:
```
ℹ️  Skipping Client layer - backend-only changes
```

### If Defect Fix
Focus on files identified in gap analysis (Phase 2):
```
Defect Fix - Targeted Implementation:
  Modifying: {specific_files_from_gap_analysis}
```

---

## Next Phase

After all implementation layers complete:
→ **Phase 5**: Test Implementation (`phase-5-test-implementation.md`)

