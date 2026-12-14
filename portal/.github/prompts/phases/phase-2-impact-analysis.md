---
version: 1.0
last_updated: 2026-02-10
phase: 2
name: "Phase 2 - Impact Analysis"
description: "Read documentation, validate dev notes, detect affected layers, analyze file changes"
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


# Phase 2: Comprehensive Impact Analysis

> **Token Budget**: ~2,500 tokens | **Checkpoint**: After analysis report

---

## Objectives

1. Read mandatory project documentation
2. Review & validate dev notes (if present)
3. Detect affected layers
4. Search for similar implementations
5. Apply business rules
6. Perform gap analysis (for defects)
7. Present detailed analysis report
8. **STOP** - Wait for developer approval to code

---

## Step-by-Step Instructions

### Step 1: Read Core Documentation (Parallel)

**Mandatory reads:**
```
Read: AGENTS.md (execution contract, approval checkpoints, portability rules)
Read: .github/copilot-instructions.md (sections: Architecture, Layer Dependencies, Coding Standards)
Read: .github/BUSINESS_RULES.md (navigation hub, high-level context)
```

**Domain-specific reads** (based on affected features):
```
Read: .github/business-rules/[domain]-rules.md (e.g., client-rules.md, engagement-rules.md, api-versioning-rules.md)
```

Focus areas:
- Layer dependency rules
- Constructor validation patterns
- Business validation patterns (ClientValidator, EngagementValidator)
- Domain-specific validation limits
- Required constants (never hardcode!)
- V1 vs V2 API patterns (Master DB vs Container DB)
- Source type handling (MAT-US, Lite, MGR)
- Geographic routing (GeoCode: AME, APA, EMA)
- Database routing (ContainerMapping logic)

### Step 2: Review Dev Notes (If Present)

If architect dev notes were found in Phase 1:

**Validate against patterns:**
- Does suggested approach align with AGENTS.md and .github/copilot-instructions.md?
- Are suggested libraries/tools already in use?
- Any conflicts with established patterns?

**Validate against business rules:**
- Do notes mention any business rule numbers?
- Are constants referenced correctly?
- Translation keys aligned?

**Document validation result:**
```
Dev Notes Validation:
✓ Aligned with patterns: {Yes/Partial/No - explain}
✓ Aligned with business rules: {Yes/Partial/No - explain}
✗ Conflicts found: {List any conflicts}

Decision: {How dev notes will inform approach + what adjustments needed}
```

### Step 3: Layer Detection

Based on work item requirements, identify ALL affected layers:

**Detection keywords → Layers:**
- "endpoint/API/controller" → Api (Controller) + Api.BusinessLogic (Manager) + Api.Repositories + Tests
- "feature/implement" → Api.Model (DTO) + Database + Api.Repositories + Api.BusinessLogic + Api (Controller) + Tests
- "validation/business rule" → Api.BusinessLogic (Validation) + Tests
- "stored procedure/SQL/table" → Database + Api.Repositories + Tests
- "external system/HTTP" → Functions.Repositories (HTTP client) + Functions.BusinessLogic + Tests
- "service bus/queue" → Message.Functions (Trigger) + Functions.BusinessLogic + Tests
- "MAT sync/GMDM integration" → Functions.Repositories + Functions.BusinessLogic + Message.Functions + Tests
- "DTO/entity/model" → Api.Model (DTOs, DataModels) + Tests
- "background job/function/timer" → Message.Functions + Functions.BusinessLogic + Tests
- "delete/remove" → Api.BusinessLogic + Api.Repositories + Database + Api (Controller) + Tests
- "V2 endpoint" → Api/Controllers/V2 + Api.BusinessLogic/Global/V2 + Api.Repositories + Database (mat schema) + Tests
- "database routing/container mapping" → Api.Repositories (IContainerDbProvider) + Tests

**Always include**: Tests

### Step 4: Pattern Search

