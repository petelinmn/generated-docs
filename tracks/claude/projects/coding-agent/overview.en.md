---
title: "Project: a coding-agent workflow"
lang: en
track: claude
kind: project
doc: overview
slug: coding-agent
part: 2
tags: [claude-code, mcp, hooks, skills, workflow]
status: draft
updated: 2026-12-04
---

# Project: a coding-agent workflow

🌐 [Русский](overview.ru.md) · **English**

> We set up Claude Code for a typical project: a rules file, permissions, a hook, a skill and an MCP server. It reinforces Claude Code, MCP, skills and hooks, and security.

**Uses modules:** [08 · MCP](../../modules/08-mcp/overview.en.md), [09 · Claude Code](../../modules/09-claude-code/overview.en.md), [10 · Memory](../../modules/10-memory/overview.en.md), [11 · Skills and hooks](../../modules/11-skills-and-hooks/overview.en.md), [16 · Security](../../modules/16-security/overview.en.md)  
**Helpful materials:** [MCP SDK](../../libraries/mcp-sdk/overview.en.md)  
**Time:** ~4–6 h

## Requirements

### Mandatory

- A `CLAUDE.md` file with build and test commands, the project structure and code rules.
- Permission settings: safe commands are allowed, dangerous ones (deletion, `git push`) require confirmation or are denied.
- One hook (for example formatting or a check before writing a file) with a clear exit code.
- One skill with instructions for a recurring project task.
- One MCP server (your own on the SDK or an existing one) with one or two tools and a description of its permissions.

### Extra

- A subagent for reviewing changes.
- Running the agent non-interactively in a script.
- A report on a task solved by the agent: what worked, what had to be fixed by hand.

## Architecture

```mermaid
flowchart LR
    U[Task] --> A[Claude Code]
    R[CLAUDE.md and settings] --> A
    S[Skill] --> A
    A --> H[Hook]
    A --> M[MCP server]
    M --> X[(Project data / tools)]
```

Project settings live in the repository, personal ones separately, so a team gets the same agent behavior.

## Stages

1. Pick a small project and describe it in `CLAUDE.md`.
2. Configure permissions.
3. Add a hook and test it on an error case.
4. Write a skill.
5. Connect an MCP server and check the tool.
6. Solve a real task with the agent and record the result.
7. Extra: a subagent, running from a script.

## Definition of done

- The agent performs the task without extra confirmations for safe commands.
- A dangerous command is blocked or requires confirmation.
- The hook fires in both the success and the error case.
- No personal settings or secrets got into the repository.

## Hints

<details><summary>Stuck on the hook</summary>

A hook is a command: its exit code and output steer the agent's behavior, so run it by hand with test input first ([11 · Skills and hooks](../../modules/11-skills-and-hooks/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
