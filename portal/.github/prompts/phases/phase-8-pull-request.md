---
version: 1.0
last_updated: 2026-02-10
phase: 8
name: "Phase 8 - Pull Request Creation"
description: "Stage, commit, push changes; create PR via ADO REST API; link work item automatically"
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


# Phase 8: Pull Request Creation

> **Token Budget**: ~2,100 tokens | **Checkpoint**: After PR creation

---

## Objectives

1. Stage and commit all changes with proper message
2. Push feature branch to origin
3. Create Pull Request with comprehensive description
4. Link PR to work item
5. Present PR summary
6. **STOP** - Handoff to team for review

---

## Step-by-Step Instructions

### Step 1: Stage Changes

```powershell
git add .
git status
```

Verify all intended files are staged.

### Step 2: Create Commit

**Commit Message Format:**

```
{TYPE} #{WORK_ITEM_NUMBER}: {Brief title}

{Detailed description:
- What was changed
- Why it was changed
- Any breaking changes or important notes
}

Acceptance Criteria:
- {AC 1}
- {AC 2}
{... all ACs}

{IF DEFECT:
Defect Details:
- Original issue: {description}
- Root cause: {cause}
- Fix applied: {fix description}
}

Business Rules Applied:
- V1/V2 API: {Master DB / Container DB routing}
- Source Types: {MAT-US/Lite/MGR constants used}
- GeoCodes: {AME/APA/EMA routing}
- Validators: {ClientValidator/EngagementValidator used}

Constants Used:
- MATDataSourceType.{ConstantName}
- GeoCodes.{ConstantName}
- ErrorMessages.{ConstantName}

Testing:
- {X} backend tests added
- All tests passing
- Code coverage: {percentage}%

Work Item: #{WORK_ITEM_NUMBER}
```

**TYPE Options:**
- `feat` - New feature (User Story)
- `fix` - Bug fix (Defect)
- `refactor` - Code refactoring
- `test` - Test additions
- `docs` - Documentation only

**Commit Command:**
```powershell
git commit -m "{commit_message}"
```

### Step 3: Push Branch

```powershell
git push origin {branch_name}
```

Confirm successful push.

### Step 4: Create Pull Request

**Use Azure DevOps REST API via PowerShell** - Do NOT prompt user to create PR manually.

**PR Title Format:**

**For User Stories:**
```
[User Story #{NUMBER}] {Title}
```

**For Defects:**
```
[Defect #{NUMBER}] {Title}
```

**Auto-create PR using Azure DevOps:**

```
Create Pull Request:
- Source branch: refs/heads/{branch_name}
- Target branch: refs/heads/develop
- Title: {PR_TITLE}
- Description: {PR_DESCRIPTION}
- Link to work item: {WORK_ITEM_NUMBER}
- Status: Ready for review (not draft)
```

**MCP server will automatically:**
- Use `AZURE_DEVOPS_PAT` environment variable
- Connect to "Legal Entities and Form AP Hours (TOP)" (default project)
- Create the PR and link it to the work item
- Return PR details (ID, URL)

**Output:**
```
✅ PR Created: https://dev.azure.com/...
PR ID: {PR_ID}
```

**Examples:**
- `[User Story #6484545] Add client hierarchy support for parent-child relationships`
- `[Defect #6514250] Fix validation error in client search by country code`

**PR Description Template:**

