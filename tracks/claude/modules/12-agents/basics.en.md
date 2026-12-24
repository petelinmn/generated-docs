---
title: "Agents and subagents: fundamentals"
lang: en
track: claude
kind: module
doc: basics
slug: 12-agents
part: 2
tags: [claude, agents, subagents, agent-sdk, managed-agents]
versions: "Claude Code 2.1.332; claude-agent-sdk 0.2.189; anthropic 2.14.0; managed-agents-2026-04-01"
status: draft
updated: 2026-12-24
---

# Agents and subagents: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [07 · Tool use](../07-tool-use/overview.en.md), [09 · Claude Code](../09-claude-code/overview.en.md)

## What this module is about

When a task is big one conversation gets clogged with intermediate results: dozens of files read and search outputs. A subagent solves this: a helper with its own context gets part of the work and returns only a short report. The module explains what an agent is, when it is not needed, how to describe a subagent and what it sees; the through scenario in Python compares the sizes of the contexts of the main agent and a subagent. It builds on [module 07](../07-tool-use/basics.en.md) (the loop "model — tool"), [module 09](../09-claude-code/basics.en.md) and [module 11](../11-skills-and-hooks/basics.en.md): a subagent is described by a file, like a skill.

By the end of the module the reader can:

- tell an agent from ordinary code that calls a model;
- describe a subagent with a file having `description`, `tools` and `model`;
- phrase a task so that a subagent has enough context;
- choose between an agent and a fixed chain of steps.

## How this was checked

Subagents ran in Claude Code 2.1.332 and the Agent SDK through `claude-agent-sdk` 0.2.189. A local stand-in answered instead of the API: it requested tools by script and recorded requests. Managed Agents need the real API: only the SDK's request shapes were checked.

## What an agent is

An agent is a model in a loop with tools: it picks the next step itself until the task is done. Not everything should be one: when the steps are known, ordinary code is cheaper and more predictable.

## Subagent

A **subagent** is a helper with its own context: the main agent hands it part of the work and gets back only a report. A long search therefore does not clutter the main conversation.

`.claude/agents/reviewer.md`:

```markdown
---
name: reviewer
description: Reviews code for bugs. Use after code changes.
tools: Read, Grep, Glob
model: haiku
---

You are a careful reviewer. Report concrete defects with file and line.
```

- `description` tells the main agent when to call it.
- `tools` limits the tools, `model` picks the model.
- You can ask explicitly: "have the reviewer check the changes".

## What a subagent sees

| Gets | Does not get |
|---|---|
| its own system prompt and the task | the main conversation history |
| `CLAUDE.md` (except the built-in Explore and Plan) | |

So the task itself must contain everything needed.

## Built-in ones

- `Explore` — searches code without editing
- `Plan` — research for a plan
- `general-purpose` — all tools

## Common beginner mistakes

- Delegating trivia: every subagent spends its own tokens.
- A task with no context: "check this".
- Trusting the report unverified.

## An analogy: an errand for a colleague in the next office

A manager asks a colleague from the next office to find in the archive all contracts with a clause. The colleague goes through folders and returns one note with a list. The manager did not read the archive and does not know what the colleague saw so the errand must be self-contained: "check this" will not work.

```mermaid
flowchart TD
  U[user task] --> M[main agent: short context]
  M -->|task text only| S[subagent: own context]
  S --> G[grep]
  S --> R[read files]
  G --> S
  R --> S
  S -->|short report| M
  M --> A[answer]
```

## A scenario: a report instead of the search history

`FILES` are six teaching files, one of which has a `TODO` comment. The class `Agent` keeps its own history `context`. The function `subagent_search` is a programmed "model": it searches, reads all found files and returns a string. Only the report gets into the main context. The script `agents.py` uses only the standard library (Python 3.13); a real subagent calls a model through the API:

```python
"""A main agent delegates a search to a subagent that has its own context."""

FILES = {f"src/mod{i}.py": ("def f():\n    return 1\n" * 40 + ("# TODO fix\n" if i == 3 else "")) for i in range(6)}

def tool_grep(pattern):
    return [name for name, text in FILES.items() if pattern in text]

def tool_read(name):
    return FILES[name]

class Agent:
    def __init__(self, name, system, tools):
        self.name, self.system, self.tools = name, system, tools
        self.context = [("system", system)]   # its own history

    def size(self):
        return sum(len(text) for _, text in self.context)

def subagent_search(task):
    """Scripted 'model': greps, reads every hit, returns only a short report."""
    sub = Agent("searcher", "You search code and report briefly.", ["grep", "read"])
    sub.context.append(("user", task))             # the task is all it knows
    hits = tool_grep("TODO")
    sub.context.append(("tool", str(hits)))
    for hit in hits:
        sub.context.append(("tool", tool_read(hit)))   # big output stays here
    return f"TODO found in {', '.join(hits)}", sub

main = Agent("main", "You are the main agent.", ["Agent"])
main.context.append(("user", "Find the TODO and tell me where it is."))
report, sub = subagent_search("Find files containing 'TODO' in src/ and report their names.")
main.context.append(("tool", report))              # only the report comes back

print("report:", report)
print("main context chars:", main.size())
print("subagent context chars:", sub.size())
print("main sees history of subagent:", any("def f" in t for _, t in main.context))
```

```text
report: TODO found in src/mod3.py
main context chars: 86
subagent context chars: 1001
main sees history of subagent: False
```

### Walkthrough

- The report `TODO found in src/mod3.py` contains exactly the answer. The main context has 86 characters and the subagent context 1001: all read files stayed there.
- `main sees history of subagent: False`: the main agent does not see what was read and judges only by the report. Two rules follow: the task for a subagent is self-contained and the report is verified before relying on it.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| a wide code search with big output | subagent | reading everything in the main conversation |
| the steps are known in advance | ordinary code or a script | an agent: more expensive and less predictable |
| one small edit | main agent | a subagent: extra tokens |
| independent check of a result | a subagent with limited `tools` | the same context that wrote the code |

Comparison: a fixed chain of model calls (for example RAG from [module 06](../06-documents-and-citations/basics.en.md)) performs given steps while an agent chooses steps itself. The protocol for tools is [MCP](../08-mcp/basics.en.md).

## Try it yourself

1. Add a second file with `TODO` to `FILES`. How do the report and the size of the main context change?
2. Replace the search pattern with `FIXME`. What does the subagent return?
3. Why can a subagent with the tools `Read, Grep, Glob` not be given an edit of a file?

<details>
<summary>Answers</summary>

1. The report lists both files and the main context grows by the length of the second name; the subagent context grows more because it reads the second file too.
2. The list of hits is empty: the report is `TODO found in ` without names and the subagent reads nothing. A good subagent would state explicitly that nothing was found.
3. The field `tools` limits its tools: there is no file writing among them so such a subagent suits checking and searching.

</details>

## Summary

- An agent is a model in a loop with tools; if the steps are known ordinary code is cheaper and more predictable.
- A subagent has its own context and returns a short report.
- It sees only its own prompt, the task and `CLAUDE.md` (except the built-in Explore and Plan) but not the history of the main conversation.
- Trifles are not delegated, the task is phrased completely and the report is verified.

**Next:** how to keep a large amount of material in the model window — in the module [Long context](../13-long-context/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [11 · Skills and hooks](../11-skills-and-hooks/basics.en.md)

## Sources

- [Subagents](https://code.claude.com/docs/en/sub-agents)
