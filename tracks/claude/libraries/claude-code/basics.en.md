---
title: "Claude Code as a tool: basics"
lang: en
track: claude
kind: library
doc: basics
slug: claude-code
part: 2
tags: [claude, claude-code, cli, automation, ide]
versions: "Claude Code 2.1.337"
status: draft
updated: 2026-12-07
---

# Claude Code as a tool: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Installation, permission modes and session commands are covered in [module 09](../../modules/09-claude-code/basics.en.md). This is the tool as a whole.

## Where it runs

| Surface | Notes |
|---|---|
| Terminal | `claude`; the full feature set |
| VS Code | diffs in the editor, `@`-mentions, sees the selection |
| JetBrains | a plugin over the installed CLI |
| Desktop app | a list of parallel sessions, diff review with comments; macOS and Windows, Linux in beta |
| Cloud (claude.ai/code) | the task runs on Anthropic's side with a clone of the repository |
| GitHub Actions | `anthropics/claude-code-action@v1` |

> ⚠️ Check: the editors, desktop, cloud and GitHub Actions are described from the documentation and were not run.

## First commands

```bash
claude --version                 # 2.1.337 (Claude Code)
claude                           # interactive session in the current directory
claude "explain this project"    # interactive session with a first prompt
claude -p "what does main do?"   # print the answer and exit
claude -c                        # continue the latest conversation here
claude -r                        # pick a conversation to resume
claude doctor                    # check the installation
```

## What the surfaces share

The project's `CLAUDE.md`, settings, permissions, skills, hooks and MCP servers are files in the repository (`CLAUDE.md`, `.claude/`, `.mcp.json`). Personal settings in your home directory stay on your machine and do not reach a cloud session by themselves.

## Related materials

- [Advanced theory](advanced.en.md)
- [09 · Claude Code](../../modules/09-claude-code/overview.en.md)
- [10 · CLAUDE.md and memory](../../modules/10-memory/overview.en.md)
- [11 · Skills and hooks](../../modules/11-skills-and-hooks/overview.en.md)
- Repository automation

## Sources

- [CLI reference](https://code.claude.com/docs/en/cli-reference)
- [Run Claude Code programmatically](https://code.claude.com/docs/en/headless)
- [Desktop application](https://code.claude.com/docs/en/desktop)
- [Claude Code in the cloud](https://code.claude.com/docs/en/claude-code-on-the-web)
- [Platforms and integrations](https://code.claude.com/docs/en/platforms)
