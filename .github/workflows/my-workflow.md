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
  add-comment:
---

# my-workflow

Analyze the repository as a software architect.

Review:
- Project structure
- Naming conventions
- Documentation
- GitHub workflows
- Open issues

Identify:
- Architectural risks
- Missing documentation
- Opportunities for simplification
- Automation opportunities

Produce a GitHub issue with:
- Summary
- Detailed findings
- Suggested improvements
- Expected impact

<!--
## TODO: Customize this workflow

The workflow has been generated based on your selections. Consider adding:

- [ ] More specific instructions for the AI
- [ ] Error handling requirements
- [ ] Output format specifications
- [ ] Integration with other workflows
- [ ] Testing and validation steps

## Configuration Summary

- **Trigger**: Manual trigger
- **AI Engine**: copilot
- **Safe Outputs**: create-issue, add-comment
- **Network Access**: defaults

## Next Steps

1. Review and customize the workflow content above
2. Remove TODO sections when ready
3. Run `gh aw compile` to generate the GitHub Actions workflow
4. Test the workflow with a manual trigger or appropriate event
-->
