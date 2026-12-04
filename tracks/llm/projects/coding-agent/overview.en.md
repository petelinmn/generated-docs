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

1. Д
2. о
3. б
4. а
5. в
6. ь
7. т
8. е
9.  
10. о
11. с
12. т
13. а
14. л
15. ь
16. н
17. ы
18. е
19.  
20. и
21. н
22. с
23. т
24. р
25. у
26. м
27. е
28. н
29. т
30. ы
31.  
32. и
33.  
34. з
35. а
36. щ
37. и
38. т
39. у
40.  
41. п
42. у
43. т
44. е
45. й
46. .

## Definition of done

- А
- г
- е
- н
- т
-  
- о
- с
- т
- а
- н
- а
- в
- л
- и
- в
- а
- е
- т
- с
- я
-  
- п
- о
-  
- л
- и
- м
- и
- т
- у
-  
- ш
- а
- г
- о
- в
- ,
-  
- а
-  
- н
- е
-  
- р
- а
- б
- о
- т
- а
- е
- т
-  
- б
- е
- с
- к
- о
- н
- е
- ч
- н
- о
- .

## Hints

<details><summary>Stuck on the loop</summary>

Add both the tool call and its result to the history, including errors: from the error text the model understands what to fix ([05 · Tool use](../../modules/05-tool-use/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
