# Copilot Instructions - deloitte-top-portal

Follow `AGENTS.md` first. This file adds project-specific guidance for the TOP portal gateway and authorization behavior.

## Developer Personas

- **Collab-TOP Architect**: architecture-focused guidance, enforces layer boundaries, aligns business rules, no production code.
- **Collab-TOP Developer**: implements approved scope with minimal changes, follows repo patterns and dependency rules, writes production-ready code, and adds or updates tests for touched layers.

**Version**: 1.0.0
**Status**: Active
**Last Updated**: 2026-04-28
**Name**: TOP portal instructions
**Description**: Guidance for authorization, blocked-session behavior, gateway services, and portal tests.

## Project Structure Overview

- `deloitte-top-portal/Infrastructure/Controllers/`: authorization and policy controllers.
- `deloitte-top-portal/Infrastructure/Services/`: authorization and blocked-session services.
- `deloitte-top-portal/Infrastructure/OcelotFramework/`: gateway configuration and pipeline helpers.
- `deloitte-top-portal-tests/`: tests for controllers, services, and gateway wiring.

## When to Use This File

- Use this file when changing sign-out, authorization, blocked-session logic, or portal gateway behavior.
- For business context, read `.github/BUSINESS_RULES.md` and only the relevant business-rules file.

## Mandatory Checklist

- Read `AGENTS.md` first.
- Read `.github/BUSINESS_RULES.md` for the navigation hub.
- Read only the touched business-rules file.
- Preserve logout and token-blocking semantics.
- Update tests when controller, service, or pipeline behavior changes.

## Architecture Overview

```mermaid
flowchart LR
  Clients[Portal Clients]
  Controllers[Controllers]
  Services[Authorization and Session Services]
  Cache[Blocked Session Cache]
  Gateway[Ocelot Framework]
  Tests[Tests]

  Clients --> Controllers --> Services --> Cache
  Clients --> Gateway
  Tests --> Controllers
  Tests --> Services
```

## Dependency Flow Rules

- Controllers should delegate sign-out and authorization behavior to services.
- Session-blocking logic should remain centralized in the blocked-session service.
- Gateway configuration changes should not silently weaken authorization expectations.

## Quick Workflow Guides

### Adding a New API Endpoint
1. Read the target controller under `Infrastructure/Controllers/` and the closest service under `Infrastructure/Services/`.
2. Add or update the controller route only after the service responsibility is clear.
3. Modify layers in this order: controller, service, gateway or DI wiring if needed, tests.
4. Read `.github/business-rules/session-authorization-rules.md` if the endpoint touches logout, token trust, or permissions.
5. Add or update controller and service tests in `deloitte-top-portal-tests/`.

### Fixing a Bug in Existing Code
1. Start at the failing controller, authorization service, or blocked-session cache path.
2. Confirm whether the defect is claim extraction, blocklist update, cache fallback, or gateway behavior.
3. Patch the smallest controlling service or controller path.
4. Preserve safe degraded behavior when cache access fails.
5. Add a regression test covering the failure or edge case.

### Implementing a Full-Stack Feature
1. Read the portal-web caller and the intended gateway or authorization surface here.
2. Add the controller or service behavior needed by the UI while keeping token-trust logic centralized.
3. Update gateway configuration only if routing behavior truly changes.
4. Validate against the session-authorization business-rules file.
5. Update portal tests and coordinate the frontend changes separately.

### Adding External Integration
1. Read the gateway and service path that will coordinate with the external or upstream auth-related dependency.
2. Implement orchestration in services rather than embedding logic in controllers.
3. Keep route and pipeline changes minimal and explicit.
4. Recheck cache and logout semantics after the integration change.
5. Add tests for both normal and degraded behavior.

### Database Schema Changes
1. Read the owning backend service or cache contract first, since this repo is not schema-first.
2. Update service assumptions only if authorization or session logic consumes the new fields.
3. Keep schema-awareness localized to the boundary where the data enters the portal.
4. Revisit the business-rules file if the change affects session trust or revocation meaning.
5. Add tests around the adjusted service behavior.

## Keyword Detection Matrix

| Keyword | Layers Required | Why |
|--------|-----------------|-----|
| authorization | controllers, services, tests | authorization is a public behavior surface |
| sign out | controllers, services, business-rules, tests | logout changes trust state |
| blocked token | services, cache, business-rules, tests | blocked-session behavior is the core rule |
| logged out session | services, cache, tests | session blacklist logic lives in services |
| policy | controllers, tests | policy endpoints are public contract surfaces |
| ocelot | gateway, tests | gateway behavior influences request flow |
| gateway | gateway, tests | routing and auth behavior meet here |
| cache | services, tests | blocked-session enforcement depends on cache access |
| redis | services, tests | cache provider behavior affects logout semantics |
| user claim | controllers, services, tests | claim lookup drives blocked-session updates |
| uti | services, tests | token unique identifier is the blocklist key |
| token | controllers, services, business-rules, tests | token handling affects trust state |
| session | services, cache, business-rules, tests | session rules are business-significant |
| revoke | services, business-rules, tests | revocation intent must stay explicit |
| permission | controllers, services, tests | permission behavior is user-facing |
| health | program, tests | portal readiness is an operational contract |
| route | controllers, gateway, tests | route changes affect request handling |
| pipeline | gateway, tests | pipeline behavior can change auth posture |
| blacklist | services, cache, business-rules, tests | blocklisting is the key workflow rule |
| logout | controllers, services, business-rules, tests | logout is more than UI navigation |
| cache miss | services, tests | degraded cache behavior affects continuity |
| cache failure | services, business-rules, tests | failure mode should degrade safely |
| controller | controllers, tests | endpoint behavior needs coverage |
| service | services, tests | business logic lives in services |
| middleware | gateway, tests | middleware-like behavior belongs in gateway layers |
| claims principal | controllers, services, tests | identity-driven behavior relies on claims |
| warning log | services, tests | degraded paths should remain observable |
| unit test | tests | direct signal to extend repo tests |
| integration test | tests | direct signal to cover cross-layer portal behavior |
| route auth | controllers, gateway, tests | route and auth concerns often change together |

## Technology Stack Summary

- .NET portal and gateway service
- Authorization and blocked-session services
- Ocelot-based gateway helpers
- Dedicated test project

## Business Context

This repository protects the TOP portal boundary by controlling authorization flow and post-logout token trust.

## Critical Reminders

- Do not weaken blocked-session semantics to mask cache or gateway issues.
- Keep logout behavior explicit and centralized.
- Treat gateway changes as potentially security-relevant.

## Next Steps

- Read `.github/BUSINESS_RULES.md` first.
- Then read only the session-authorization business-rules file.
- Add deeper gateway-specific instructions later if needed.