Search for similar implementations:
```
@workspace Find similar implementation for {feature_name}
@workspace Search for {entity_name} in {layer_name}
```

Example:
```
@workspace Find client validation patterns
@workspace Search for ClientManager implementation
@workspace Find engagement repository patterns
@workspace Search for V2 API endpoints
```

Identify:
- Existing patterns for this entity (Client, Engagement, Entity)
- Similar validation logic (ClientValidator, EngagementValidator)
- Test patterns to follow
- V1 vs V2 stored procedure patterns

### Step 5: Business Rules Application

From BUSINESS_RULES.md, identify applicable rules:

**Extract:**
- Rule numbers (e.g., "V1 APIs require DeliverableIssued = 1")
- Required constants (e.g., `MATDataSourceType.MATUS = 0`, `GeoCodes.AME`)
- Error messages (e.g., `ErrorMessages.CountryCodeInvalid`)
- Client ID format rules (10-digit, AA-prefix, G-prefix, P-prefix)
- Source type validation (0=MAT-US, 1=Lite, 2=MGR)
- Geographic routing logic (ContainerMapping)

**Document:**
```
Business Rules Applied:
- Rule: {V1 vs V2 API selection}
  → Applies to: {endpoint placement, stored procedure selection}
  → Validation: {DeliverableIssued flag check, Lite inclusion/exclusion}
  → Implementation: {Use Master DB or Container DB}

Constants Required:
- {CONSTANT_NAME} = {value} - {usage}
  Example: MATDataSourceType.MATUS = 0 (MAT-US source)
  Example: GeoCodes.AME = "AME" (Americas region)

Error Messages:
- ErrorMessages.{key} - {when to use}
  Example: ErrorMessages.CountryCodeInvalid - "CountryCode must be exactly 2 characters long."
```

### Step 6: Gap Analysis (Defects Only)

**For defects, perform detailed gap analysis:**

**Step 6.1**: Read linked User Story acceptance criteria
```
From linked story #{STORY_ID}:
Expected behavior: {What AC says should happen}
```

**Step 6.2**: Analyze defect description
```
From defect #{DEFECT_ID}:
Actual behavior: {What actually happens}
```

**Step 6.3**: Identify the gap
```
Gap Analysis:
Expected: {Expected behavior}
Delivered: {Actual behavior}
Missing/Incorrect: {Specific gap}
Root Cause: {Why gap exists - logic error, missing validation, etc.}
```

**Step 6.4**: Define fix strategy
```
Fix Strategy:
1. {What needs to be added/changed}
2. {Which layer(s) need updates}
3. {How to prevent regression}
```

### Step 7: Present Analysis Report

Use this template:

