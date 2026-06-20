---
description: "Implement overlap and duplicate validation when adding work periods"
name: "Check Period Overlap"
argument-hint: "Current VB.NET WinForms code for adding periods"
agent: "agent"
---
Implement validation for adding work periods in the current VB.NET WinForms application.

Requirements:
- Before adding a new period, check whether it overlaps with any existing period.
- Also treat exact duplicates as invalid.
- If an overlap or duplicate is detected, do not add the period.
- Show the user a clear message in Bulgarian.
- Keep the existing UI language and style consistent with the project.
- Update only the smallest necessary code path, preferably the add-period handler and any related period comparison logic.
- If useful, add or adjust tests or validation helpers to keep the logic easy to reuse.

Expected behavior:
- Valid period -> add it normally.
- Overlapping period -> reject it and notify the user.
- Duplicate period -> reject it and notify the user.
- The message should explain that the period overlaps or duplicates an existing one.
