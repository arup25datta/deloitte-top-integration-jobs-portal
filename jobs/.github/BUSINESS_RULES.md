# Business Rules - deloitte-top-jobs

**Version**: 1.0.0
**Last Updated**: 2026-04-28
**Purpose**: Domain and business knowledge navigation hub

---

## When to Use This File

**USE FOR**: Finding job-scheduling business rules before changing timer-driven workflows.
**DO NOT USE FOR**: Function wiring, Azure configuration, or host setup.

---

## Domain Business Rules

| Domain | File | Business Context |
|--------|------|------------------|
| **Scheduled Workflow Jobs** | `business-rules/scheduled-jobs-rules.md` | Reminder and sync timing |

---

## High-Level Business Context

**Domain**: Azure Functions automate recurring operational tasks for reminders, review-period creation, and cross-system synchronization.

**Core Entities**: timer schedules, reminder notifications, review periods, OPM user sync jobs.

**Key Constraints**: recurring jobs must align to operational cadence, reminders must target the correct business state, sync jobs must remain recoverable.

---

**For Details**: Read the specific domain file above.
**For Technical Limits**: Search function triggers, services, and app settings.