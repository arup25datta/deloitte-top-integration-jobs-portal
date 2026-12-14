# Session and Authorization - Business Rules

**Version**: 1.0.0
**Last Updated**: 2026-04-28
**Domain**: Portal sign-out and session blocking ensure a user token is no longer trusted after logout.

---

## Business Rule Reasoning

### Logout Must Change Trust State
Signing out is not only a UI event. It changes whether a previously valid token should still be honored by the platform.

### Token Blocking Must Be Durable Enough
Blocked-session data needs to survive long enough to cover the business expectation that a recent logout takes effect across the portal experience.

### Cache Failures Should Not Cause Hard Lockout
Session blocking depends on infrastructure, but the business still needs a graceful fallback path when cache access is temporarily unavailable.

---

## Business Impacts

### Reuse After Logout
If blocked tokens are not tracked, users can continue interacting with the portal after a sign-out event that should have revoked trust.

### Overly Harsh Failure Mode
If temporary cache issues fully block all access, the portal can create unnecessary user disruption even when the business operation itself is otherwise healthy.

---

## Business Model Differences

### Sign-In Trust vs Sign-Out Revocation
Authentication grants trust. Logout explicitly removes trust for that session identifier.

### Available Cache vs Degraded Cache
When cache is healthy, blocked-session enforcement is strict. When cache is degraded, the service favors business continuity while logging operational risk.

---

**Source References**: AuthorizationService.cs, LoggedOutSessions.cs