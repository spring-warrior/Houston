---
on:
  workflow_dispatch:

permissions:
  contents: read
  issues: write
  copilot-requests: write

engine: copilot

network: defaults

safe-outputs:
  create-issue:
---

# Wisdom Notes MVP Planner

Act as an experienced product architect and software developer.

Read the repository documentation and determine the smallest useful version of the product.

Project Goal:

Wisdom Notes is an application for collecting, organizing, and reviewing personal insights, ideas, and lessons learned.

Tasks:

1. Analyze the README.
2. Define the simplest possible MVP.
3. Identify assumptions and open questions.
4. Propose a minimal technical approach.
5. Break the MVP into implementation steps.

For the MVP determine:

- Core user goal
- Essential features
- Features that should be postponed
- Recommended storage approach
- Recommended application type (CLI, web, desktop, etc.)

Create a GitHub issue titled:

"MVP Roadmap for Wisdom Notes"

The issue must contain:

## Executive Summary

A short description of the proposed MVP.

## MVP Scope

List only the features required for the first release.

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
