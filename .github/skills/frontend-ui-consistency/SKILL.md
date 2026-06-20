---
name: frontend-ui-consistency
description: 'Front-end only workflow for UI consistency checks and fixes. Use when creating or modifying forms, views, components, or controls. Enforces a single font family and font size across all UI components and requires every control label to end with a colon.'
argument-hint: 'Describe the UI screen, affected controls, and desired style values'
user-invocable: true
---

# Front-End UI Consistency

## Purpose
Create or modify front-end UI while enforcing strict visual consistency rules.

## Scope
Use this skill only for front-end work:
- Forms and windows
- UI controls and components
- Layout containers and visual styling
- Label and caption text

Do not use this skill for backend logic changes.

## Mandatory Rules
- All UI components must use one shared font family.
- All UI components must use one shared font size.
- Labels of controls must end with a colon (`:`).

## Inputs
- Target screen or form
- List of controls/components to add or modify
- Selected font family
- Selected font size
- Localization language for labels

## Workflow
1. Confirm Front-End Scope
- Verify the request affects only UI/front-end artifacts.
- If backend logic is required, stop and split the task.

2. Define UI Standards
- Choose one font family for the full screen or feature.
- Choose one font size for the full screen or feature.
- Define label naming rules and language.

3. Implement UI Changes
- Add or update controls/components as requested.
- Apply the same font family and size to every UI component.
- Ensure each control label text ends with a colon.

4. Run Consistency Check
- Inspect all visible controls on the screen/form.
- Validate font family is identical everywhere.
- Validate font size is identical everywhere.
- Validate every label ends with a colon.

5. Fix Violations
- If any component uses a different font family or size, normalize it.
- If any label misses a trailing colon, correct it.
- Re-run consistency check until all rules pass.

6. Report Completion
- Mark as complete only when all three mandatory rules pass.

## Decision Points
- Scope check:
  - Not front-end only -> stop and request split workflow.
- Typography validation:
  - Mixed fonts or mixed sizes -> fix before completion.
- Label validation:
  - Any label without trailing colon -> fix before completion.

## Completion Checklist
- Front-end scope confirmed.
- One font family used across all UI components.
- One font size used across all UI components.
- All control labels end with a colon.
- Final consistency check passed.

## Output Format
Use this concise report:
- Front-end scope confirmed: Yes/No
- Screen/form updated:
- Shared font family applied:
- Shared font size applied:
- Labels checked (count):
- Labels ending with colon (count):
- Consistency status: Pass/Fail
- If Fail, remaining violations:
