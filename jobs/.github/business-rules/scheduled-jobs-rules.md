# Scheduled Workflow Jobs - Business Rules

**Version**: 1.0.0
**Last Updated**: 2026-04-28
**Domain**: Scheduled jobs enforce recurring business cadence for reminders, review setup, and user-data synchronization.

---

## Business Rule Reasoning

### Time-Based Actions Are Part of Workflow Governance
Some TOP steps happen because time has passed, not because a user clicked an action. Reminder and creation jobs are therefore part of the business process itself.

### Notifications Must Match State
Reminder jobs only add value when they target records that are actually overdue, still draft, or still pending action.

### Operational Automation Must Be Repeatable
These jobs are expected to run on a consistent cadence so business users can rely on the platform to prompt or prepare the next workflow stage.

---

## Business Impacts

### Missed Reminder Windows
If timer jobs drift or fail silently, users miss critical due-date nudges and stale work remains hidden.

### Premature or Late Record Creation
If review-period or sync jobs run at the wrong time, downstream teams see missing or duplicated operational context.

---

## Business Model Differences

### Reminder Jobs vs Data Maintenance Jobs
Reminder jobs influence user action timing. Sync and review-creation jobs maintain the data foundation that later workflows depend on.

---

**Source References**: FunctionTimerTrigger.cs, TimerFunctionService.cs, appsettings.json