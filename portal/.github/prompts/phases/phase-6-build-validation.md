---
version: 1.0
last_updated: 2026-02-10
phase: 6
name: "Phase 6 - Build & Validation"
description: "Build backend/frontend, run tests, validate compilation, fix errors iteratively"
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


# Phase 6: Build & Validation

> **Token Budget**: ~1,100 tokens | **Checkpoint**: After build & test results

---

## Objectives

1. Build backend solution
2. Run all unit tests
3. Run static analysis (lint, format)
4. Present comprehensive build & test report
5. **STOP** - Wait for review before proceeding

---

## Build & Test Commands

### Backend Build

```powershell
dotnet build deloitte-top-portal/deloitte-top-portal.sln --configuration Release
```

### Backend Tests

**Run all unit tests:**
```powershell
dotnet test deloitte-top-portal/deloitte-top-portal.sln --logger "console;verbosity=detailed" --collect:"XPlat Code Coverage"
```

**Run specific test project:**
```powershell
# Portal tests
dotnet test deloitte-top-portal-tests/deloitte-top-portal-tests.csproj
```

### Static Analysis

**Format check:**
```powershell
dotnet format deloitte-top-portal/deloitte-top-portal.sln --verify-no-changes
```

---

## Build & Test Report Template

Present results after all commands complete:

```
🔨 BUILD & TEST REPORT
═══════════════════════════════════════════════════════════

BACKEND BUILD:
──────────────
Status: {✅ Success | ❌ Failed}
Solution or primary build target: deloitte-top-portal/deloitte-top-portal.sln
Configuration: Release
Warnings: {count}
Errors: {count}

{IF ERRORS:
  Build Errors:
  - {project}: {error_message}
  - {project}: {error_message}
}

BACKEND TESTS:
─────────────
Status: {✅ All Passed | ⚠️ Some Failed | ❌ Failed}
Total Tests: {count}
Passed: {count}
Failed: {count}
Skipped: {count}
Duration: {time}

{IF FAILED TESTS:
  Failed Tests:
  - {TestClass}.{TestMethod}: {failure_reason}
  - {TestClass}.{TestMethod}: {failure_reason}
}

Test Projects:
  ✅ Primary repo tests: {passed}/{total}
  ✅ Additional targeted tests: {passed}/{total}
  ✅ Consumer or downstream verification: {passed}/{total}
  ✅ Optional secondary verification: {passed}/{total}

Code Coverage:
Overall: {coverage%}
  - Primary changed layer: {coverage%}
  - Secondary changed layer: {coverage%}
  - Additional impacted layer: {coverage%}
  - Optional impacted layer: {coverage%}

{IF FAILED:
  Failed Tests:
  - {test_class}.{test_method}: {failure_reason}
}

Code Coverage:
  Line Coverage: {percentage}%
  Branch Coverage: {percentage}%

{IF FRONTEND APPLICABLE:
FRONTEND BUILD:
──────────────
Status: {✅ Success | ❌ Failed}
Bundle Size: {size} MB
Warnings: {count}
Errors: {count}

FRONTEND TESTS:
──────────────
Status: {✅ All Passed | ⚠️ Some Failed | ❌ Failed}
Total Tests: {count}
Passed: {count}
Failed: {count}
Duration: {time}

Code Coverage:
  Statements: {percentage}%
  Branches: {percentage}%
  Functions: {percentage}%
  Lines: {percentage}%

{IF FAILED:
  Failed Tests:
  - {test_suite} > {test_name}: {failure_reason}
}
}

STATIC ANALYSIS:
───────────────
Backend Format Check: {✅ Passed | ❌ Failed}
Frontend Lint: {✅ Passed | ❌ Failed}

{IF LINT ERRORS:
  Lint Issues:
  - {file}: {issue}
}

OVERALL STATUS:
──────────────
{IF ALL SUCCESS:
  ✅ BUILD SUCCESSFUL
  ✅ ALL TESTS PASSED
  ✅ CODE QUALITY CHECKS PASSED
  
  Ready to proceed with implementation report!
}

{IF ANY FAILURES:
  ❌ ISSUES FOUND
  
  Action Required:
  - Fix build errors: {list}
  - Fix failed tests: {list}
  - Fix lint issues: {list}
  
  Please review and fix issues before proceeding.
}

═══════════════════════════════════════════════════════════

{IF SUCCESS:
  ⏸️  CHECKPOINT - Review results, confirm to generate implementation report.
}
{IF FAILURE:
  ⏸️  CHECKPOINT - Fix issues above, then rerun Phase 6.
}
```

---

## Error Handling

**If build fails:**
1. Present error details
2. Suggest fixes based on error type
3. Don't proceed to next phase
4. Wait for developer to fix and rerun

**If tests fail:**
1. Show which tests failed
2. Show failure reasons
3. Suggest potential causes
4. Don't proceed until tests pass

**If lint fails:**
1. List lint errors by file
2. Suggest auto-fix if available
3. Wait for fixes

---

## Success Criteria

All must pass to proceed:
- [ ] Backend build: Success
- [ ] Backend tests: All passed
- [ ] Frontend build: Success (if applicable)
- [ ] Frontend tests: All passed (if applicable)
- [ ] Static analysis: Clean

---

## Next Phase

After all validations pass and developer confirms:
→ **Phase 7**: Implementation Report (`phase-7-implementation-report.md`)

