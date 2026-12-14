---
agent : Collab-TOP Developer
description: "Complete dev workflow from ADO work item to PR creation with automated MCP integration"
---

**Version**: 2.0  
**Last Updated**: 2026-02-10  
**Workflow Type**: Development

# Product Engineer - Development Workflow

## 🎯 Usage

```
/PRODUCT_ENGINEER Implement work item #123456
```

Optional context:
```
/PRODUCT_ENGINEER Implement work item #123456
Additional focus: [specific requirements]
```
## Repository Context

- Repository: deloitte-top-portal
- Organization: symphonyvsts
- Project: Legal Entities and Form AP Hours (TOP)
- Domain: Legal Entities and Form AP Hours (TOP)
- Architecture: .NET portal gateway with test project
- Primary solution or project: deloitte-top-portal/deloitte-top-portal.sln
- Primary implementation example: deloitte-top-portal/Infrastructure/Services/AuthorizationService.cs
- Key examples: AuthorizationService, LoggedOutSessions, AuthorizationController
- Primary test or verification surface: deloitte-top-portal-tests
- Key layers: controllers, services, gateway, tests
## Workflow Phases

This workflow executes in **9 phases** with human checkpoints:

| Phase | Description | Checkpoint |
|-------|-------------|------------|
| 1 | ADO Connection & Context | After summary |
| 2 | Impact Analysis | Before coding |
| 3 | Git Branch Setup | After approval |
| 4 | Code Implementation | After each layer |
| 5 | Test Implementation | After tests |
| 6 | Build & Validation | After build |
| 7 | Implementation Report | Before PR |
| 8 | Pull Request | After PR |
| 9 | Thank You | Complete |

**Detailed instructions**: See modular prompt files in `.github/prompts/phases/`

---

## 🔄 Phase Execution Pattern

**CRITICAL: When user says "Implement work item #XXXXX"**

**Copilot MUST immediately:**
1. ✅ Activate ADO tools (no prompt to user)
2. ✅ Fetch work item from ADO automatically
3. ✅ Present summary from phase 1
4. ⏸️ STOP - Wait for user confirmation

**Then for subsequent phases:**
1. Read current phase instructions from `.github/prompts/phases/phase-{N}.md`
2. Execute that phase
3. Stop at checkpoint for human review
4. Move to next phase on user confirmation

**Example Flow:**
```
User: "Implement work item #6484545"

Copilot: 
  → AUTOMATICALLY activates ADO MCP tools
  → AUTOMATICALLY fetches work item #6484545
  → Reads: phase-1-ado-connection.md for summary format
  → Presents comprehensive work item summary
  → STOP - Waits for user confirmation
  
User: "Looks good, proceed" or "proceed to phase 2"

Copilot:
  → Reads: phase-2-impact-analysis.md
  → Analyzes layers, patterns, business rules
  → Presents detailed analysis report
  → STOP - Waits for confirmation
  
User: "approved" or "continue"

Copilot:
  → Reads: phase-3-git-branch.md
  → Creates feature branch
  → STOP - Waits for confirmation

... and so on through all 9 phases
```

---

## 🛠️ Key References (Always Load These)

**Core Files** (small, load in context):
- `AGENTS.md` - Canonical cross-agent execution contract and approval flow
- `.github/copilot-instructions.md` - Project-specific guidance + architecture patterns
- `.github/BUSINESS_RULES.md` - Validation rules & constants (navigation hub)

**On-Demand References** (read when needed):
- Layer-specific instructions: `{LayerName}/.github/copilot-instructions.md`
- Domain business rules: `.github/business-rules/[domain]-rules.md`
- Phase instructions: `.github/prompts/phases/phase-{N}.md`

---

## 📝 Quick Decision Tree

**Work Item Type?**
- User Story → Full workflow (all phases)
- Defect → Include gap analysis (phase 2 extended)

**Dev Notes Present?**
- Yes → Extract & validate in phase 2
- No → Independent analysis in phase 2

**Layers Affected?**
- Backend only → Skip frontend (phase 4)
- Frontend only → Skip backend (phase 4)  
- Full stack → All layers (phase 4)

---

## 🎯 Critical Rules (Memorize)

1. **Always read documentation first** - AGENTS.md, .github/copilot-instructions.md & BUSINESS_RULES.md
2. **Stop at checkpoints** - Wait for human confirmation
3. **One phase at a time** - Don't rush ahead
4. **Use exact constants** - Never hardcode values
5. **Follow patterns** - Don't invent new approaches
6. **Tests are mandatory** - No exceptions
7. **Load phase instructions on-demand** - Don't preload all phases

---

## 📂 File Structure

```
.github/
  prompts/
    PRODUCT_ENGINEER.prompt.md (this file - quick reference)
    phases/
      phase-1-ado-connection.md
      phase-2-impact-analysis.md
      phase-3-git-branch.md
      phase-4-code-implementation.md
      phase-5-test-implementation.md
      phase-6-build-validation.md
      phase-7-implementation-report.md
      phase-8-pull-request.md
      phase-9-thank-you.md
```

---

## 🚀 Start Workflow

When user says: `"/PRODUCT_ENGINEER Implement work item #{NUMBER}"` or `"Implement work item #{NUMBER}"`

**AUTOMATIC EXECUTION (No user prompt needed):**
```
1. Connect to Azure DevOps and fetch work item from Legal Entities and Form AP Hours (TOP)
2. Parse work item details (description, acceptance criteria, comments, linked items)
3. Read phase-1-ado-connection.md for summary template
4. Present comprehensive work item summary per phase 1 template
5. STOP and wait for user confirmation to proceed
```

**DO NOT**:
- Ask user to connect to MCP manually
- Ask user to provide work item details manually
- Wait for additional commands before fetching work item

**The ADO connection is AUTOMATIC** when user mentions "Implement work item"

---

**Version**: 2.0  
**Optimized for**: GitHub Copilot with context window management  
**Token Budget**: ~1,500 tokens per phase (manageable)

