---
title: "CLAUDE.md and memory: fundamentals"
lang: en
track: claude
kind: module
doc: basics
slug: 10-memory
part: 2
tags: [claude, claude-code, claude-md, memory, context]
versions: "Claude Code 2.1.332"
status: draft
updated: 2026-12-24
---

# CLAUDE.md and memory: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [09 · Claude Code](../09-claude-code/overview.en.md)

## What this module is about

A Claude Code session starts with an empty context while a project has rules the agent must always know: build and test commands, style, where code lives. The file `CLAUDE.md` and auto memory solve this: their text is added to the start of every conversation. The module shows which files live where, when they load, how memory differs from enforcement and how to write the file; the through scenario in Python models loading files into the context and checking for typical mistakes. It builds on [module 09](../09-claude-code/basics.en.md): permission modes and the agent working in a repository. The context and its cost are covered in [module 05](../05-prompt-caching/basics.en.md).

By the end of the module the reader can:

- write a short checkable `CLAUDE.md`;
- choose a place for a file: personal, shared, local, per directory, per file type;
- tell text in the context from a real prohibition;
- check what is loaded with the commands `/memory` and `/context`.

## How this was checked

Loading was checked in Claude Code 2.1.332: marker strings were put into the files and a local API stand-in recorded the requests. That shows **exactly what reaches the model**. How well the model follows the instructions is not tested by this.

## Why memory

Every session starts with an empty context. Whatever the agent must always know about the project goes into a file that is added to the start of each conversation.

| | CLAUDE.md | Auto memory |
|---|---|---|
| Written by | you | Claude |
| Holds | instructions and rules | things learned while working |
| Lives in | the repository or home directory | `~/.claude/projects/<project>/memory/` |

## A first CLAUDE.md

`/init` drafts one from the codebase. A good file is short and concrete:

```markdown
# Project

- Build: `npm run build`. Tests: `npm test` (run them before committing).
- Use 2-space indentation.
- API handlers live in `src/api/`.

See @docs/conventions.md
```

- Write checkable things: "2 spaces", not "format nicely".
- The documented target is under 200 lines.
- Leave out what the code already shows.

## Where files live

```text
~/.claude/CLAUDE.md                 yours, every project
repo/CLAUDE.md                      shared through git (or repo/.claude/CLAUDE.md)
repo/CLAUDE.local.md                yours, this project; add to .gitignore
repo/.claude/rules/general.md       loaded at start
repo/.claude/rules/python.md        has `paths:`; loaded when a matching file is opened
repo/sub/CLAUDE.md                  loaded when a file in sub/ is opened
```

## It is not enforcement

`CLAUDE.md` is text in the context, not a rule the program must enforce. Whatever must always hold (never read `.env`, never push) belongs in [permissions](../09-claude-code/advanced.en.md) or hooks.

## Inspecting and editing

- `/memory` — open instruction files and auto memory, switch auto memory on or off.
- `/context` — which files are loaded and what they cost.

## Common beginner mistakes

- A huge file about everything.
- Contradictions between the user and project files.
- Secrets in `CLAUDE.md`: the file goes to the model and into git.

## An analogy: a note on the workshop door

An employee who arrives each morning with a clear head reads the note on the door: where tools are, how to start the machine. A common note hangs for the whole workshop, a personal one lies in a pocket and a separate shelf has its own instruction that is read only when approaching it. A note is a request, not a lock: if a dangerous action must be forbidden a lock is installed (permissions or hooks).

```mermaid
flowchart TD
  S[session start] --> U[~/.claude/CLAUDE.md]
  S --> P[repo/CLAUDE.md and CLAUDE.local.md]
  S --> R[.claude/rules without paths]
  O[open a file] --> RP[rules with matching paths]
  O --> D[CLAUDE.md of its directory]
  U --> C[context]
  P --> C
  R --> C
  RP --> C
  D --> C
```

## A scenario: which files reach the context

`FILES` describes the files from the section "Where files live" with the moment of loading. `loaded` returns the list of files in the context after opening the given files. `lint` looks for the mistakes from the section on beginner mistakes: a file that is too long, possible secrets, unverifiable wording. The signal words in `lint` are the scenario's own heuristic and not a Claude Code rule. The script `ctx.py` uses only the standard library (Python 3.13):

