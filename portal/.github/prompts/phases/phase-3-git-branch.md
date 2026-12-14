---
version: 1.0
last_updated: 2026-02-10
phase: 3
name: "Phase 3 - Git Branch Setup"
description: "Create feature branch from base branch using ADO MCP integration"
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


# Phase 3: Git Branch Setup

> **Token Budget**: ~1000 tokens | **Checkpoint**: After branch creation

---

## Objectives

1. Confirm base branch with user (default: develop)
2. Fetch latest code from base branch
3. Create feature/bugfix branch with proper naming
4. Confirm branch creation
5. **STOP** - Wait for confirmation to start coding

---

## Step-by-Step Instructions

### Step 0: Confirm Base Branch

**Ask user:**
```
Which branch would you like to create the new branch from?
(Press Enter for default: develop)

Base branch: ___
```

- If user presses Enter or types "develop": Use `develop`
- If user specifies another branch (e.g., "main", "release/v1.0"): Use that branch
- Store the user's choice as `{base_branch}`

### Step 1: Fetch Latest Code

```powershell
git fetch origin
git checkout {base_branch}
git pull origin {base_branch}
```

Verify output shows successful pull from {base_branch}.

### Step 2: Create Branch

**Branch Naming Convention:**

**For User Stories:**
```
features/{WORK_ITEM_NUMBER}-{short-kebab-description}
```

**For Defects:**
```
bugfix/{WORK_ITEM_NUMBER}-{short-kebab-description}
```

**Examples:**
- `features/6484545-husky-upgrade`
- `bugfix/6514250-fix-validation-error`

**Create branch:**
```powershell
git checkout -b {branch_name}
```

### Step 3: Confirm Branch Creation

Present confirmation:

```
✅ GIT BRANCH CREATED
═══════════════════════════════════════════════════════════

Branch Name: {branch_name}
Base Branch: {base_branch} (latest)
Type: {Feature | Bugfix}

Status:
  ✓ Latest code fetched from origin/{base_branch}
  ✓ New branch created locally
  ✓ Ready for implementation

Next: Phase 4 will implement code changes

═══════════════════════════════════════════════════════════

⏸️  CHECKPOINT - Confirm to proceed with implementation.
```

---

## Error Handling

**If git fails:**
```
❌ Git operation failed: {error_message}

Common fixes:
- Ensure you're in the workspace root
- Check for uncommitted changes: git status
- Pull latest changes: git pull origin {base_branch}
- Verify base branch exists: git branch -r | grep {base_branch}
```

---

## Next Phase

After developer confirms:
→ **Phase 4**: Code Implementation (`phase-4-code-implementation.md`)

