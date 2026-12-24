---
title: "Claude Code: fundamentals"
lang: en
track: claude
kind: module
doc: basics
slug: 09-claude-code
part: 2
tags: [claude, claude-code, permissions, headless, ci]
versions: "Claude Code 2.1.332"
status: draft
updated: 2026-12-24
---

# Claude Code: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Claude Code is Anthropic's agent that works on your project: it reads files, edits code and runs commands. It is the same tool use loop but with a ready set of tools. Since an agent can change files and execute commands the main question is what it is allowed to do without confirmation. The module explains installation, the first run, permission modes, session commands and phrasing tasks; the through scenario in Python models permission modes for writing a file and checking the phrasing of a task. It builds on [module 07](../07-tool-use/basics.en.md) (the tool loop that is already implemented here), [module 08](../08-mcp/basics.en.md) (connecting MCP servers with the command `/mcp`) and on the basics of [Git](../../../git/overview.en.md): working in a repository makes any edits visible and reversible.

By the end of the module the reader can:

- install Claude Code and start an interactive session or a single request;
- explain permission modes and choose a suitable one;
- use the main session commands;
- phrase a task with a goal and a way to check.

## How this was checked

Commands ran in Claude Code 2.1.332 on Windows with an isolated settings directory. A local stand-in answered instead of the API and requested tools by script. So the behaviour of the program itself (permissions, exit codes, formats) was checked, not model answers. Interactive commands, IDEs and GitHub Actions are described from the documentation.

## What it is

Claude Code is Anthropic's agent that works on your project: it reads files, edits code and runs commands. It is the [tool use](../07-tool-use/overview.en.md) loop with the tools already built.

## Installation

| System | Command |
|---|---|
| macOS, Linux, WSL | `curl -fsSL https://claude.ai/install.sh \| bash` |
| Windows PowerShell | `irm https://claude.ai/install.ps1 \| iex` |
| Homebrew | `brew install --cask claude-code` |
| WinGet | `winget install Anthropic.ClaudeCode` |

Homebrew and WinGet do not auto-update. You need a subscription login or an API key.

## First run

```bash
cd my-project
claude                       # interactive session
claude -p "Explain what this repository does"      # one answer, then exit
```

## Permissions

Before a risky action Claude Code asks for permission. In the default mode reading and safe commands such as `ls` ran without asking, while `touch` and writing a file needed approval.

| Mode | Writing a project file |
|---|---|
| `default` (shown as Manual) | asks |
| `acceptEdits` | allowed |
| `plan` | refused: research and planning only |
| `dontAsk` | refuses anything that would prompt |
| `auto` | a classifier decides |
| `bypassPermissions` | allowed; isolated environments only |

Switch modes with `Shift+Tab` or `--permission-mode`.

## Useful in-session commands

| Command | What it does |
|---|---|
| `/init` | creates `CLAUDE.md` |
| `/clear`, `/compact` | new conversation; compress the current one |
| `/context` | what fills the context |
| `/permissions`, `/model`, `/mcp` | permissions, model, MCP servers |
| `/resume`, `/rewind` | return to a session; roll back edits and conversation |
| `Esc` | interrupt and keep what is done |
| `@file`, `!cmd` | mention a file; run a command yourself |

## How to phrase a task

- Give the goal and a check: "fix test X, run `npm test`".
- Start big changes in plan mode.
- Work in git: everything is visible and easy to revert.

## Common beginner mistakes

- Turning on `bypassPermissions` on a work machine.
- Doing everything in one session: stale context gets in the way.
- Treating `/rewind` as a replacement for git.

## An analogy: a trainee in a workshop

A trainee can be trusted to look at drawings and measure a part without asking but starts cutting metal only after your "yes". In "plan" mode they only study and propose, in "accept edits" mode they work the machine themselves and "bypass permissions" is kept for a fenced test site where a mistake breaks nothing. A good assignment for a trainee contains a goal and a way to check: "turn the part and verify the size".

```mermaid
flowchart TD
  A[agent wants to act] --> R{read or safe command?}
  R -->|yes| OK[run without asking]
  R -->|no: write a file| M{mode}
  M -->|default| ASK[ask the user]
  M -->|acceptEdits, bypassPermissions| ALLOW[allow]
  M -->|plan, dontAsk| REF[refuse]
  M -->|auto| CL[classifier decides]
```

## A scenario: permission modes and phrasing a task

The dictionary `WRITE_POLICY` contains the behavior of writing a project file in each mode by the table of this module. `decide` allows reading at once, writing is determined by the mode and everything missing from the table gets a careful "ask"; for reading in modes other than `default` the scenario assumes "allowed" — the table does not state this. `review_task` is a simplified check that a task has a goal and a way to check. The script `perms.py` uses only the standard library (Python 3.13); the real Claude Code is installed and run separately:

