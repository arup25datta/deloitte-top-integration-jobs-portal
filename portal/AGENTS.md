# AI Agent Instructions (Portable)

**Version**: 1.0.0
**Status**: Active
**Last Updated**: 2026-04-28
**Scope**: Canonical, tool-neutral instructions for AI coding assistants

## Purpose

This file defines canonical, tool-agnostic rules for AI coding agents in this repository, including approval-gated execution, architecture and business-rule compliance, and instruction precedence.

## Applicability

- Apply these rules for code generation, code modification, refactoring, and test changes.
- For general Q&A or documentation-only requests, answer directly without forcing code workflows.

## Execution Contract (Human-Gated)

1. Plan: summarize affected layers or files and the proposed approach.
2. Checkpoint: share the proposed edits before changing files when the workflow requires approval.
3. Wait for approval: do not apply edits until explicit user approval.
4. Apply: implement only the approved scope.
5. Pause: if approval is not given, wait.

## Repo-Specific Guidance Source

- `.github/copilot-instructions.md`
- Layer-specific instruction files in each project
- `.github/BUSINESS_RULES.md` and only relevant domain rule files

## Conflict Resolution

1. System, developer, and tool runtime policies
2. `AGENTS.md`
3. Tool-specific instruction files

## Portability Notes

- Keep this file tool-agnostic and stable.
- Keep tool-specific files for formatting and tooling details, not as the source of cross-agent policy.