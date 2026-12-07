---
title: "Repository automation with Claude Code"
lang: en
track: claude
kind: recipe
doc: overview
slug: claude-code-workflow
part: 3
levels: [1, 2, 3, 4]
tags: [claude, claude-code, hooks, skills, ci]
versions: "Claude Code 2.1.337, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Repository automation with Claude Code

🌐 [Русский](overview.ru.md) · **English**

> Recipe: set up a repository so that Claude Code knows the project rules, leaves protected files alone, does not finish with failing tests and reviews pull requests.

## In short

Four layers: `CLAUDE.md` holds project knowledge; permissions say what runs without asking and what never runs; hooks are checks that always execute; skills are repeatable procedures. All of it lives in the repository and applies to the whole team. The hook scripts were tested by feeding them JSON on stdin in the shape Claude Code sends.

## Key ideas

- `CLAUDE.md` is a request, a hook is enforcement.
- A hook is tested like any program.
- Exit 2 blocks, exit 1 does not.
- A Stop hook must know how to stop.
- A broken `settings.json` passes silently in CI — validate it.

## Minimal example

```text
repo/
├── CLAUDE.md
└── .claude/
    ├── settings.json          permissions and hooks, in git
    ├── settings.local.json    personal, not in git
    ├── hooks/
    └── skills/release/SKILL.md
```

## When to use and when not

| Need | Tool |
|---|---|
| Describe architecture and commands | `CLAUDE.md` |
| Not ask about tests, forbid reading secrets | permissions |
| Check reliably | a hook |
| Describe the release procedure | a skill |
| Protect the main branch | repository settings, not Claude Code |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | CLAUDE.md, permissions, a first hook |
| [2. Advanced theory](advanced.en.md) | a skill, a test gate before finishing, review in CI |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn claude claude-code-workflow level 5` |
| 6. Tests | not created yet — `/learn claude claude-code-workflow level 6` |

## Related materials

- [10 · CLAUDE.md and memory](../../modules/10-memory/overview.en.md)
- [11 · Skills and hooks](../../modules/11-skills-and-hooks/overview.en.md)
- [09 · Claude Code](../../modules/09-claude-code/overview.en.md)
- [Claude Code as a tool](../../libraries/claude-code/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)
