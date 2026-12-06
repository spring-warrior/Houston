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

# Repository Architecture Review

Analyze this repository as a senior software architect.

Context:
This repository contains the early stages of a project called Wisdom Notes.
The goal is to help users collect, organize, search, and review personal insights and lessons learned.

Review:

- README clarity and completeness
- Project structure
- Architecture decisions
- Development workflow
- GitHub Actions and automation
- Missing requirements
- MVP definition

Identify:

- Architectural risks
- Missing documentation
- Ambiguous requirements
- Missing project structure
- Opportunities for automation
- Potential technical debt

For each finding:

- Explain the problem
- Explain why it matters
- Suggest a concrete improvement
- Estimate impact (Low / Medium / High)

Output:

Create a GitHub issue titled:

"Architecture Review Report"

The issue should contain:

1. Executive Summary
2. Key Findings
3. Recommended Next Steps
4. Proposed MVP
5. Suggested Repository Structure