```markdown
## Work Item
Closes #{WORK_ITEM_NUMBER}

## Type
- [x] User Story
- [ ] Defect
- [ ] Enhancement
- [ ] Refactor

## Summary
{2-3 sentence summary of changes}

## Changes Made

### Backend
- {Change 1 with file reference}
- {Change 2 with file reference}
{... list key changes}

### Frontend {if applicable}
- {Change 1 with file reference}
- {Change 2 with file reference}

### Database {if applicable}
- New table: {table_name}
- Stored procedure: {sp_name}
- Schema changes: {description}

### API Changes {if applicable}
- [NEW] {METHOD} {route} - {purpose}
- [MODIFIED] {METHOD} {route} - {changes}
- api.definition.json updated

## Acceptance Criteria
{For each AC:}
- [x] {AC 1}
- [x] {AC 2}
{... all ACs}

{IF DEFECT:
## Defect Details

**Original Issue:**
{What was broken}

**Root Cause:**
{Why it was broken}

**Fix Applied:**
{How it was fixed}

**Verification:**
- [x] Issue reproduced with test case
- [x] Fix resolves the issue
- [x] Test case passes
- [x] No regression
}

## Business Rules Applied
- Rule #{X}: {Rule description}
  - Applied in: {file/method}
  - Validation: {how enforced}
  - Translation key: {key_used}
- Constants used: {CONSTANT_1}, {CONSTANT_2}
- Translation keys: {key_1}, {key_2}

## Testing

### Backend Tests
- Test classes: {count}
- Test methods: {count}
- Coverage: {percentage}%
- All tests: ✅ Passing

### Frontend Tests {if applicable}
- Test files: {count}
- Test cases: {count}
- Coverage: {percentage}%
- All tests: ✅ Passing

### Test Scenarios Covered
- [x] Happy path
- [x] Validation failures (business rules)
- [x] Edge cases
- [x] Error handling

## Code Quality Checklist
- [x] Follows AGENTS.md execution contract and project patterns (.github/copilot-instructions.md)
- [x] No hardcoded values (uses BUSINESS_RULES.md constants)
- [x] Proper error handling (ValidationException, ApiValidationException)
- [x] PII logging compliance (only GUIDs)
- [x] XML documentation complete
- [x] Constructor validation applied (Verify class)
- [x] Audit trail fields included
- [x] Business rule comments present (// Rule #X)
- [x] All tests passing
- [x] Build successful
- [x] Static analysis clean

{IF DEV NOTES:
## Architect Dev Notes Adherence
- [x] Backend guidance followed
- [x] Frontend guidance followed
- [x] Validated against established patterns
- [x] Conflicts resolved
}

## Breaking Changes
{Yes/No}
{If Yes: Detail breaking changes and migration path}

## Screenshots {if UI changes}
{Attach before/after screenshots}

## Review Notes
{Any special notes for reviewers:
- Areas to focus on
- Known limitations
- Future improvements planned
}

## Related Work Items
{List any related stories, defects, or dependencies}

---

**Estimated Review Time:** {Low/Medium/High}  
**Merge Target:** develop
```

### Step 5: Link PR to Work Item

Ensure linkage via:
- Commit message: `Work Item: #{NUMBER}`
- PR description: `Closes #{NUMBER}`
- Manual link in ADO (if auto-link fails)

### Step 6: Present PR Summary

```
🎉 PULL REQUEST CREATED
═══════════════════════════════════════════════════════════

PR Details:
──────────
Title: {PR_TITLE}
Branch: {branch_name} → develop
Work Item: #{NUMBER}

PR URL: {PULL_REQUEST_URL}

Status: ✅ Ready for Review

Summary:
────────
Files Changed: {count}
  Modified: {count}
  Added: {count}
  Deleted: {count}

Lines of Code:
  Added: {count}
  Removed: {count}
  Net Change: {count}

Tests:
  Backend: {count} tests
  Frontend: {count} tests (if applicable)
  All Passing: ✅

Build Status: ✅ Success

Reviewers:
──────────
{Auto-assigned reviewers or "Please assign reviewers"}

Suggested Reviewers:
- {Name} (layer expertise)
- {Name} (business domain knowledge)

Next Steps:
──────────
1. Share PR link with team
2. Address review comments as needed
3. Wait for approval
4. Merge after approval (squash merge recommended)

═══════════════════════════════════════════════════════════

⏸️  CHECKPOINT - PR created. Proceeding to final phase.
```

---

## Validation Checks

Before creating PR:
- [ ] All changes committed
- [ ] Branch pushed successfully
- [ ] PR title follows format
- [ ] PR description complete
- [ ] Work item linked
- [ ] Tests passing
- [ ] Build successful

---

## Error Handling

**If push fails:**
```
❌ Push failed: {error_message}

Common fixes:
- Pull latest develop: git pull origin develop
- Rebase if needed: git rebase develop
- Resolve conflicts if present
```

**If automated PR creation fails:**
```
❌ Automated PR creation via REST API failed: {error}

Fallback Option 1 - Try Azure CLI:
```bash
az repos pr create --repository {project} \
  --source-branch {branch_name} \
  --target-branch develop \
  --title "{PR_TITLE}" \
  --description "{PR_DESCRIPTION}" \
  --work-items {WORK_ITEM_NUMBER}
```

Fallback Option 2 - Manual creation with details:
```
1. Go to: {ADO_URL}/{PROJECT}/_git/{REPO}/pullrequestcreate
2. Source: {branch_name} → Target: develop
3. Title: {PR_TITLE}
4. Description: {Use template above}
5. Link work item: #{WORK_ITEM_NUMBER}
6. Click Create
```

Provide full PR URL for manual creation:
{ADO_URL}/{PROJECT}/_git/{REPO}/pullrequestcreate?sourceRef={branch_name}&targetRef=develop
```

---

## Next Phase

Automatically proceed:
→ **Phase 9**: Thank You & Handoff (`phase-9-thank-you.md`)

