# Business Rules - deloitte-top-portal

**Version**: 1.0.0
**Last Updated**: 2026-04-28
**Purpose**: Domain and business knowledge navigation hub

---

## When to Use This File

**USE FOR**: Finding portal business rules around authorization and session blocking.
**DO NOT USE FOR**: Gateway configuration or Ocelot implementation details.

---

## Domain Business Rules

| Domain | File | Business Context |
|--------|------|------------------|
| **Session and Authorization** | `business-rules/session-authorization-rules.md` | Sign-out and blocked tokens |

---

## High-Level Business Context

**Domain**: Portal services enforce safe sign-out behavior and protect the system from continued use of tokens that should no longer be accepted.

**Core Entities**: user claims, token identifiers, blocked sessions, authorization checks.

**Key Constraints**: sign-out must block future token reuse, cache failures should degrade safely, authorization behavior must remain consistent for all callers.

---

**For Details**: Read the specific domain file above.
**For Technical Limits**: Search authorization services and session-cache components.