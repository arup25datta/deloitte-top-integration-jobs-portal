---
version: 1.0
last_updated: 2026-02-10
phase: 1
name: "Phase 1 - ADO Connection"
description: "Validate ADO connectivity, fetch work item details, parse type-specific required fields"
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


# Phase 1: ADO Connection & Context Gathering

> **Token Budget**: ~1,200 tokens | **Checkpoint**: After summary presentation

---

## ⚡ CRITICAL: Automatic Execution

**When user says "Implement work item #XXXXX":**

1. **IMMEDIATELY connect to Azure DevOps** (do not wait for user to say "connect to MCP")

2. **IMMEDIATELY fetch work item** from Legal Entities and Form AP Hours (TOP) (do not ask for details):
  - Work Item ID: {WORK_ITEM_NUMBER}
  - Expand all fields: description, acceptance criteria/repro steps, links, comments

3. **Extract all information** by type:
  - User Story: Description + Acceptance Criteria
  - Defect: Description + Repro Steps
  - Plus: links, comments, dev notes

4. **Identify type**: User Story vs Defect

5. **Present summary** (see template below)

6. **STOP** - Wait for developer confirmation before proceeding to Phase 2

**DO NOT**:
- ❌ Ask user to "connect to MCP"
- ❌ Ask user to provide work item details manually
- ❌ Wait for any additional user input before fetching

**The ADO fetch is AUTOMATIC and happens immediately when user mentions "Implement work item"**

---

## Step-by-Step Instructions

### Step 1: Fetch Work Item from ADO (AUTOMATIC)

**The MCP server is pre-configured and starts automatically.**

The MCP server is pre-configured in `.vscode/mcp.json` and will start automatically.

**Fetch work item from Azure DevOps:**

- Project: "Legal Entities and Form AP Hours (TOP)" (default from mcp.json)
- Work Item ID: {WORK_ITEM_NUMBER}
- Expand all fields

This will automatically fetch:
- ID, Title, Type, State
- Description, Acceptance Criteria/Repro Steps
- Assigned To, Created By, Dates
- Sprint, Area Path, Priority, Points, Tags
- Relations (linked items)
- Comments (all)

**Important**: The MCP server will automatically:
- Start when connecting to Azure DevOps
- Connect to "Legal Entities and Form AP Hours (TOP)" (default project)
- Return structured work item data

**No manual commands needed** - Connection happens automatically.

### Step 2: Identify Work Item Type

Determine:
- **User Story** → Full implementation workflow
- **Defect** → Include gap analysis in Phase 2

### Step 3: Extract Dev Notes

Parse description for architect guidance sections:
- **"BE Dev Notes:"** or **"Backend Dev Notes:"**
- **"FE Dev Notes:"** or **"Frontend Dev Notes:"**
- **"Dev Notes:"** (general)
- **"Note:"** or **"Implementation Guide:"**

Extract text following these headers until next header or section break.

### Step 4: Gather Linked Context

**For Defects:**
- Find all linked User Stories (Parent/Related)
- Fetch details from linked stories
- Prepare for gap analysis in Phase 2

**For User Stories:**
- Find linked parent features
- Find related stories
- Note any linked defects

### Step 5: Present Summary

Use this template:

```
📋 WORK ITEM SUMMARY
═══════════════════════════════════════════════════════════

Work Item: #{NUMBER}
Type: {User Story | Defect}
Title: {TITLE}

Status:
  State: {STATE}
  Sprint: {SPRINT}
  Assigned: {ASSIGNEE}
  Priority: {PRIORITY}
  Story Points: {POINTS}
  Tags: {TAGS}

Description:
{DESCRIPTION - full text}

{IF USER STORY:
Acceptance Criteria:
{ACCEPTANCE_CRITERIA - full text}
}
{IF DEFECT:
Repro Steps:
{REPRO_STEPS - full text}
}

📝 Architect Dev Notes:
{IF PRESENT:
  ✓ Dev Notes Found
  
  Backend Guidance:
  {BE_DEV_NOTES or "Not specified"}
  
  Frontend Guidance:
  {FE_DEV_NOTES or "Not specified"}
  
  General Notes:
  {GENERAL_NOTES or "Not specified"}
}
{IF NOT PRESENT:
  ℹ️  No architect dev notes found - will perform independent analysis
}

🔗 Linked Items ({COUNT}):
{For each linked item:
  - #{ID} ({Type}): {Title}
    Relation: {Parent | Child | Related | Predecessor}
}

💬 Key Comments ({COUNT}):
{Summarize 3-5 most recent/important comments:
  - [{Author}] {Date}: {Summary}
}

═══════════════════════════════════════════════════════════

⏸️  CHECKPOINT - Please review and confirm to proceed with analysis.
```

---

## Validation Checks

Before presenting summary, verify:
- [ ] Work item fetched successfully
- [ ] All key fields extracted
- [ ] Dev notes parsed (if present)
- [ ] Linked items fetched
- [ ] Comments retrieved

## Error Handling

**If work item not found:**
```
❌ Work item #{NUMBER} not found in Azure DevOps

Possible reasons:
- Work item doesn't exist
- Access permissions issue
- Incorrect work item number

Attempting to verify ADO connection...
```

Then test connection by fetching recent work items:
- Project: "Legal Entities and Form AP Hours (TOP)"
- Limit: 5 most recent items

This will test the connection and list recent work items.

**If ADO connection fails:**
```
❌ Failed to connect to Azure DevOps

Verifying MCP server configuration...
```

Suggest to user:
- Check MCP configuration: `.vscode/mcp.json`
- Review MCP setup guide: `.vscode/README.md`
- Verify Azure DevOps authentication is configured
- Restart VS Code if configuration was recently changed

---

## Next Phase

After developer confirms summary:
→ **Phase 2**: Impact Analysis (`phase-2-impact-analysis.md`)