```python
READ_ONLY = {"read_file", "list_dir", "ls"}       # reading and safe commands ran without asking (module text)

# What the module's table says about WRITING a project file in each mode.
WRITE_POLICY = {
    "default": "ask",
    "acceptEdits": "allow",
    "plan": "refuse",
    "dontAsk": "refuse",              # refuses anything that would prompt
    "auto": "classifier decides",
    "bypassPermissions": "allow",     # isolated environments only
}

def decide(mode, action):
    if action in READ_ONLY:
        return "allow"
    if action == "write_file":
        return WRITE_POLICY[mode]
    return "ask"                       # anything not covered by the table: be careful and ask

for mode in WRITE_POLICY:
    print(f"{mode:18} read={decide(mode, 'read_file'):6} write={decide(mode, 'write_file')}")

# A good task states a goal and a way to check it.
def review_task(text):
    t = text.lower()
    has_goal = any(w in t for w in ("fix", "add", "explain", "refactor", "rename"))
    has_check = any(w in t for w in ("run ", "test", "verify", "make sure"))
    notes = []
    if not has_goal: notes.append("state the goal")
    if not has_check: notes.append("add a check (for example, run the tests)")
    return notes or ["ok"]

for task in ("make it better", "fix test_total and run pytest", "refactor the cart module"):
    print(f"{task!r:35}", review_task(task))
```

```text
default            read=allow  write=ask
acceptEdits        read=allow  write=allow
plan               read=allow  write=refuse
dontAsk            read=allow  write=refuse
auto               read=allow  write=classifier decides
bypassPermissions  read=allow  write=allow
'make it better'                    ['state the goal', 'add a check (for example, run the tests)']
'fix test_total and run pytest'     ['ok']
'refactor the cart module'          ['add a check (for example, run the tests)']
```

### Walkthrough

- The modes: in `default` writing requires confirmation, in `acceptEdits` and `bypassPermissions` it is allowed at once, in `plan` and `dontAsk` it is refused and in `auto` a classifier decides. `bypassPermissions` is switched on only in an isolated environment: a container or a disposable virtual machine.
- Tasks: "make it better" has neither a goal nor a check; "fix test_total and run pytest" passes; "refactor the cart module" has a goal but no way to make sure that behavior did not change. A good phrasing reduces the number of clarifying questions and iterations.

## When to use what

| Mode | Suits | Does not suit, better |
|---|---|---|
| `default` | getting acquainted, a sensitive repository | a routine series of edits: extra confirmations |
| `plan` | study and plan a big change | an edit must be made at once |
| `acceptEdits` | edits are accepted and commands are still checked | unknown code without Git |
| `auto` | long tasks with a classifier check | manual checking of every step is required |
| `bypassPermissions` | an isolated disposable environment | a working machine with important data |

Comparison: assistants in an IDE propose edits while Claude Code itself performs the loop "read — change — run — check"; that is why Git, tests and rights matter for it. Permanent project rules are written in `CLAUDE.md` ([module 10](../10-memory/basics.en.md)) and extensions are skills and hooks ([module 11](../11-skills-and-hooks/basics.en.md)).

## Try it yourself

1. Call `decide("plan", "write_file")`. What is returned and why is such a mode needed?
2. What does `decide("default", "git_push")` return?
3. Check the task "add a discount to total and run the tests".

<details>
<summary>Answers</summary>

1. `refuse`: in plan mode the agent studies and plans but does not change files — convenient for a big change that must first be agreed.
2. `ask`: the action is not covered by the reading and writing table so the scenario asks carefully; real rules for commands are configured separately through `/permissions`.
3. `['ok']`: there is a goal ("add") and a check ("the tests").

</details>

## Summary

- Claude Code is an agent with ready tools for reading, editing files and running commands.
- A permission mode determines what is done without confirmation; dangerous modes are switched on only in an isolated environment.
- One works in Git so that any edit can be seen and reverted.
- A task contains a goal and a way to check; big changes are started in plan mode.

**Next:** so that the agent does not get the same explanations in every session project rules are written into memory — in the module [Memory and CLAUDE.md](../10-memory/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [10 · CLAUDE.md and memory](../10-memory/overview.en.md)

## Sources

- [Overview and installation](https://code.claude.com/docs/en/overview)
- [Permission modes](https://code.claude.com/docs/en/permission-modes)
- [Commands](https://code.claude.com/docs/en/commands)
