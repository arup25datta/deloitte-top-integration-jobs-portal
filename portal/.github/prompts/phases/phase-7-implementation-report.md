---
version: 1.0
last_updated: 2026-02-05
phase: 7
name: "Phase 7 - Implementation Report"
description: "Generate report verifying acceptance criteria, list changes, validate quality, get approval"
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


# Phase 7: Implementation Report & Review

> **Token Budget**: ~2,100 tokens | **Checkpoint**: After report presentation

---

## Objectives

1. Generate comprehensive implementation report
2. Verify all acceptance criteria met
3. Document all changes made
4. Validate business rules compliance
5. Present complete summary for review
6. **STOP** - Wait for approval before creating PR

---

## Implementation Report Template

```
📝 IMPLEMENTATION REPORT
═══════════════════════════════════════════════════════════

WORK ITEM DETAILS:
──────────────────
Work Item: #{NUMBER}
Type: {User Story | Defect}
Title: {TITLE}
Branch: {branch_name}
Implementer: {developer_name}

SUMMARY:
────────
{2-3 sentence summary of what was implemented}

CHANGES MADE:
─────────────

Backend Implementation:
  
  Api.Model Layer:
    {IF CHANGES:
      ✓ [NEW] {file} - {purpose: DTO for API request/response}
      ✓ [MODIFY] {file} - {changes: added properties, updated validation}
    }
    {IF NO CHANGES: ℹ️  No changes}
  
  Database Layer:
    {IF CHANGES:
      ✓ [NEW] {table/sp} - {purpose: entity storage, business logic}
      ✓ [NEW] [dbo].[{StoredProcedureName}] (V1) - {purpose}
      ✓ [NEW] [mat].[{StoredProcedureName}V2] (V2) - {purpose}
    }
    {IF NO CHANGES: ℹ️  No changes}
  
  Api.Repositories Layer:
    {IF CHANGES:
      ✓ [NEW] I{Feature}Repository + implementation - {purpose: data access}
      ✓ [MODIFY] SqlStatements.cs - {added procedure constants}
      ✓ [NEW] {Feature}Repository - {CRUD operations, Dapper queries}
    }
    {IF NO CHANGES: ℹ️  No changes}
  
  Api.BusinessLogic Layer:
    {IF CHANGES:
      ✓ [NEW] I{Feature}Manager + implementation - {purpose: business logic}
      ✓ [NEW] {Feature}Validator - {business rules: client ID format, country code, etc.}
      ✓ [MODIFY] {file} - {changes: added validation, updated orchestration}
    }
    {IF NO CHANGES: ℹ️  No changes}
  
  Api (Controllers) Layer:
    {IF CHANGES:
      ✓ [NEW] {endpoint} - {HTTP method} api/{route}
      ✓ [MODIFY] {controller} - {changes: added action, updated routing}
      ✓ V1/V2 designation: {V1 (Master DB) | V2 (Container DB)}
    }
    {IF NO CHANGES: ℹ️  No changes}
  
  Functions Layer:
    {IF CHANGES:
      ✓ [NEW] Message.Functions/{function} - {trigger type: Timer/ServiceBus, purpose}
      ✓ [NEW] Functions.BusinessLogic/{manager} - {orchestration logic}
      ✓ [NEW] Functions.Repositories/{integration} - {MAT/GMDM/Paradigm HTTP client}
    }
    {IF NO CHANGES: ℹ️  No changes}
  
  Components:
    ✓ [NEW] {component} - {purpose}
    ✓ [NEW] {component}.module.scss - {styling}
  
  State Management:
    ✓ [NEW] {feature}.slice.js - {Redux state}
    ✓ [UPDATE] {existing_slice} - {changes}
  
  API Integration:
    ✓ [NEW] {feature}.api.js - {API client}
  
  Translations:
    ✓ [UPDATE] en.json - {new translation keys}
}

Test Implementation:
  Backend:
    ✓ {TestClass1}: {X} test cases
      - Happy path: {count}
      - Validations: {count}
      - Edge cases: {count}
    ✓ {TestClass2}: {Y} test cases
    Total: {total_backend_tests} tests
  
  {IF FRONTEND:
  Frontend:
    ✓ {ComponentTest1}: {X} test cases
    ✓ {SliceTest1}: {Y} test cases
    Total: {total_frontend_tests} tests
  }

Documentation:
  ✓ api.definition.json updated {IF API CHANGED}
  ✓ {other_docs} updated {IF APPLICABLE}

ACCEPTANCE CRITERIA VERIFICATION:
─────────────────────────────────
{For each AC from work item:}

✅ AC 1: {criteria}
   Implementation: {how it was met}
   Verified by: {test_method_name}

✅ AC 2: {criteria}
   Implementation: {how it was met}
   Verified by: {test_method_name}

{... all ACs}

{IF DEFECT:
DEFECT FIX VERIFICATION:
───────────────────────
Original Issue:
{What was broken from defect description}

Root Cause Identified:
{Why it was broken from gap analysis}

Fix Applied:
{What was changed to fix it}

Verification:
✓ Issue reproduced with test case
✓ Fix resolves the issue
✓ Test case now passes
✓ No regression in related functionality
}

BUSINESS RULES COMPLIANCE:
─────────────────────────
{For each business rule applied:}

✅ Rule: {V1 vs V2 API Decision}
   Applied in: {Controller/Manager/Repository}
   Implementation: {Master DB / Container DB}
   Stored Procedure: {[dbo].[ProcName] / [mat].[ProcNameV2]}
   Test coverage: {test_method}

✅ Rule: {Client ID Format Validation}
   Applied in: {ClientValidator}
   Formats supported: 10-digit, AA-prefix, G-prefix, P-prefix
   Error message: ErrorMessages.ClientIdInvalid
   Test coverage: {test_method}

✅ Rule: {Source Type Handling}
   Applied in: {Manager/Repository}
   Source types: 0=MAT-US, 1=Lite, 2=MGR
   Constant used: MATDataSourceType.{MATUS/MATGlobal/MGR}
   Test coverage: {test_method}

✅ Rule: {Geographic Routing}
   Applied in: {Repository}
   GeoCode: {AME/APA/EMA}
   Database routing: IContainerDbProvider.GetDbSource()
   Test coverage: {test_method}

Constants Used:
  ✓ MATDataSourceType.{ConstantName} = {value} - Used in {file}
  ✓ GeoCodes.{ConstantName} = "{value}" - Used in {file}
  ✓ ErrorMessages.{ConstantName} - Used in {file}

Validators Applied:
  ✓ ClientValidator - {validation methods used}
  ✓ EngagementValidator - {validation methods used}
  ✓ EntityValidator - {validation methods used}

CODE QUALITY VERIFICATION:
─────────────────────────
✅ Follows AGENTS.md execution contract and .github/copilot-instructions.md patterns
✅ No hardcoded values (uses constants from ApiConstants, FunctionConstants, ErrorMessages)
✅ Proper error handling (ValidationException, ApiValidationException, ArgumentNullException)
✅ PII logging compliance (only IDs logged: ClientId, EngagementId, EntityId)
✅ XML documentation complete (all public methods)
✅ Constructor validation applied (dependencies null-checked)
✅ Audit trail fields included (where applicable: CreatedDateTime, UpdatedDateTime, IsDeleted)
✅ Business rule comments present (// V1 API requires DeliverableIssued=1)
✅ Async/await patterns used (all I/O operations async with CancellationToken)
✅ V1/V2 patterns correctly implemented (Master DB vs Container DB routing)
✅ Source type constants used (MATDataSourceType.MATUS/MATGlobal/MGR)
✅ Geographic routing applied (GeoCodes.AME/APA/EMA)

{IF DEV NOTES:
ARCHITECT DEV NOTES ADHERENCE:
──────────────────────────────
Dev Notes Review:
  ✓ Backend guidance followed: {Yes/Partial with adjustments}
  ✓ Frontend guidance followed: {Yes/Partial with adjustments}
  ✓ Validated against patterns: {conflicts resolved}
  
Implementation Alignment:
{Explain how implementation followed dev notes and any adjustments made}
}

TESTING SUMMARY:
───────────────
Build Status: ✅ Success
Test Results: ✅ All {total_tests} tests passed

Backend:
  Tests: {count} passed
  Coverage: {percentage}% lines
  Duration: {time}

{IF FRONTEND:
Frontend:
  Tests: {count} passed
  Coverage: {percentage}% statements
  Duration: {time}
}

Static Analysis: ✅ Clean

FILES CHANGED:
─────────────
Modified: {count} files
Added: {count} files
Deleted: {count} files (if any)
Total Lines Changed: ~{estimate}

Detailed Changes:
  Backend: {backend_file_count} files ({backend_loc} LOC)
  Frontend: {frontend_file_count} files ({frontend_loc} LOC)
  Tests: {test_file_count} files ({test_loc} LOC)
  Docs: {doc_file_count} files

RISK ASSESSMENT:
───────────────
Breaking Changes: {Yes/No}
{IF YES: Detail breaking changes and migration path}

Database Changes: {Yes/No}
{IF YES: Migrations needed, backwards compatibility}

API Changes: {Yes/No}
{IF YES: New endpoints, modified contracts}

Dependencies: {any new dependencies added}

NEXT STEPS:
──────────
1. Review this implementation report
2. Verify acceptance criteria mapping
3. Check business rules compliance
4. Confirm code quality standards met
5. Approve to create Pull Request

═══════════════════════════════════════════════════════════

⏸️  CHECKPOINT - Review complete implementation and approve to create PR.
```

---

## Report Generation Steps

### Step 1: Gather File Changes
```powershell
git diff develop --name-status
git diff develop --stat
```

### Step 2: Map to Acceptance Criteria
- Cross-reference each AC from work item
- Identify which implementation addresses each AC
- Link to test cases that verify each AC

### Step 3: Document Business Rules
- List all business rules applied
- Show where constants were used
- Show where translation keys were used
- Reference rule numbers in code

### Step 4: Verify Code Quality
- Confirm patterns followed
- Check for hardcoded values (should be none)
- Verify exception types used correctly
- Confirm logging compliance

### Step 5: Summarize Testing
- Total test count
- Coverage percentages
- Build/test durations

---

## Validation Checks

Before presenting report:
- [ ] All ACs mapped to implementation
- [ ] All business rules documented
- [ ] All files accounted for
- [ ] Tests summarized
- [ ] Code quality verified
- [ ] For defects: Gap closure documented

---

## Next Phase

After developer approves report:
→ **Phase 8**: Pull Request Creation (`phase-8-pull-request.md`)

