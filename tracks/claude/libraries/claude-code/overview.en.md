---
title: "Claude Code as a tool"
lang: en
track: claude
kind: library
doc: overview
slug: claude-code
part: 2
levels: [1, 2, 3, 4]
tags: [claude, claude-code, cli, automation, ide]
versions: "Claude Code 2.1.337"
status: draft
updated: 2026-12-07
---

# Claude Code as a tool

🌐 [Русский](overview.ru.md) · **English**

> Claude Code as a tool: where it runs, how to call it from scripts and which flags it has. How it works inside is in modules 09–11.

## In short

Claude Code is an agent that works on your project. The same agent is available in the terminal, the VS Code and JetBrains extensions, the desktop app, the cloud (claude.ai/code) and CI. For automation there is the non-interactive `claude -p` mode with JSON output, turn and money limits and explicit permissions. Flags were checked against `--help` of version 2.1.337; the output-handling scripts were run on sample data.

## Key ideas

- One agent, several surfaces.
- Project settings live in the repository and apply to everyone.
- `claude -p` is for scripts.
- Exit code 0 does not mean every action was allowed: check `permission_denials`.
- In automation set permissions and limits explicitly.

## Minimal example

```bash
claude -p "List the TODOs in this repository" --output-format json
```

## When to use and when not

| Task | Choose |
|---|---|
| Development on your machine | the terminal or an editor extension |
| Several tasks in parallel, a visual diff | the desktop app |
| A long task without your machine | a cloud session |
| A check in a pipeline | `claude -p` or the GitHub Action |
| An agent inside your product | the Agent SDK |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | where Claude Code runs, first commands, choosing a surface |
| [2. Advanced theory](advanced.en.md) | scripts, CI, parallel and cloud sessions |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn claude claude-code level 5` |
| 6. Tests | not created yet — `/learn claude claude-code level 6` |

## Related materials

- [09 · Claude Code](../../modules/09-claude-code/overview.en.md)
- [10 · CLAUDE.md and memory](../../modules/10-memory/overview.en.md)
- [11 · Skills and hooks](../../modules/11-skills-and-hooks/overview.en.md)
- Repository automation
