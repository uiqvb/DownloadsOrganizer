# 003 — Grouping Rules

## Goal

Add `FileGroupingService` to assign each scanned file a destination folder name based on user-defined keyword rules and extension fallback.

## Acceptance Criteria

- Extension fallback assigns correct folder per file type
- Keyword rules run before extension fallback
- Keyword normalization works (strip spaces, lowercase)
- Unknown extensions return `Other`
- Unit tests cover rule priority and normalization

## New Files

- `src/App/Models/GroupingRule.cs`
- `src/App/Services/FileGroupingService.cs`
- `src/Tests/FileGroupingServiceTests.cs` (to add later)

## No UI Changes

UI wiring deferred to 004 — Preview Tree.
