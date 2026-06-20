---
name: backend-change-verification
description: 'Backend-only change workflow with mandatory verification. Use when adding or modifying API, service, repository, business logic, or data-processing code. Requires at least 4 distinct test cases and passing test execution before marking a change as verified.'
argument-hint: 'Describe the backend change, affected files, and test command'
user-invocable: true
---

# Backend Change Verification

## Purpose
Apply, validate, and verify backend code changes using a strict test-first verification gate.

## Scope
Use this skill only for backend fragments:
- API endpoints and handlers
- Services and business logic
- Repositories and data access
- Domain models and validation rules
- Background processing jobs

Do not use this skill for frontend-only changes.

## Required Rule
A change is not verified until tests pass successfully.

Minimum test requirement:
- At least 4 different test cases per backend change set

## Inputs
- Change goal (bug fix, feature, refactor)
- Affected backend files/components
- Test command(s) for the project
- Expected behavior

## Workflow
1. Confirm Backend Scope
- Check whether the requested edit touches backend logic.
- If the request is frontend-only, stop and report that this skill does not apply.

2. Define Verification Targets
- List expected behaviors before editing.
- Map each expected behavior to at least one planned test.

3. Implement the Change
- Apply the smallest safe code change needed.
- Keep existing public behavior unless the requirement explicitly changes it.

4. Build the Test Set (At Least 4 Cases)
Create or update tests so they cover at minimum:
- Happy path
- Input validation or error handling
- Edge or boundary condition
- Regression case for the changed logic

5. Run Tests
- Execute the project test command.
- Capture pass/fail status and failing test names.

6. Enforce Verification Gate
- If fewer than 4 distinct cases exist, add tests and re-run.
- If any test fails, fix code or tests and re-run.
- Repeat until all tests pass.

7. Report Verification Result
- Verified: only when all tests pass and at least 4 cases were executed.
- Not verified: if tests were not run, fewer than 4 cases exist, or any test failed.

## Decision Points
- Backend or not:
  - Not backend -> abort this workflow and request the correct skill/workflow.
- Test coverage count:
  - Less than 4 cases -> add missing cases before verification.
- Test run outcome:
  - Any failure -> fix and re-run.
  - All pass -> mark as verified.

## Completion Checklist
- Change is backend-scoped.
- Code update is implemented.
- At least 4 distinct test cases exist.
- Tests executed successfully.
- Verification status is explicitly reported as Verified or Not verified.

## Output Format
Use this concise report structure:
- Backend scope confirmed: Yes/No
- Files changed:
- Test cases executed (count and names):
- Test result summary:
- Verification status: Verified/Not verified
- If Not verified, blockers and next actions:
