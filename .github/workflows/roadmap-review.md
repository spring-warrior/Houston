---
on:
  workflow_dispatch:

permissions:
  contents: read
  copilot-requests: write

engine: copilot

network: defaults

safe-outputs:
  create-issue:
---

# Wisdom Notes Roadmap Review

Act as a product manager and software architect.

Review the repository documentation and current project state.

Project Goal:

Wisdom Notes helps users collect, organize, and review personal insights, ideas, and lessons learned.

Tasks:

1. Analyze the README and repository contents.
2. Determine the current project maturity.
3. Define a practical development roadmap.
4. Break work into incremental releases.
5. Preserve the README's completed M1-M3 and post-MVP scope decisions.

Create a GitHub issue titled:

"Product Roadmap"

The issue must contain:

## Current State

Summarize the implemented C#/.NET 10 console app, JSON persistence,
add/list/search features, xUnit tests, and GitHub Actions CI.

## MVP

Describe the implemented MVP scope and verify it against the README acceptance
criteria.

## Version 0.2

Recommend the next features after MVP.

## Version 0.3

Recommend the next stage of development.

## Version 1.0

Describe a complete first public release.

## Suggested GitHub Issues

List concrete issues that should be created next.

## Risks

Identify technical or product risks that may affect delivery.

## Recommendations

Suggest the highest-value next actions.
