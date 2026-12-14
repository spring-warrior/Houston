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

# Repository Architecture Review

Analyze this repository as a senior software architect.

Context:
Wisdom Notes is an implemented C#/.NET 10 console application for collecting,
listing, searching, and persisting personal insights and lessons learned.
The MVP status and acceptance criteria are documented in README.md.

Review:

- README clarity and completeness
- Project structure
- Architecture decisions
- Development workflow
- GitHub Actions and automation
- Missing requirements
- MVP implementation and acceptance criteria

Verify findings against the repository implementation and README, especially:

- C# / .NET 10 with `net10.0`
- The `WisdomNotes.sln` build and test workflow
- Local JSON persistence and atomic writes
- The console add/list/search interface
- Single-user, local-only scope
- Deferred features such as edit/delete, tags/categories, Markdown export,
  sync, multi-user support, and AI features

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
4. MVP Implementation Status
5. Post-MVP Roadmap
6. Suggested Repository Structure