```
🔍 IMPACT ANALYSIS REPORT
═══════════════════════════════════════════════════════════

Work Item: #{NUMBER} - {TYPE}
Title: {TITLE}

ARCHITECT DEV NOTES REVIEW:
───────────────────────────
{IF DEV NOTES PRESENT:
  Dev Notes Found: ✓ Yes
  
  Backend Guidance:
  {BE_DEV_NOTES or "Not specified"}
  
  Frontend Guidance:
  {FE_DEV_NOTES or "Not specified"}
  
  Validation Status:
  ✓ Aligned with project patterns: {Yes/Partial/No - explain}
  ✓ Aligned with business rules: {Yes/Partial/No - explain}
  ✗ Conflicts: {None or list conflicts}
  
  Analysis Decision:
  {How dev notes informed approach, what was validated, adjustments made}
}
{IF NO DEV NOTES:
  Dev Notes Found: ℹ️  No
  Analysis Basis: Project patterns, business rules, similar implementations
}

SCOPE ASSESSMENT:
─────────────────
Affected Layers:
✓ {Layer 1} - {Why: new endpoint, validation, etc.}
✓ {Layer 2} - {Why}
{List all affected layers}

TECHNICAL APPROACH:
──────────────────
{IF DEV NOTES: Based on architect guidance + validation:}
{IF NO DEV NOTES: Based on independent analysis:}

1. {High-level step 1}
2. {High-level step 2}
3. {High-level step 3}
...

BUSINESS RULES APPLIED:
──────────────────────
Rule #{X}: {Rule name}
  → Applies to: {specific part}
  → Validation: {how validated}
  → Translation key: {key}

Constants Required:
  - {CONSTANT_NAME} = {value} ({usage})

Translation Keys:
  - {key} - {when used}

FILES TO BE MODIFIED/CREATED:
────────────────────────────
Backend:
  Domain:
    - [NEW] {file_path} - {purpose}
  Database:
    - [NEW] {file_path} - {purpose}
  Repo:
    - [MODIFY] {file_path} - {changes}
  AppManager:
    - [NEW] {file_path} - {purpose}
  Api:
    - [MODIFY] {file_path} - {changes}
  Tests:
    - [NEW] {file_path} - {test coverage}

{IF FRONTEND AFFECTED:
Frontend:
  Components:
    - [NEW] {file_path} - {purpose}
  State:
    - [MODIFY] {file_path} - {changes}
  Tests:
    - [NEW] {file_path} - {test coverage}
}

DATABASE CHANGES:
─────────────────
{IF APPLICABLE:
  - New table: {schema.table_name}
    Columns: {key columns}
  - Stored procedure: {sp_name}
    Purpose: {what it does}
  - Schema changes: {details}
}
{IF NOT: No database changes required}

API CHANGES:
────────────
{IF APPLICABLE:
  - [NEW] {METHOD} {route} - {purpose}
  - [MODIFY] {METHOD} {route} - {changes}
  - Breaking changes: {Yes/No} - {details if yes}
  - api.definition.json: Update required
}
{IF NOT: No API changes}

{FOR DEFECTS ONLY:
DEFECT GAP ANALYSIS:
────────────────────
Original User Story: #{STORY_ID}

Expected Behavior:
{What the AC required}

Actual Behavior:
{What was delivered}

Gap Identified:
{Missing or incorrect implementation}

Root Cause:
{Why the gap exists - logic error, missing validation, edge case, etc.}

Fix Strategy:
1. {Fix step 1}
2. {Fix step 2}
...
}

SIMILAR IMPLEMENTATIONS:
───────────────────────
Found patterns:
- {File/Feature 1}: {How it's similar, what to reuse}
- {File/Feature 2}: {How it's similar, what to reuse}

EFFORT ESTIMATE:
───────────────
Complexity: {Low | Medium | High}
Estimated Changes:
  - Files: {count}
  - New code: ~{LOC estimate}
  - Test cases: ~{count}
Duration: {estimate in hours/days}

RISKS & DEPENDENCIES:
────────────────────
Risks:
  - {Risk 1} → Mitigation: {how to mitigate}

Dependencies:
  - {Dependency 1} → Status: {blocked/ready/in-progress}

IMPLEMENTATION PLAN:
───────────────────
Phase 4 will implement in this order:
1. {Step 1 - e.g., "Create DTO in Domain layer"}
2. {Step 2 - e.g., "Add table/SP in Database layer"}
3. {Step 3 - e.g., "Implement repository"}
...

═══════════════════════════════════════════════════════════

⏸️  CHECKPOINT - Review analysis and confirm to proceed with implementation.
```

---

## Validation Checks

Before presenting report, verify:
- [ ] Documentation read (AGENTS.md, .github/copilot-instructions.md, BUSINESS_RULES.md)
- [ ] Dev notes validated (if present)
- [ ] All affected layers identified
- [ ] Business rules extracted
- [ ] Similar patterns searched
- [ ] Gap analysis complete (for defects)
- [ ] Implementation plan clear

---

## Next Phase

After developer approves analysis:
→ **Phase 3**: Git Branch Setup (`phase-3-git-branch.md`)