```python
"""Model of what CLAUDE.md files reach the context (rules from the module text)."""
from fnmatch import fnmatch

FILES = [
    {"path": "~/.claude/CLAUDE.md", "where": "start", "text": "Answer briefly."},
    {"path": "repo/CLAUDE.md", "where": "start", "text": "Tests: npm test.\nUse 2-space indentation."},
    {"path": "repo/CLAUDE.local.md", "where": "start", "text": "My sandbox url: localhost:8080"},
    {"path": "repo/.claude/rules/general.md", "where": "start", "text": "API handlers live in src/api/."},
    {"path": "repo/.claude/rules/python.md", "where": "paths", "paths": ["*.py"], "text": "Use type hints."},
    {"path": "repo/sub/CLAUDE.md", "where": "dir", "dir": "repo/sub/", "text": "Sub-package rules."},
]

def loaded(opened=()):
    """Return paths that are in the context after opening the given files."""
    result = []
    for f in FILES:
        if f["where"] == "start":
            result.append(f["path"])
        elif f["where"] == "paths" and any(fnmatch(o.rsplit("/", 1)[-1], p) for o in opened for p in f["paths"]):
            result.append(f["path"])
        elif f["where"] == "dir" and any(o.startswith(f["dir"]) for o in opened):
            result.append(f["path"])
    return result

def lint(text, limit=200):
    """Check a CLAUDE.md for the beginner mistakes from the module."""
    problems = []
    if len(text.splitlines()) > limit:
        problems.append(f"longer than {limit} lines")
    for word in ("password", "api_key", "secret", "token"):
        if word in text.lower():
            problems.append(f"possible secret: {word}")
    vague = [w for w in ("nicely", "properly", "clean") if w in text.lower()]
    if vague:
        problems.append("not checkable: " + ", ".join(vague))
    return problems or ["ok"]

print("start:          ", loaded())
print("open a.py:      ", loaded(["repo/a.py"]))
print("open sub/x.txt: ", loaded(["repo/sub/x.txt"]))
print(lint("- Format code nicely.\n- API_KEY=abc123"))
print(lint("- Use 2-space indentation.\n- Tests: npm test"))
print(lint("x\n" * 250))
```

```text
start:           ['~/.claude/CLAUDE.md', 'repo/CLAUDE.md', 'repo/CLAUDE.local.md', 'repo/.claude/rules/general.md']
open a.py:       ['~/.claude/CLAUDE.md', 'repo/CLAUDE.md', 'repo/CLAUDE.local.md', 'repo/.claude/rules/general.md', 'repo/.claude/rules/python.md']
open sub/x.txt:  ['~/.claude/CLAUDE.md', 'repo/CLAUDE.md', 'repo/CLAUDE.local.md', 'repo/.claude/rules/general.md', 'repo/sub/CLAUDE.md']
['possible secret: api_key', 'not checkable: nicely']
['ok']
['longer than 200 lines']
```

### Walkthrough

- The `start` line: at launch the personal file, the repository `CLAUDE.md` and `CLAUDE.local.md` and the rules without `paths` are loaded. The rule `python.md` with `paths` appears only after `a.py` is opened and `sub/CLAUDE.md` after a file from `sub/` is opened.
- The checks: "Format code nicely" cannot be verified and `API_KEY` in the file would go both to the model and into git. "Use 2-space indentation" and "Tests: npm test" are concrete. A file longer than 200 lines is beyond the documented target.

## When to use what

| Place | Suits | Does not suit, better |
|---|---|---|
| `~/.claude/CLAUDE.md` | personal habits for all projects | rules of a specific project |
| `CLAUDE.md` in the repository | commands and conventions of the whole team | personal notes: `CLAUDE.local.md` |
| `.claude/rules/*.md` with `paths` | rules for one type of file | rules for the whole project |
| forbidding an action | permissions and hooks | text in `CLAUDE.md`: it is a request |

Comparison: a system prompt in application code ([module 03](../03-prompt-engineering/basics.en.md)) is set by the application developer while `CLAUDE.md` sits next to the code and changes with an ordinary commit. Repeating rules in every request is more expensive and gets lost; the file loads by itself.

## Try it yourself

1. What will be in the context after opening `repo/sub/b.py`?
2. What does `lint("Keep the code clean")` say?
3. Can reading `.env` be forbidden by a line in `CLAUDE.md`?

<details>
<summary>Answers</summary>

1. The start files, `python.md` (extension `.py`) and `sub/CLAUDE.md` (directory `sub/`) — all six files.
2. `['not checkable: clean']`: "clean" cannot be verified; a concrete rule such as "functions no longer than 40 lines" is better.
3. No: it is text in the context and the model may not follow it. A prohibition is set with permissions or hooks.

</details>

## Summary

- `CLAUDE.md` is added to the start of every session; auto memory is written by Claude itself.
- Files are personal, shared, local, per directory and per file type.
- A good file is short and checkable: commands, style, where code lives.
- It is text and not enforcement: prohibitions are set with permissions and hooks; there are no secrets in the file.

**Next:** how to hand the agent a repeatable procedure and react automatically to its actions — in the module [Skills and hooks](../11-skills-and-hooks/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Prompt caching](../05-prompt-caching/overview.en.md)

## Sources

- [Memory](https://code.claude.com/docs/en/memory)
