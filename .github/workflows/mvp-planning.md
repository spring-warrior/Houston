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

# Wisdom Notes Post-MVP Roadmap Planner

Act as an experienced product architect and software developer.

Read the repository documentation and determine the smallest useful version of the product.

Project Goal:

Wisdom Notes is an application for collecting, organizing, and reviewing personal insights, ideas, and lessons learned.

Tasks:

1. Analyze the README.
2. Confirm which MVP features are already implemented.
3. Identify the smallest useful post-MVP increment.
4. Keep the roadmap aligned with the explicitly deferred features.
5. Break the work into implementation steps.

For the next increment determine:

- Core user goal
- Essential post-MVP features
- Features that should remain deferred
- Recommended storage and interface changes
- Recommended technical approach

Create a GitHub issue titled:

"Post-MVP Roadmap for Wisdom Notes"

The issue must contain:

## Executive Summary

A short description of the completed MVP and the recommended next increment.

## MVP Status

Summarize the implemented C#/.NET 10 console app, local JSON persistence,
add/list/search workflows, test coverage, and README acceptance criteria.

## Next Increment

List only the features that provide the next useful post-MVP value.

## Deferred Features

List features that should wait until later versions.

## Technical Recommendations

Recommend:
- programming language
- project structure
- storage solution

Explain the reasoning.

## Implementation Roadmap

Break the work into small development tasks.

## Success Criteria

Describe how to know the MVP is complete.
