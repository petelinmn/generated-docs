---
title: "Project: a mini coding agent"
lang: en
track: llm
kind: project
doc: overview
slug: coding-agent
part: 3
tags: [agents, tool-use, llm, sandbox, evals]
status: draft
updated: 2026-12-04
---

# Project: a mini coding agent

🌐 [Русский](overview.ru.md) · **English**

> We write a small agent that reads project files, proposes and makes edits and runs tests. It reinforces the agent loop, tool calling, safety and evaluation.

**Uses modules:** [05 · Tool use](../../modules/05-tool-use/overview.en.md), [08 · Agents](../../modules/08-agents/overview.en.md), [09 · MCP](../../modules/09-mcp/overview.en.md), [10 · Evals](../../modules/10-evals/overview.en.md)  
**Time:** ~8–10 h

## Requirements

### Mandatory

- The agent loop: model → tool call → result → model, until a final answer is received or the step limit is exhausted.
- Tools: `read_file`, `list_dir`, `write_file`, `run_tests`; all paths are confined to the project directory (protection against escaping through `..`).
- Writing and running happen only after user confirmation or in a disposable working directory.
- Limits: number of steps, tool output size, command execution time.
- A check on 3–5 sample tasks ("fix the failing test"): a task is solved if the tests pass; the results are summarized in a table.

### Extra

- Connecting tools through an MCP server.
- A log of all tool calls for analysis.
- Comparing two prompts or models on the same tasks.

## Architecture

```mermaid
flowchart LR
    U[Task] --> L[LLM]
    L -->|tool call| T[Tools: read, write, run_tests]
    T -->|result| L
    L --> F[Final answer]
    T --> G[Path guard + limits]
```

Path protection and limits live in a wrapper around the tools rather than in the prompt, because the model may not obey a prompt.

## Stages

1. An agent loop with a single `read_file` tool.
2. Add the other tools and path protection.
3. Write confirmation or a disposable directory.
4. Step and output limits.
5. A set of sample tasks and a measurement.
6. Analyze failures from the log.
7. Extra: MCP, prompt comparison.

## Definition of done

- An attempt to read `../../secret` is rejected.
- The agent stops at the step limit rather than running forever.
- The results table is based on real runs.
- The agent does not run in working directories without a disposable copy.

## Hints

<details><summary>Stuck on the loop</summary>

Add both the tool call and its result to the history, including errors: from the error text the model understands what to fix ([05 · Tool use](../../modules/05-tool-use/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
