---
version: 1.0
last_updated: 2026-02-10
phase: 5
name: "Phase 5 - Test Implementation"
description: "Generate comprehensive unit and integration tests covering happy path, validation, edge cases"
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


# Phase 5: Test Implementation

> **Token Budget**: ~1,800 tokens | **Checkpoint**: After test generation

---

## Objectives

1. Generate comprehensive tests for all implemented code
2. Cover happy path, validation failures, edge cases
3. Follow xUnit patterns for backend, Jest/RTL for frontend
4. Ensure tests align with acceptance criteria
5. Present test coverage summary
6. **STOP** - Wait for review before build

---

## Test Strategy

### Backend Testing (xUnit + Moq + FluentAssertions)

**Test Coverage Required:**
- ✅ Happy path (successful operations)
- ✅ Validation failures (each business rule)
- ✅ Edge cases (boundary conditions, nulls, empty strings)
- ✅ Error handling (exceptions, invalid inputs)
- ✅ V1/V2 logic differences (where applicable)

**Naming Convention:**
```
MethodName_Scenario_ExpectedResult
```

**Example:**
```csharp
Handle_ValidRequest_ReturnsExpectedResult
Handle_InvalidInput_ThrowsValidationException
Handle_EdgeCase_PreservesExpectedWorkflow
```

---

## Backend Test Pattern

**Location:** `deloitte-top-portal-tests/`

**Structure:**
```csharp
using Xunit;
using Moq;
using FluentAssertions;

public class {Feature}ManagerTests
{
    // Mock dependencies setup in constructor
    
    [Fact]
    public async Task MethodName_Scenario_ExpectedResult()
    {
        // Arrange: Setup mocks, create test data
        // Act: Call method under test
        // Assert: Verify result with FluentAssertions, verify mock calls
    }

    [Fact]
    public async Task MethodName_InvalidInput_ThrowsValidationException()
    {
        // Arrange: Setup invalid input
        // Act & Assert: Assert.ThrowsAsync<ExceptionType>
    }

    [Fact]
    public async Task MethodName_EdgeCase_HandlesCorrectly()
    {
        // Arrange: Setup edge case scenario
        // Act: Execute method
        // Assert: Verify expected behavior
    }
}
```

**Test Naming Convention:**
- Pattern: `{MethodName}_{Scenario}_{ExpectedResult}`
- Examples: `Handle_ValidRequest_ReturnsExpectedResult`, `Handle_InvalidInput_ThrowsValidationException`

---

## Test Generation Process

### Step 1: Identify Test Scenarios

Based on acceptance criteria and implementation:
```
Test Scenarios for {Feature}:
  Happy Path:
    ✓ {Scenario 1}
    ✓ {Scenario 2}
  
  Validation Failures:
    ✓ {Business Rule 1 violation}
    ✓ {Business Rule 2 violation}
  
  Edge Cases:
    ✓ {Edge case 1}
    ✓ {Edge case 2}
  
  Error Handling:
    ✓ {Exception scenario}
```

### Step 2: Generate Test Files

For each test class:
```
File: {test_file_path}
Test Class: {ClassName}Tests
Test Count: {X} tests

{Generate complete test file}

✅ Created: {test_file_path}
```

### Step 3: Map to Acceptance Criteria

```
Acceptance Criteria Coverage:
  AC 1: {criteria}
    → Test: {test_method_name}
  
  AC 2: {criteria}
    → Tests: {test_method_1}, {test_method_2}
```

---

## Test Coverage Report

After all tests generated:

```
📊 TEST COVERAGE REPORT
═══════════════════════════════════════════════════════════

Backend Tests:
  Test Classes: {count}
  Test Methods: {count}
  
  ManagerTests:
    - {Manager}Tests: {X} tests
      ✓ Happy path: {count}
      ✓ Validations: {count}
      ✓ Edge cases: {count}
  
  RepoTests (if needed):
    - {Repo}Tests: {X} tests

Frontend Tests (if applicable):
  Component Tests: {count}
  Redux Tests: {count}
  
  Components:
    - {Component}Test: {X} tests
      ✓ Rendering: {count}
      ✓ Interactions: {count}
      ✓ State: {count}

Total Test Cases: {backend_count} backend + {frontend_count} frontend

Acceptance Criteria Mapping:
  ✅ AC 1: Covered by {test_names}
  ✅ AC 2: Covered by {test_names}
  {... all ACs mapped}

Business Rule Validation Tests:
  ✅ Rule #{X}: {rule_name} - {test_method}
  ✅ Rule #{Y}: {rule_name} - {test_method}

═══════════════════════════════════════════════════════════

⏸️  CHECKPOINT - Review test coverage, confirm to build & run tests.
```

---

## Validation Checks

Before presenting report:
- [ ] All implemented methods have tests
- [ ] All acceptance criteria have test coverage
- [ ] All business rules have validation tests
- [ ] Happy path tests present
- [ ] Edge case tests present
- [ ] Error handling tests present

---

## Next Phase

After developer confirms tests:
→ **Phase 6**: Build & Validation (`phase-6-build-validation.md`)

