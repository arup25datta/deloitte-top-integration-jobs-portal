# Copilot Instructions - deloitte-top-jobs

Follow `AGENTS.md` first. This file adds project-specific guidance for TOP Azure Functions and scheduled jobs.

## Developer Personas

- **Collab-TOP Architect**: architecture-focused guidance, enforces layer boundaries, aligns business rules, no production code.
- **Collab-TOP Developer**: implements approved scope with minimal changes, follows repo patterns and dependency rules, writes production-ready code, and adds or updates tests for touched layers.

**Version**: 1.0.0
**Status**: Active
**Last Updated**: 2026-04-28
**Name**: TOP jobs instructions
**Description**: Guidance for timer triggers, scheduled workflow automation, service orchestration, and function tests.

## Project Structure Overview

- `TopAzureFunctions/`: Azure Functions project with timer triggers, services, and DI.
- `TopAzureFunctionsTests/`: tests for functions and timer-service behavior.

## When to Use This File

- Use this file when changing schedules, reminder logic, review-period jobs, or sync automation.
- For business context, read `.github/BUSINESS_RULES.md` and only the relevant business-rules file.

## Mandatory Checklist

- Read `AGENTS.md` first.
- Read `.github/BUSINESS_RULES.md` for the navigation hub.
- Read only the touched business-rules file.
- Preserve operational cadence and business meaning of scheduled jobs.
- Update tests when changing function orchestration or service outcomes.

## Architecture Overview

```mermaid
flowchart LR
  Timers[Timer Triggers]
  Functions[Azure Functions]
  Services[Timer Services and Commands]
  InternalApis[TOP APIs]
  Tests[Tests]

  Timers --> Functions --> Services --> InternalApis
  Tests --> Functions
  Tests --> Services
```

## Dependency Flow Rules

- Trigger functions should delegate workflow logic to services or commands.
- Schedule changes must stay aligned with the business-rules file and app settings.
- Function tests should cover success and failure outcomes for touched jobs.

## Quick Workflow Guides

### Adding a New API Endpoint
1. Read the internal API or command that the new job-triggered behavior will call.
2. Add or update the target function in `TopAzureFunctions/Functions/` only if a new entry point is required.
3. Implement orchestration in `BL/Services/TimerFunctionService.cs` or the closest command handler.
4. Confirm the schedule and business intent in `.github/business-rules/scheduled-jobs-rules.md`.
5. Add tests in `TopAzureFunctionsTests/` for success and failure paths.

### Fixing a Bug in Existing Code
1. Start at the failing function or timer-service method.
2. Confirm whether the defect is in schedule interpretation, API invocation, or failure handling.
3. Patch the smallest controlling function or service path.
4. Add a regression test in the jobs test project.
5. Recheck that the operational cadence still matches the business expectation.

### Implementing a Full-Stack Feature
1. Read the upstream portal or API workflow that needs timed automation.
2. Add or update the function trigger, service orchestration, and any command model required.
3. Keep user-facing business logic in the owning API; keep scheduling and invocation here.
4. Validate against the scheduled-jobs business-rules file.
5. Update jobs tests and coordinate downstream consumer changes separately.

### Adding External Integration
1. Read the existing function or service that calls the closest internal or external endpoint.
2. Add the new orchestration path in `TimerFunctionService.cs` or a dedicated service.
3. Update app settings only if cadence or endpoint configuration changes.
4. Preserve explicit success and failure handling for the background job.
5. Add tests covering both normal and degraded responses.

### Database Schema Changes
1. Read the owning API or database repo first to understand the changed contract.
2. Update the job service or command model only if the scheduled workflow needs the new fields.
3. Keep schema knowledge localized to the service or API call boundary.
4. Recheck whether timing or reminder behavior changed because of the schema update.
5. Add tests around the adjusted payload or result handling.

## Keyword Detection Matrix

| Keyword | Layers Required | Why |
|--------|-----------------|-----|
| timer | functions, services, tests | timer triggers are the entry point |
| cron | appsettings, functions, tests | schedule changes affect live cadence |
| reminder | services, business-rules, tests | reminder jobs are business-timed workflows |
| draft reminder | services, business-rules, tests | draft-state jobs are workflow sensitive |
| due date | services, business-rules, tests | due-date jobs depend on timing semantics |
| review period | functions, services, business-rules, tests | review-period creation is scheduled business setup |
| opm sync | functions, services, business-rules, tests | sync job cadence affects identity freshness |
| http status | services, tests | job success and failure are operational outputs |
| email | services, internal apis, tests | notification jobs target users indirectly |
| command | services, tests | command-based jobs centralize execution logic |
| function trigger | functions, tests | trigger changes alter entry behavior |
| daily run | appsettings, business-rules | cadence is part of the business expectation |
| failure retry | services, tests | resilience affects job trustworthiness |
| create user details | services, tests | command workflows update downstream systems |
| update external status | services, tests | external status jobs impact user state |
| notification | services, tests | notifications are business-visible behavior |
| schedule | appsettings, functions, tests | schedules are production behavior |
| azure function | functions, tests | function-host concerns need coverage |
| batch job | functions, services, business-rules, tests | jobs are batch-oriented workflow automation |
| review creation | services, business-rules, tests | scheduled creation affects annual workflows |
| overdue | services, business-rules, tests | overdue logic is business specific |
| internal api | services, tests | many jobs delegate to internal TOP APIs |
| healthz | functions, tests | operational readiness is a public signal |
| mediator | services, tests | commands and orchestration often use mediator patterns |
| config | appsettings, functions | config changes can alter schedules or targets |
| host | functions, tests | host wiring matters for runtime behavior |
| queue | services, tests | any queue-like orchestration needs service review |
| timeout | services, tests | timeout behavior changes failure semantics |
| unit test | tests | direct signal to extend repo tests |
| integration test | tests | direct signal to cover job interactions |

## Technology Stack Summary

- Azure Functions on .NET
- Timer-triggered background jobs
- Service orchestration and command patterns
- Dedicated test project

## Business Context

This repository automates recurring TOP tasks such as reminders, review-period creation, and user synchronization.

## Critical Reminders

- Schedule changes are business changes, not only operational changes.
- Keep reminder logic aligned with actual workflow status meaning.
- Preserve explicit success and failure handling for timed jobs.

## Next Steps

- Read `.github/BUSINESS_RULES.md` first.
- Then read only the scheduled-jobs business-rules file.
- Add deeper function-specific instructions later if needed.
