---
version: 1.0
last_updated: 2026-02-05
phase: 9
name: "Phase 9 - Thank You & Handoff"
description: "Summarize workflow completion, provide final checklist, thank user, cleanup context"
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


# Phase 9: Thank You & Handoff

> **Token Budget**: ~1,500 tokens | **Final Phase**: Workflow complete

---

## Objectives

1. Summarize entire workflow completion
2. Provide final checklist
3. Handoff to team for review
4. Close the workflow gracefully

---

## Final Summary

```
✅ WORKFLOW COMPLETE
═══════════════════════════════════════════════════════════

Work Item #{NUMBER} - {TYPE}
Title: {TITLE}

Implementation Status: ✅ COMPLETE

Workflow Summary:
─────────────────
✅ Phase 1: ADO work item analyzed
✅ Phase 2: Comprehensive impact analysis completed
✅ Phase 3: Git branch created
✅ Phase 4: Code implemented following TOP repository patterns
✅ Phase 5: Comprehensive tests written
✅ Phase 6: Build & tests successful
✅ Phase 7: Implementation report generated
✅ Phase 8: Pull Request created and linked

Deliverables:
─────────────
✓ Branch: {branch_name}
✓ Pull Request: {PR_URL}
✓ Work Item: Linked to PR
✓ Tests: {total_tests} tests, all passing
✓ Code Coverage: {percentage}%
✓ Build: ✅ Successful

Implementation Details:
───────────────────────
✓ Layers Modified: {list: Api.Model, Database, Api.Repositories, Api.BusinessLogic, Api, etc.}
✓ Files Changed: {count} files modified, {count} files added
✓ Lines of Code: ~{estimate} LOC
✓ Business Rules: {count} rules applied (V1/V2, Source Types, GeoCodes, Validators)
✓ Test Coverage: {count} test cases ({happy_path} + {validations} + {edge_cases})
✓ Work Item: #{NUMBER} (linked)

Implementation Metrics:
──────────────────────
Files Changed: {count}
  Backend: {count} files
  Frontend: {count} files (if applicable)
  Tests: {count} files

Lines of Code: ~{total_loc}
  Implementation: ~{impl_loc}
  Tests: ~{test_loc}

Test Coverage:
  Backend: {X} tests, {percentage}% coverage
  Frontend: {Y} tests, {percentage}% coverage (if applicable)

Quality Gates:
  ✅ Build successful
  ✅ All tests passing
  ✅ Static analysis clean
  ✅ Code patterns followed
  ✅ Business rules compliant

Next Steps (Human Review):
──────────────────────────
1. 👥 Team reviews Pull Request
2. 💬 Address review comments (if any)
3. ✅ Obtain approvals
4. 🔀 Merge to develop (squash merge)
5. 🚀 Deploy to test environment
6. ✅ Mark work item as complete

═══════════════════════════════════════════════════════════

Thank you for using the Product Engineer workflow! 🎉

Your implementation is now ready for peer review. The Pull Request
has been created with comprehensive documentation linking back to
work item #{NUMBER}.

Key Highlights:
• All acceptance criteria met
• Business rules properly applied
• Comprehensive test coverage
• Clean code quality checks
• Ready for team review

═══════════════════════════════════════════════════════════

Happy Coding! 🚀

Need to make changes? Simply:
1. Make updates on branch: {branch_name}
2. Run tests: dotnet test (backend) / npm test (frontend)
3. Commit and push: git push origin {branch_name}
4. PR will auto-update

Questions? Reach out to:
• Repository maintainers for architecture questions
• Domain owners for business rule clarifications
• TOP DevOps support for deployment questions

═══════════════════════════════════════════════════════════
```

---

## Workflow Completion Checklist

**For Developer (Self-Check):**
- [ ] Work item details understood
- [ ] Impact analysis reviewed and approved
- [ ] Code implemented following patterns
- [ ] All tests written and passing
- [ ] Build successful
- [ ] Implementation report reviewed
- [ ] Pull Request created and linked

**For Team (Review Checklist):**
- [ ] PR description clear and complete
- [ ] Code follows project standards
- [ ] Business rules correctly applied
- [ ] Tests cover all scenarios
- [ ] No security or PII issues
- [ ] Documentation updated (if needed)
- [ ] Ready to merge

---

## Post-Workflow Actions

**What happens next:**

1. **Team Review** - Peers review your PR
2. **Address Feedback** - Make changes if requested
3. **Approval** - Get required approvals
4. **Merge** - Squash merge to develop
5. **Deployment** - CI/CD deploys to test
6. **Verification** - QA validates in test environment
7. **Work Item Closure** - Mark complete in ADO

**Auto-notifications:**
- Reviewers notified of new PR
- Work item updated with PR link
- Build pipeline triggered
- Test results posted to PR

---

## Troubleshooting After Workflow

**If you need to make changes:**
```powershell
# On your branch
git checkout {branch_name}

# Make changes, test locally
dotnet test  # backend
npm test     # frontend

# Commit and push
git add .
git commit -m "Address review feedback: {description}"
git push origin {branch_name}

# PR updates automatically
```

**If you need to rebase:**
```powershell
git checkout develop
git pull origin develop
git checkout {branch_name}
git rebase develop
git push origin {branch_name} --force-with-lease
```

---

## Resources

**Documentation:**
- [AGENTS](AGENTS.md)
- [Copilot Instructions](.github/copilot-instructions.md)
- [Business Rules](.github/BUSINESS_RULES.md)
- [Product Engineer Workflow](prompts/PRODUCT_ENGINEER.md)

**Tools:**
- ADO Work Items: {ADO_URL}
- Pull Requests: {ADO_REPOS_URL}
- Build Pipelines: {ADO_PIPELINES_URL}

**Support:**
- Technical questions: TOP portal maintainers
- Process questions: TOP product engineering leads
- ADO/DevOps help: TOP DevOps support

---

## Workflow Statistics (This Run)

```
Phases Completed: 9/9
Checkpoints: {count} human reviews
Time to Complete: {duration estimate}
Success Rate: 100%

Thank you for following the Product Engineer workflow!
Your implementation maintains the high quality standards of
the TOP platform and repository standards.

🎉 Great work! 🎉
```

═══════════════════════════════════════════════════════════

**End of Product Engineer Workflow**

